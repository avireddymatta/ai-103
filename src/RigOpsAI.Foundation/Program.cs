// RigOpsAI.Foundation — Module 1 deliverable.
// A minimal ASP.NET Core API that calls a Microsoft Foundry model deployment with
// Microsoft Entra ID (keyless), through the Microsoft.Extensions.AI IChatClient abstraction,
// with OpenTelemetry tracing, bounded retries, a per-request timeout and per-tenant token accounting.
//
// Verified to compile 2026-11-27 on .NET 10 (LTS) against: OpenAI 2.15.0, Azure.Identity 1.21.0,
// Microsoft.Extensions.AI(.OpenAI) 11.0.1, Azure.AI.Projects 3.0.0,
// Azure.Monitor.OpenTelemetry.AspNetCore 1.6.0.

using System.ClientModel.Primitives;
using System.Diagnostics;
using Azure.Core;
using Azure.Identity;
using Azure.Monitor.OpenTelemetry.AspNetCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Chat;
using RigOpsAI.Foundation;

var builder = WebApplication.CreateBuilder(args);

// ── 1. Configuration: endpoints and names only. No secrets exist in this app. ──────────────────
builder.Services.AddOptions<FoundryOptions>()
    .Bind(builder.Configuration.GetSection(FoundryOptions.Section))
    .ValidateDataAnnotations()
    .ValidateOnStart();                         // fail at boot, not on the first user request

// ── 2. Identity: ONE credential instance for the process (it caches tokens). ───────────────────
// Production: ManagedIdentityCredential only — no probing chain, no surprise fallback to a
// developer's az login. Development: DefaultAzureCredential picks up `az login` / VS sign-in.
builder.Services.AddSingleton<TokenCredential>(sp =>
{
    var o = sp.GetRequiredService<IOptions<FoundryOptions>>().Value;
    if (builder.Environment.IsDevelopment())
        return new DefaultAzureCredential();

    return string.IsNullOrWhiteSpace(o.ManagedIdentityClientId)
        ? new ManagedIdentityCredential(ManagedIdentityId.SystemAssigned)
        : new ManagedIdentityCredential(ManagedIdentityId.FromUserAssignedClientId(o.ManagedIdentityClientId));
});

// ── 3. The model client: OpenAI SDK → Foundry v1 endpoint, Entra bearer token. ─────────────────
// Foundry's /openai/v1/ route needs no api-version. Token audience: https://ai.azure.com/.default
builder.Services.AddSingleton(sp =>
{
    var o = sp.GetRequiredService<IOptions<FoundryOptions>>().Value;
    var credential = sp.GetRequiredService<TokenCredential>();

    var tokenPolicy = new BearerTokenPolicy(credential, FoundryOptions.TokenScope);
    var clientOptions = new OpenAIClientOptions
    {
        Endpoint = new Uri(o.OpenAIEndpoint),
        // The SDK retries 429/5xx and honours retry-after. Keep the count LOW: every retry layer
        // you stack multiplies load on an already-throttled deployment (retry amplification).
        RetryPolicy = new ClientRetryPolicy(maxRetries: o.MaxRetries),
        NetworkTimeout = TimeSpan.FromSeconds(o.NetworkTimeoutSeconds),
    };

    // OPENAI001: the AuthenticationPolicy constructor is marked "for evaluation purposes" in OpenAI 2.15.0.
    // It is the path Microsoft's own Foundry docs use for keyless auth, so suppress it HERE ONLY —
    // a project-wide NoWarn would hide the next experimental API you touch without noticing.
#pragma warning disable OPENAI001
    return new ChatClient(model: o.ChatDeployment, authenticationPolicy: tokenPolicy, options: clientOptions);
#pragma warning restore OPENAI001
});

// ── 4. Provider-neutral IChatClient pipeline (Microsoft.Extensions.AI). ────────────────────────
// Registration order = outermost first: the OpenTelemetry span wraps logging and the call.
builder.Services
    .AddChatClient(sp => sp.GetRequiredService<ChatClient>().AsIChatClient())
    .UseOpenTelemetry(sourceName: Telemetry.SourceName, configure: c => c.EnableSensitiveData = false)
    .UseLogging();

// ── 5. Observability: traces/metrics/logs → Application Insights (when configured). ────────────
var otel = builder.Services.AddOpenTelemetry()
    .WithTracing(t => t.AddSource(Telemetry.SourceName));
if (!string.IsNullOrWhiteSpace(builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]))
    otel.UseAzureMonitor();

builder.Services.AddSingleton<TenantTokenMeter>();

var app = builder.Build();

// ── 6. The endpoint. In a real app the tenant comes from the authenticated principal (Module 2);
// here a header stands in so the token accounting is visible.
app.MapPost("/ask", async (
    AskRequest req,
    HttpContext http,
    IChatClient chat,
    TenantTokenMeter meter,
    IOptions<FoundryOptions> opts,
    ILogger<Program> log,
    CancellationToken ct) =>
{
    var tenantId = http.Request.Headers["X-Tenant-Id"].FirstOrDefault();
    if (string.IsNullOrWhiteSpace(tenantId))
        return Results.Problem("X-Tenant-Id header is required.", statusCode: 400);

    if (meter.IsOverBudget(tenantId, opts.Value.DailyTokenBudgetPerTenant))
        return Results.Problem(
            $"Tenant {tenantId} has used today's AI budget. It resets at 00:00 UTC.", statusCode: 429);

    // End-to-end deadline for this request, linked to client disconnect.
    using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
    cts.CancelAfter(TimeSpan.FromSeconds(opts.Value.RequestTimeoutSeconds));

    List<Microsoft.Extensions.AI.ChatMessage> messages =
    [
        new(ChatRole.System,
            "You are RigOpsAI, an assistant for drilling-operations staff. Answer in at most 5 sentences. " +
            "If you are not sure, say so."),
        new(ChatRole.User, req.Question),
    ];

    var options = new ChatOptions { MaxOutputTokens = opts.Value.MaxOutputTokens };

    try
    {
        var sw = Stopwatch.StartNew();
        ChatResponse response = await chat.GetResponseAsync(messages, options, cts.Token);
        sw.Stop();

        var usage = response.Usage;
        meter.Add(tenantId, usage?.TotalTokenCount ?? 0);

        return Results.Ok(new AskResponse(
            response.Text,
            usage?.InputTokenCount ?? 0,
            usage?.OutputTokenCount ?? 0,
            sw.ElapsedMilliseconds));
    }
    catch (OperationCanceledException) when (!ct.IsCancellationRequested)
    {
        return Results.Problem("The model took too long. Try a shorter question.", statusCode: 504);
    }
    catch (System.ClientModel.ClientResultException ex) when (ex.Status == 429)
    {
        // The SDK already retried. Surface back-pressure honestly instead of retrying again.
        log.LogWarning("Foundry throttled tenant {Tenant} after SDK retries", tenantId);
        return Results.Problem("RigOpsAI is busy. Try again in a few seconds.", statusCode: 503);
    }
    catch (System.ClientModel.ClientResultException ex) when (ex.Status is 401 or 403)
    {
        // 401 = token problem; 403 = identity lacks the Foundry User role. Never the user's fault.
        log.LogError(ex, "Foundry auth failure {Status} — check role assignment on the Foundry resource", ex.Status);
        return Results.Problem("RigOpsAI is misconfigured. The team has been alerted.", statusCode: 502);
    }
});

app.MapGet("/healthz", () => Results.Ok("ok"));

app.Run();

public record AskRequest(string Question);
public record AskResponse(string Answer, long InputTokens, long OutputTokens, long ElapsedMs);
public partial class Program;
