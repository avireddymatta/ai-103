# RigOpsAI.Foundation — how the code works

A .NET 10 minimal API that asks a **Microsoft Foundry** model a question. It does it the way a production SaaS should:

- **no API keys**: Microsoft Entra ID and managed identity
- **one retry layer**, with a deadline
- **OpenTelemetry tracing** that contains no customer text
- **a token budget per tenant**
- **a clear message for each failure**

This is the Module 1 deliverable of the AI-103 study series. Read it alongside
[`../../AI103_Module_01_Plan_Manage_Azure_AI_Solutions.md`](../../AI103_Module_01_Plan_Manage_Azure_AI_Solutions.md).
The module explains *why*; this file explains *where in the code*.

> **Verified:** compiles with zero warnings on .NET 10 against the package versions in the `.csproj` (2026-11-27).
> **Not yet verified here:** a live call. That needs your own Azure resources; see Exercise A in the module.

---

## 1. The whole picture

```mermaid
flowchart LR
    C["Caller<br/>(curl / web app)"] -->|"POST /ask<br/>X-Tenant-Id"| EP["/ask endpoint<br/>Program.cs §6"]
    EP --> BUD{"TenantTokenMeter<br/>over budget?"}
    BUD -- yes --> R429["429 + reset time"]
    BUD -- no --> PIPE

    subgraph PIPE["IChatClient pipeline (Microsoft.Extensions.AI) — Program.cs §4"]
      direction LR
      OT["UseOpenTelemetry<br/>span: gen_ai.*"] --> LG["UseLogging"] --> AD["AsIChatClient()<br/>adapter"]
    end

    AD --> CC["OpenAI ChatClient<br/>Program.cs §3<br/>retries ≤ 2, timeout"]
    CC -->|"Bearer token<br/>aud = ai.azure.com"| FD["Foundry resource<br/>/openai/v1/"]
    CRED["TokenCredential (singleton)<br/>Program.cs §2"] -.->|"token, cached ~1h"| CC
    CRED -.-> MI["Managed identity (Azure)<br/>or az login (laptop)"]
    OT -.-> AI["Application Insights<br/>(if connection string set)"]
```

## 2. The files

| File | What it holds | Concept it teaches |
|---|---|---|
| `Program.cs` | Startup wiring (§1–§5) and the `/ask` endpoint (§6) | Keyless auth, DI, the client pipeline, error mapping |
| `Support.cs` | `FoundryOptions` (validated config), `Telemetry`, `TenantTokenMeter` | Fail-fast configuration; per-tenant cost control |
| `ProjectInspector.cs` | Lists deployments and connections through the **project** endpoint | The second Foundry endpoint and the `Azure.AI.Projects` SDK |
| `appsettings.json` | Placeholders only. **No real values are committed.** | Config is names and URLs, never secrets |
| `../../infra/main.bicep` | Foundry resource, project, deployment, identity, role | Infrastructure as code, least-privilege role |

## 3. Walk through `Program.cs`, section by section

### §1 Configuration that fails at startup

```csharp
builder.Services.AddOptions<FoundryOptions>()
    .Bind(builder.Configuration.GetSection(FoundryOptions.Section))
    .ValidateDataAnnotations()
    .ValidateOnStart();
```

`FoundryOptions` carries `[Required]`, `[Url]` and `[Range]` attributes. With `ValidateOnStart()`, a missing endpoint stops the app **at boot**. A broken deployment then fails its health check instead of failing the first user of the morning.

### §2 One credential, chosen by environment

| Environment | Credential | Why |
|---|---|---|
| Development | `DefaultAzureCredential` | Picks up your `az login` |
| Production | `ManagedIdentityCredential` (system- or user-assigned) | No search through credential types, and no accidental use of a developer's identity |

It is a **singleton** because the credential holds the token cache. Create one per request and you fetch a token on every call.

### §3 The model client

```csharp
var tokenPolicy = new BearerTokenPolicy(credential, "https://ai.azure.com/.default");
new ChatClient(model: o.ChatDeployment, authenticationPolicy: tokenPolicy, options: clientOptions);
```

- `model:` takes the **deployment name** (e.g. `chat-mini`), not the model's catalog name.
- The endpoint ends in `/openai/v1/`. That is the stable v1 API, so there is no `api-version`.
- `https://ai.azure.com/.default` is the current Foundry token audience. The older `cognitiveservices.azure.com` audience gives **401**.
- `#pragma warning disable OPENAI001` covers only this line. This constructor is marked experimental in OpenAI 2.15.0, but it is the path Microsoft documents for keyless auth. The warning stays on everywhere else, so you will notice the next experimental API you use.
- `ClientRetryPolicy(maxRetries: 2)` is the **only** retry layer in the app. Section 5.4 of Module 1 shows why stacking retry layers multiplies load during an outage.

### §4 The provider-neutral pipeline

```csharp
builder.Services
    .AddChatClient(sp => sp.GetRequiredService<ChatClient>().AsIChatClient())
    .UseOpenTelemetry(...)
    .UseLogging();
```

The endpoint depends on `IChatClient`, not on the OpenAI type. That gives two things:
- **Tests** can inject a fake `IChatClient`, so no Azure is needed.
- **Changing provider** changes one line.

Middleware is registered outermost first: the trace span wraps the logging and the call.

`EnableSensitiveData = false` keeps prompts and answers **out of traces**. They are customer data, and a trace store has wider read access than your database.

### §5 Telemetry

`AddOpenTelemetry().WithTracing(t => t.AddSource(...))` collects the `gen_ai.*` spans. `UseAzureMonitor()` sends them to Application Insights, but only when `APPLICATIONINSIGHTS_CONNECTION_STRING` is set, so local runs need nothing.

### §6 The `/ask` endpoint — the request path

```mermaid
sequenceDiagram
    participant C as Caller
    participant E as /ask
    participant B as TenantTokenMeter
    participant P as IChatClient pipeline
    participant F as Foundry
    C->>E: POST /ask {question}  X-Tenant-Id: t-42
    E->>B: over today's budget?
    B-->>E: no
    E->>P: GetResponseAsync(messages, MaxOutputTokens=400, deadline 45 s)
    P->>F: chat completion (≤ 2 retries, honours retry-after)
    F-->>P: answer + usage
    P-->>E: ChatResponse
    E->>B: add usage.TotalTokenCount
    E-->>C: 200 {answer, inputTokens, outputTokens, elapsedMs}
```

**Each failure gets its own answer:**

| What went wrong | HTTP | Message the user sees |
|---|---|---|
| No tenant header | 400 | `X-Tenant-Id header is required.` |
| Tenant used today's budget | 429 | `Tenant t-42 has used today's AI budget. It resets at 00:00 UTC.` |
| Deadline passed | 504 | `The model took too long. Try a shorter question.` |
| Foundry still throttling after retries | 503 | `RigOpsAI is busy. Try again in a few seconds.` |
| 401/403 from Foundry | 502 + error log | `RigOpsAI is misconfigured. The team has been alerted.` |

Two cancellation sources are kept apart:
- `ct` is the caller disconnecting.
- `cts` adds the 45-second deadline.

The `when (!ct.IsCancellationRequested)` filter means only *our* deadline becomes a 504.

> **Simplification to know about:** the tenant comes from a header here so the budget is easy to see. In a real app it comes from the **validated sign-in token**, because a header can be forged. Module 2 replaces it.

## 4. `TenantTokenMeter` — what it is and what it is not

The meter keeps a count of tokens per tenant per UTC day in memory.

**Good for:**
- showing the idea
- stopping one tenant from spending everyone's budget on a single instance

**Not good for:**
- more than one instance, because each keeps its own count
- surviving restarts
- billing

The production path, in order:
1. A shared counter in Redis.
2. Then an API Management AI gateway, using `llm-token-limit` with `counter-key` set to the tenant.

## 5. Run it

**Prerequisites:** .NET 10 SDK, Azure CLI, and a Foundry resource with a chat deployment. Create them with `../../infra/main.bicep` (Module 1, Exercise A).

Your own endpoint values go in **user-secrets**, which are stored in your user profile, outside the repo:

```powershell
cd src/RigOpsAI.Foundation
dotnet user-secrets set "Foundry:OpenAIEndpoint"  "https://<your-foundry>.openai.azure.com/openai/v1/"
dotnet user-secrets set "Foundry:ProjectEndpoint" "https://<your-foundry>.services.ai.azure.com/api/projects/<project>"
dotnet user-secrets set "Foundry:ChatDeployment"  "chat-mini"
az login
dotnet run
```

```powershell
curl.exe -s -X POST http://localhost:<port>/ask -H "Content-Type: application/json" `
  -H "X-Tenant-Id: t-42" -d '{\"question\":\"In one sentence, what is a BOP test?\"}'
```

The port is in `Properties/launchSettings.json`.

**If you get 403:** your user needs the **Foundry User** role on the Foundry resource. Being *Owner* is not enough, because Owner has no permission to call models.

## 6. Packages (pinned, verified on NuGet 2026-11-27)

| Package | Version | Role |
|---|---|---|
| `OpenAI` | 2.15.0 | Calls the Foundry `/openai/v1/` endpoint |
| `Azure.Identity` | 1.21.0 | Entra credentials |
| `Microsoft.Extensions.AI` | 11.0.1 | `IChatClient` pipeline and middleware |
| `Microsoft.Extensions.AI.OpenAI` | 11.0.1 | `.AsIChatClient()` |
| `Azure.AI.Projects` | 3.0.0 | Project endpoint (deployments, connections, agents, evals) |
| `Azure.Monitor.OpenTelemetry.AspNetCore` | 1.6.0 | Application Insights export |
