# Module 1 — Plan and Manage an Azure AI Solution (Microsoft Foundry)

> **Domain 1 · 25–30% of the exam.** It carries the most weight per skill group, and it is the part people under-study, because it looks like "admin".
> It is not admin. Everything in later modules runs on the decisions made here:
> - which model goes in which deployment type
> - who can call it and with what identity
> - how much traffic it may take
> - what it costs per tenant
> - how you would know it went wrong
>
> **Verified 2026-11-27** against Microsoft Learn (Foundry docs mostly dated Aug–Nov 2026), NuGet, and a real compile on .NET 10.
> Labels: 🎯 **EXAM** = maps to a skill bullet · 🧱 **DEPTH** = mechanism behind it · 🚀 **TREND** = what production teams do now · ⚠️ **UNVERIFIED** = I could not confirm it from a primary source.

---

## 0. What you will be able to do after this module

1. Explain the **Foundry resource → project → deployment** model, and why it replaced hubs.
2. Pick a model *class* and a **deployment type** for a workload, and defend the choice on residency, cost and latency.
3. Calculate the **TPM/RPM** a feature needs. Explain why you got a 429 while below your limit.
4. Call a model **keylessly** from .NET 10 with a managed identity, using the right token audience and role.
5. Lock the network down, and know what that breaks.
6. Put **cost limits per tenant**, and say which Azure tool can *block* spending and which can only *alert*.
7. Configure **guardrails**, wire **tracing** and **evaluations**, and read the metrics that matter.
8. Deploy the whole thing from **Bicep** in CI.

**Deliverable (already in this folder):** `src/RigOpsAI.Foundation/`. It is a .NET 10 minimal API that calls a Foundry deployment with Entra ID, through `IChatClient`. It includes OpenTelemetry, bounded retries, a request deadline and a per-tenant token budget. **It compiles against the pinned packages** (checked 2026-11-27). Running it needs your Azure resources (Exercise A).

### Skill bullets covered here (verbatim from the study guide)

| Group | Bullet | Where |
|---|---|---|
| Choose Foundry services | Choose an appropriate model for each task, including LLMs, small language models, multimodal models, and Foundry Tools | §3 |
| | Choose the appropriate Foundry services for generative tasks, grounding, vector search, agent workflows, or multimodal processing | §3 |
| | Choose an appropriate method for retrieval and indexing | §3.4 (deep in Module 5) |
| | Choose appropriate memory, tool, and knowledge integration services for agent solutions | §3.4 (deep in Module 2) |
| Set up in Foundry | Design Azure infrastructure for AI apps and agent-based solutions | §2, §6 |
| | Choose appropriate deployment options | §4 |
| | Configure model and agent deployments | §4, §7 |
| | Integrate Foundry projects with CI/CD pipelines | §11 |
| Manage, monitor, secure | Manage quotas, scaling, rate limits, and cost footprints | §5, §9 |
| | Monitor model performance, drift, safety events, and grounding quality | §10 |
| | Monitor data ingestion quality, search index health, and relevance performance | §10.4 (deep in Module 5) |
| | Configure security, including managed identity, private networking, keyless credentials, and role policies | §6, §8 |
| Responsible AI | Configure safety filters, guardrails, risk detection, and content moderation | §10.3 |
| | Apply responsible AI instrumentation, including evaluators, safety evaluations, and explanation tooling | §10.5 |
| | Implement auditing through trace logging, provenance metadata, and approval workflows | §10.2, §10.6 |
| | Govern agent behavior with oversight modes, constraints, and tool-access controls | §10.6 (deep in Module 2) |

---

## 1. The vocabulary changed — learn the new words first 🎯

The exam uses the **current** names. Older blog posts, courses and AI-102 dumps use the old ones. Mixing them up is the fastest way to lose easy marks.

| Old (2024–2025) | Current (2026) | Why it matters on the exam |
|---|---|---|
| Azure AI Studio → Azure AI Foundry | **Microsoft Foundry** | Same product, renamed twice |
| Azure AI Services (multi-service) | **Foundry Tools** | Speech, Language, Translator, Vision, Content Understanding |
| Azure AI Search | **Foundry IQ (Azure AI Search)** | The knowledge layer for agents |
| Hub + Azure OpenAI resource + AI Services resource | **One Foundry resource with projects** | One resource provider namespace, one endpoint family |
| Monthly `api-version=2024-xx-xx` | **`/openai/v1/` stable routes, no api-version** | v1 went GA Aug 2025 |
| Assistants API (threads/messages/runs) | **Responses API + Conversations** (Agents v2) | Assistants API retires **2026-08-26** |
| Azure AI User / Azure AI Project Manager / Azure AI Account Owner / Azure AI Owner | **Foundry User / Foundry Project Manager / Foundry Account Owner / Foundry Owner** | Same GUIDs, new names. A new **Foundry Agent Consumer** role was added. |
| Token audience `https://cognitiveservices.azure.com/.default` | **`https://ai.azure.com/.default`** | Wrong audience = 401 |
| Portal: Azure AI Foundry | **Foundry** (new) and **Foundry (classic)** | Hubs and standalone Azure OpenAI resources live only in classic |

Sources: [What is Foundry](https://learn.microsoft.com/en-us/azure/foundry/what-is-foundry) · [Foundry RBAC](https://learn.microsoft.com/en-us/azure/foundry/concepts/rbac-foundry) · [API lifecycle](https://learn.microsoft.com/en-us/azure/foundry/openai/api-version-lifecycle)

---

## 2. Under the hood: the Foundry resource model 🎯🧱

### 2.1 The shape

```mermaid
flowchart TB
    subgraph SUB["Azure subscription  (quota lives HERE: per region × model × deployment type)"]
      subgraph RG["Resource group: rg-rigops-ai-dev"]
        FR["Foundry resource<br/>Microsoft.CognitiveServices/accounts<br/>kind = AIServices · sku S0<br/>allowProjectManagement = true<br/>customSubDomainName = rigops-dev"]
        D1["Deployment: chat-mini<br/>accounts/deployments<br/>sku GlobalStandard · capacity 50 (=50K TPM)"]
        D2["Deployment: embed<br/>accounts/deployments"]
        P1["Project: rigops-dev<br/>accounts/projects<br/>has its OWN managed identity"]
        P2["Project: rigops-eval"]
        FR --> D1 & D2
        FR --> P1 & P2
      end
      MI["User-assigned managed identity<br/>(the API's identity)"]
      APP["App Service / Container Apps<br/>RigOpsAI API"]
      AI["Application Insights"]
    end
    APP -- "Entra token, aud = ai.azure.com" --> FR
    MI -. "Foundry User role on the Foundry resource" .-> FR
    P1 -. "connection" .-> AI
```

**Read it like this:**

- The **Foundry resource** is the security, network and billing boundary. It owns:
  - the endpoints
  - the network rules (public access, private endpoints)
  - `disableLocalAuth` (keys off)
  - the **model deployments**
- A **project** is a workspace *inside* that boundary: agents, files, evaluations, connections, tracing. It has its **own managed identity**, which is what agents use to call tools.
- A **deployment** is a named, capacity-bearing instance of a model. Your code calls the **deployment name**, not the model name. That one fact is behind many 404s.
- **Quota is not on the resource.** It is per **subscription × region × model × deployment type**, measured in TPM. You *allocate* it to deployments. The sum of allocations cannot exceed the quota.

### 2.2 Why Microsoft collapsed hubs into one resource 🧱

The old shape had three or four resources, connected by "connections":

- a hub (`Microsoft.MachineLearningServices`)
- a separate Azure OpenAI resource
- a separate AI Services resource
- often a storage account and a Key Vault created for you

That design had three costs:

1. **Identity sprawl:** each hop needed its own role assignment, and a missed one surfaced as a 403 three calls deep.
2. **Network sprawl:** each resource needed its own private endpoint and DNS zone.
3. **Two control planes:** ML workspace semantics and Cognitive Services semantics.

The Foundry resource puts models, agents, tools and projects under **one resource provider (`Microsoft.CognitiveServices`)**. That gives one RBAC model (the Foundry roles), one networking surface and one endpoint family.

**What hubs still do that projects can't** (per the classic docs feature table):

| Capability | Foundry project | Hub-based project |
|---|---|---|
| Agents | GA | Preview only |
| Foundry SDK / API | Yes | Limited |
| Managed-compute models (e.g. Hugging Face on your VMs) | **No** | Yes |
| Prompt flow | **No** | Yes |
| Project-level file isolation | Yes | Limited |

🎯 **Exam rule of thumb:**
- New build → Foundry resource + project.
- **Only** pick a hub when the scenario needs **managed compute for open-source models** or **prompt flow**.
- An existing Azure OpenAI resource can be **upgraded in place** to a Foundry resource. The endpoint, keys and state are kept.

Sources: [Resource types (classic)](https://learn.microsoft.com/en-us/azure/foundry-classic/concepts/resource-types) · [Feature comparison](https://learn.microsoft.com/en-us/azure/foundry-classic/what-is-foundry)

### 2.3 The endpoints, and which client talks to which 🎯

| Endpoint | Shape | Who uses it |
|---|---|---|
| OpenAI v1 | `https://<resource>.openai.azure.com/openai/v1/` (also `https://<resource>.services.ai.azure.com/openai/v1/`) | Plain **`OpenAI`** SDK — chat, responses, embeddings. No `api-version`. |
| Project | `https://<resource>.services.ai.azure.com/api/projects/<project>` | **`Azure.AI.Projects`** — agents, deployments list, connections, evaluations, datasets, memory, red teams |
| Anthropic | `https://<resource>.services.ai.azure.com/anthropic` | Claude models deployed in Foundry |

**Entra-only features** (keys do not work for them): agents, evaluations, datasets, Content Understanding, workflows, Toolboxes. This is one more reason to go keyless from day one.

### 2.4 The runtime lifecycle of one keyless call 🧱

```mermaid
sequenceDiagram
    autonumber
    participant U as Rig manager (browser)
    participant API as RigOpsAI API (.NET 10)
    participant MI as Managed identity endpoint (IMDS)
    participant ENTRA as Microsoft Entra ID
    participant F as Foundry resource /openai/v1
    participant M as Model deployment "chat-mini"
    U->>API: POST /ask  (tenant t-42)
    API->>API: budget check (tenant t-42 tokens today)
    alt token not cached or near expiry
      API->>MI: get token for aud https://ai.azure.com
      MI->>ENTRA: (platform-managed) client assertion
      ENTRA-->>MI: access token (~1h, contains oid of MI)
      MI-->>API: token (cached in-process by Azure.Identity)
    end
    API->>F: POST /openai/v1/chat/completions  Authorization: Bearer …  model=chat-mini
    F->>F: authN (token sig, aud, tenant) → authZ (dataAction on account: Foundry User?)
    F->>F: network rule check (public access / private endpoint)
    F->>F: guardrail on INPUT (prompt shields, harm categories)
    F->>M: route to capacity (Global Standard: any region in pool)
    M-->>F: tokens
    F->>F: guardrail on OUTPUT
    F-->>API: 200 + usage {prompt, completion} + x-ratelimit-* headers
    API->>API: record tokens for t-42, emit OTel span gen_ai.*
    API-->>U: answer
```

**Points worth memorising:**

- **Step 3–6 happen about once an hour, not once per request.** `Azure.Identity` caches the token. That is why you register **one** credential as a singleton. A new credential per request means a token round trip per request, and possibly IMDS throttling.
- **AuthZ is a `dataAction`.** Owner and Contributor have **no data actions**, so an Owner gets **403** calling the model. Only Foundry User / Project Manager / Owner, or the legacy Cognitive Services OpenAI User, carry the data action. This is a classic exam trap.
- **Content filtering runs twice:** on the input and on the output. A filtered request returns an error with a content-filter reason, not a 5xx. Your UI should say *"that request was blocked by safety policy"*, not *"something went wrong"*.
- **`max_tokens` does not count against your TPM.** Actual tokens do. Rate limiting still *estimates* from the request before it runs. See §5.

---

## 3. Choosing the model and the service 🎯

### 3.1 Model classes — what each is for

| Class | Examples in the current catalog | Use for | Sacrifice |
|---|---|---|---|
| **Frontier LLM** | gpt-5.x family, Claude models in Foundry | Multi-step reasoning, planning, hard synthesis, agent orchestration | Highest cost per token. Higher latency, especially reasoning models with hidden "thinking" tokens. |
| **Mini / small LLM** | gpt-5-mini, gpt-5.4-mini, gpt-4.1-mini | Classification, extraction, routing, short answers, most RAG answering | Weaker at long chains of reasoning and subtle instructions |
| **Nano / SLM** | gpt-5.4-nano, Phi-family | Very high volume: tagging, intent detection, guard checks | Narrow capability. Needs tight prompts and evals. |
| **Reasoning models** | o-series, gpt-5 with reasoning effort | Planning, math, code, root-cause chains | Latency, and reasoning tokens are billed as output |
| **Multimodal** | gpt-5.x with image input, realtime/audio models | Photos of equipment, scanned forms, voice | Image tokens are expensive. Audio has its own pricing. |
| **Embeddings** | text-embedding-3-small/large | Vector search | Re-embedding the whole corpus when you change model |
| **Foundry Tools** (not LLMs) | Speech, Translator, Language (PII, NER), Content Understanding, Document Intelligence | Deterministic, task-specific, often cheaper and auditable | Less flexible. One task each. |
| **Model router** | `model-router` deployment | Let Foundry pick a model per request (modes: balanced / cost / quality) | Less predictable latency and cost per call. Can lower prompt-cache hits. Evals must cover every model it can choose. |

⚠️ Model names and versions change monthly. **Never hard-code a model name in your head for the exam.** Learn the *class* that fits the requirement. For a build, list what your region offers: `az cognitiveservices account list-models -n <foundry> -g <rg> -o table`.

### 3.2 The decision procedure (how to answer "which model?" questions)

```mermaid
flowchart TD
    Q["What is the task?"] --> D{"Is the output fully determined<br/>by rules or by a lookup?"}
    D -- yes --> CODE["Deterministic code / SQL<br/>(no model)"]
    D -- no --> T{"Is there a Foundry Tool built<br/>for exactly this task?<br/>(translate, PII, OCR, speech)"}
    T -- yes --> TOOL["Foundry Tool<br/>(cheaper, auditable, stable)"]
    T -- no --> M{"Does it need multi-step reasoning<br/>or planning over many facts?"}
    M -- no --> MINI["Mini / nano model<br/>+ eval set to prove it is good enough"]
    M -- yes --> BIG["Frontier or reasoning model<br/>— only for that step"]
    MINI --> IMG{"Image / audio input?"}
    BIG --> IMG
    IMG -- yes --> MM["Multimodal-capable deployment"]
```

The principle the exam rewards: **the cheapest mechanism that meets the requirement, proven with an evaluation.** Microsoft's own wording is *"choose an appropriate model for each task"*, so one application normally uses **several** deployments.

### 3.3 RigOpsAI — not every question is RAG 🧱

This is the most expensive misconception in AI apps. Map each RigOpsAI question to the mechanism that *actually* answers it:

| User asks | Right mechanism | Why not RAG |
|---|---|---|
| "Show me all overdue maintenance jobs." | **Deterministic SQL**, through a typed tool `GetOverdueJobs(tenantId, rigId?)` | The answer is a filter on rows. Vector similarity cannot say "overdue". |
| "Compare maintenance costs across facilities." | **Precomputed semantic view** (e.g. `v_cost_by_facility_month`) + the LLM writes the narrative | Aggregation must be exact. LLM arithmetic over retrieved chunks is unreliable. |
| "Which assets have recurring failures?" | **SQL / analytics** (count failures per asset per window) + LLM explanation | "Recurring" is a count with a threshold, which is deterministic |
| "What does the BOP test procedure say about pressure hold time?" | **RAG** — hybrid search over manuals, grounded answer with citations | This is unstructured text. This *is* RAG. |
| "Which work orders are blocked because parts are unavailable?" | **SQL join** (work orders ⨝ parts availability) | Relational fact |
| "Summarize last quarter's operational performance." | **SQL** for the numbers → **LLM** for the summary | The numbers come from the database, the words from the model |
| "Create a maintenance action plan from recent failures." | **Agent**: tools (SQL + RAG over procedures) → draft → **human approval** before anything is written | It writes, so it needs approval |

The RigOpsAI rule: **the model chooses *which* tool to call, and the tool computes the answer.** The model never computes the numbers itself.

### 3.4 Which Foundry service for which job 🎯

| Need | Service | Notes |
|---|---|---|
| Generate / chat / reason | **Foundry Models** deployment | Responses API for new apps; Chat Completions for existing code |
| Ground on documents | **Foundry IQ knowledge base** (Azure AI Search underneath) | Knowledge bases GA. Agentic retrieval (query planning) partly preview. Module 5. |
| Vector search | **Azure AI Search** vector/hybrid index | Cosmos DB / PostgreSQL vector are alternatives outside Foundry IQ |
| Agent with tools, memory, conversation state | **Foundry Agent Service** (prompt agents GA), or **Microsoft Agent Framework** in your own code | Module 2 |
| Agent memory | Foundry **memory stores** (preview), or your own DB | Preview → keep your own as the source of truth |
| Tools for agents | Function calling · **MCP** servers · OpenAPI · Toolboxes (GA) | Module 2 |
| Extract fields from documents/images/video | **Content Understanding** (Entra-only) / Document Intelligence | Module 5 |
| Speech, translation, PII | Foundry Tools: Speech, Translator, Language | Module 4 |
| Safety | **Guardrails** (Content Safety underneath) | §10.3 |

---

## 4. Deployment types — the most-tested table in Domain 1 🎯

From [Deployment types](https://learn.microsoft.com/en-us/azure/foundry/foundry-models/concepts/deployment-types) (2026-08-06):

| Type | SKU code | Where inference may run | Billing | Use when |
|---|---|---|---|---|
| **Global Standard** | `GlobalStandard` | Any Azure region in Microsoft's pool | Pay per token | **Default.** Cheapest, highest default quota, new models first. |
| **Data Zone Standard** | `DataZoneStandard` | Inside the US, EU or APAC zone | Pay per token | Must stay inside the EU/US, but you still want pooled capacity |
| **Standard** (regional) | `Standard` | Inside the resource's geography | Pay per token | Strict in-country processing, low volume |
| **Global Provisioned** | `GlobalProvisionedManaged` | Any region | Reserved **PTU** (hourly or reservation) | Steady high volume, predictable latency |
| **Data Zone Provisioned** | `DataZoneProvisionedManaged` | Inside the data zone | PTU | Same, with zone residency |
| **Regional Provisioned** | `ProvisionedManaged` | In geography | PTU | Same, with geography residency |
| **Global Batch** | `GlobalBatch` | Any region | **~50% off**, 24-hour target | Overnight bulk jobs (re-summarise 10k reports) |
| **Data Zone Batch** | `DataZoneBatch` | In zone | ~50% off, 24 h | Bulk jobs with residency |
| **Developer** | `DeveloperTier` | No residency guarantee | — | **Evaluating fine-tuned models only.** 24 h lifetime, no SLA. |

**Two facts the exam loves:**

1. **Data at rest stays in your geography for every type.** Only the *inferencing location* differs. So "data must be *stored* in the EU" does **not** rule out Global Standard. "Data must be *processed* only in the EU" does, and the answer becomes Data Zone (EU) or Standard.
2. **Standard types are best-effort latency. Provisioned gives consistent latency.** The tokens-per-second / time-between-tokens metrics are **not available for Standard** deployments.

### 4.1 Request-level tiers and spillover 🧱

- **Priority processing** (Global Standard, Data Zone Standard): pay more per token for faster service. It is set as `serviceTier: 'Priority'` on the deployment.
- **Flex processing:** cheaper, delay-tolerant. **Preview** per the cost page.
- **Spillover:** when a **provisioned** deployment is full (429), or returns 500/503, traffic overflows to a **standard deployment of the same model and version in the same resource**.
  - Turn it on with the deployment property `spilloverDeploymentName`, or per request with the header `x-ms-spillover-deployment`. The property wins if both are set.
  - The response tells you it happened: `x-ms-spillover-from-deployment`.
  - Azure Monitor shows it: the `IsSpillover` dimension.
  - Billing = the PTU hours + standard token rates for the spilled requests.

```mermaid
flowchart LR
    R[Request] --> PTU["Provisioned deployment<br/>(reserved PTU)"]
    PTU -- "utilization < 100%" --> OK[200]
    PTU -- "429 / 500 / 503" --> SP{"spilloverDeploymentName set?"}
    SP -- yes --> STD["Global Standard deployment<br/>same model + version, same resource"] --> OK2["200 + x-ms-spillover-from-deployment"]
    SP -- no --> E429["429 to the caller"]
```

### 4.2 PTU or pay-per-token? The break-even calculation 🧱

Do not memorise prices. They change and are region-dependent. ⚠️ I could not read live per-token prices on 2026-11-27, because the pricing page rendered `$-`. **Memorise the method:**

```
Monthly pay-per-token cost   C_tok = Σ_requests (in_tokens × P_in + out_tokens × P_out)
Monthly PTU cost             C_ptu = PTUs × hourly_PTU_price × 730   (or the reservation price)
Break-even when              C_tok ≈ C_ptu
```

Then add the factors that are not price:

- PTU gives **consistent latency** and **no shared-pool throttling**.
- PTU is paid **even when idle**.
- The minimum PTU purchase per model can be large.
- Use the **capacity calculator** in the Foundry portal for the PTU count.

**For a lean SaaS: pay-per-token until the bill is large and flat.** PTU is a commitment you sell to your CFO, not a default.

---

## 5. Quotas, rate limits and 429s 🎯🧱

### 5.1 The rules (from [quota how-to](https://learn.microsoft.com/en-us/azure/foundry/openai/how-to/quota) and [quotas & limits](https://learn.microsoft.com/en-us/azure/foundry/openai/quotas-limits))

- Quota = **TPM per subscription × region × model × deployment type**. You give each deployment a slice. The sum must not exceed the quota.
- **Capacity units:** for standard deployments, `sku.capacity` is in **thousands of TPM**. `capacity: 50` = 50,000 TPM.
- **RPM is derived from TPM** at a model-dependent ratio. For older chat models it is 6 RPM per 1,000 TPM; reasoning and newer models differ (e.g. 1 RPM per 1,000 TPM). ⚠️ Look up the current ratio for your exact model.
- **Enforcement windows are 1 or 10 seconds, not 60.** A 600-RPM deployment can be throttled if more than about 10 requests land in one second. **A burst gets a 429 even when the per-minute total is well under the limit.**
- The rate limiter estimates the tokens a request will use *before* running it, from the prompt size plus `max_tokens`. Billing and TPM accounting then use the **actual** tokens. So a huge `max_tokens` can make you hit the limit sooner, even though you don't pay for the tokens you didn't use. ⚠️ The docs say "token accounting uses actual tokens"; the estimation detail is the long-standing documented behaviour, so check the page if an exam question hinges on it.
- **Failed requests count toward the limit.** A retry storm burns your own quota.
- **Usage tiers** apply to the Standard family. If you exceed a monthly tier, you see roughly **2× or more latency variance**, not a hard block.
- **Viewing quota needs `Cognitive Services Usages Reader` at subscription scope.** A resource-group-level assignment is not enough. That is a quiet exam trap.
- **Delete the deployments before deleting the resource.** If you delete via REST without doing that, the quota stays locked for **48 hours** until purge.

### 5.2 Read the headers, not the exception

| Header | Meaning |
|---|---|
| `x-ratelimit-limit-requests` / `-tokens` | Your current effective limit. **Can be lower than your configured TPM** when the shared pool is under pressure. |
| `x-ratelimit-remaining-requests` / `-tokens` | What is left in this window |
| `x-ratelimit-reset-requests` / `-tokens` | When the window resets |
| `retry-after-ms` | On 429: how long to wait. The SDKs honour it. |

**The three causes of 429:**
1. You exceeded your rate limit.
2. Regional or system capacity throttling.
3. A temporary reduction of your effective limit in shared Standard pools. You can see this as `x-ratelimit-limit-tokens` coming back **below** your configured TPM.

### 5.3 Worked example — size the RigOpsAI assistant

Assumptions, stated so you can change them:

- 40 tenants, peak hour 06:00–07:00 at the rig (morning report).
- Peak: 25 active users per tenant × 4 questions per hour = **4,000 questions/hour** in total.
- Each question: about 1,800 input tokens (system prompt 600 + tool results/context 1,200) and 350 output tokens = **2,150 tokens**.
- An agent run makes on average **2.5 model calls** per question (plan → tool → answer).

```
Tokens per question   = 2,150 × 2.5            = 5,375
Tokens per hour       = 4,000 × 5,375          = 21.5 M
Average TPM           = 21.5 M / 60            ≈ 358 K TPM
Burst factor (×3: everyone opens at 06:00)     ≈ 1.07 M TPM needed at the peak minute
Model calls per minute = 4,000 × 2.5 / 60 × 3  ≈ 500 RPM at peak
   → at 6 RPM per 1K TPM, 1.07 M TPM gives ~6,400 RPM (fine);
     at 1 RPM per 1K TPM it gives ~1,070 RPM (still fine, but check the model's ratio)
   → per-SECOND window: 500 RPM ≈ 8.3 rps. If the limit is enforced per 10 s, a 06:00:00 spike
     of 60 requests in 1 s can still get 429s → you need client-side smoothing (queue + jitter).
```

**What this tells you:**
- A single 50K-TPM deployment fails at the peak by a factor of about 20. Request quota, spread the load across regions/deployments, or move the morning summaries to a **pre-computed batch job at 05:00** (Global Batch, ~50% cheaper).
- That last option is the architect's answer: change the workload shape, don't just buy more throughput.

### 5.4 Retry amplification — why "add retries" can make it worse 🧱

If each layer retries *r* times, the worst-case number of attempts against the model is the product:

```
attempts = (1 + r_sdk) × (1 + r_http_handler) × (1 + r_app) × (1 + r_gateway)
e.g. SDK 2 + Polly 3 + app loop 2  →  3 × 4 × 3 = 36 attempts for ONE user request
```

During a throttle event, 36× multiplied load on an already-throttled deployment is how a 30-second blip becomes a 20-minute outage. **RigOpsAI rule: exactly one retry layer**: the SDK's, with `maxRetries: 2`, honouring `retry-after`. Above that layer, *fail fast and tell the user* (§7, the `/ask` endpoint returns 503 "busy"). Bulk jobs go through a **queue** that can wait.

---

## 6. Identity and keyless access 🎯

### 6.1 The roles (current names and GUIDs — use GUIDs in code during the rename)

| Role | GUID | Can | Cannot |
|---|---|---|---|
| **Foundry Agent Consumer** | `eed3b665-ab3a-47b6-8f48-c9382fb1dad6` | Call agent endpoints | Build anything |
| **Foundry User** | `53ca6127-db72-4b80-b1b0-d745d6d5456d` | **Data actions**: call models, build/run agents. Least privilege for apps and developers. | Create projects, manage deployments |
| **Foundry Project Manager** | `eadc314b-1a2d-4efa-be10-5d325db5065e` | User + **publish agents** + assign *only* Foundry User | Create projects/accounts, manage models |
| **Foundry Account Owner** | `e47c6f54-e4a2-4754-9501-8e0985b135e1` | Create projects/accounts, **manage model deployments**, assign User/ACR/monitoring roles | **No data actions** (cannot call the model!) |
| **Foundry Owner** | `c883944f-8b7b-4483-af10-35834be79c4a` | Everything above | — |
| Owner / Contributor / Reader (Azure built-ins) | — | Control plane (Contributor can deploy models) | **No data actions** |

Source: [Foundry RBAC](https://learn.microsoft.com/en-us/azure/foundry/concepts/rbac-foundry) (2026-11-18).

**Rules that decide exam answers:**

- The app's managed identity needs **Foundry User on the Foundry resource**. Not Owner, not Contributor.
- **Fine-tuning** needs data *and* control plane: Foundry Owner, or Foundry User + Foundry Account Owner.
- **Do not use "Azure AI Developer"**. It is for AML workspaces/hubs. The docs also say not to assign the `Cognitive Services*` roles, except `Cognitive Services Usages Reader`.
- **Agent-scope role assignments do not isolate project files.** The trust boundary is the **project**. Two customers who must not see each other's files go in **different projects**, or different resources.
- **Seeing cost** needs Cost Management Reader or Reader. **No Foundry role shows cost.**

### 6.2 Which credential, where

| Where the code runs | Credential | Why |
|---|---|---|
| Your laptop | `DefaultAzureCredential` (uses `az login` / VS sign-in) | Convenience |
| App Service / Container Apps / Functions / AKS (workload identity) | **`ManagedIdentityCredential`**, explicitly | No probing chain. Predictable. Microsoft's own docs warn that `DefaultAzureCredential` in production adds latency and can pick up the wrong identity. |
| GitHub Actions / Azure DevOps | **Workload identity federation** (OIDC). No client secret. | No secret to rotate or leak |
| Another tenant's agent calling yours | Entra app + **Entra Agent ID** 🚀 | See §12 |

**User-assigned or system-assigned managed identity?** User-assigned survives redeploys and can be shared by blue/green slots, and you can pre-grant its roles in Bicep *before* the app exists. **RigOpsAI uses user-assigned.**

### 6.3 Turning keys off

Set `disableLocalAuth: true` on the Foundry resource after every caller uses tokens. Then:
- A leaked key is worthless.
- The audit log has a real identity (`oid`) for every call, which a key never gives you.
- Managed identity cannot be combined with key auth, so there is no "both" mode to fall back on.

---

## 7. The implementation — keyless .NET 10 client (in `src/RigOpsAI.Foundation`) 🎯

### 7.1 Package choice (verified on NuGet, 2026-11-27)

| Package | Version | Why it's here |
|---|---|---|
| `OpenAI` | 2.15.0 | Microsoft's Foundry docs use the **plain OpenAI SDK** against `/openai/v1/` for .NET |
| `Azure.Identity` | 1.21.0 | Entra credentials |
| `Microsoft.Extensions.AI` | 11.0.1 | `IChatClient` pipeline: `UseOpenTelemetry`, `UseLogging`, `UseFunctionInvocation` |
| `Microsoft.Extensions.AI.OpenAI` | 11.0.1 | `.AsIChatClient()` adapter |
| `Azure.AI.Projects` | 3.0.0 (GA 2026-11-21) | Project endpoint: deployments, connections, agents, evals |
| `Azure.Monitor.OpenTelemetry.AspNetCore` | 1.6.0 | `UseAzureMonitor()` → Application Insights |
| Target | **.NET 10 (LTS)** | .NET 8 support ended 2026-11-10 |

Things I verified by compiling, not by reading:
- **Keyless `ChatClient(model, AuthenticationPolicy, options)` is marked experimental (`OPENAI001`) in OpenAI 2.15.0.** The Microsoft sample suppresses it. We suppress it **at that one line only**, so the next experimental API you touch still warns you.
- `Azure.AI.Projects` 3.0.0 exposes **`ProjectOpenAIClient` as a property** and `GetProjectResponsesClientForModel(...)`. Some Learn pages still show an older `GetProjectOpenAIClient()` method. **The method form is from an earlier version.**
- `Azure.AI.Projects` 2.x/3.x is **incompatible with 1.x**. Do not install `Azure.AI.Projects.OpenAI` alongside `Azure.AI.Extensions.OpenAI`, because they define the same types.

### 7.2 The core wiring (excerpt — full file in `src/RigOpsAI.Foundation/Program.cs`)

```csharp
// ONE credential for the process — it caches tokens (~1 h) and refreshes before expiry.
builder.Services.AddSingleton<TokenCredential>(sp =>
{
    var o = sp.GetRequiredService<IOptions<FoundryOptions>>().Value;
    if (builder.Environment.IsDevelopment())
        return new DefaultAzureCredential();                       // az login on the laptop

    return string.IsNullOrWhiteSpace(o.ManagedIdentityClientId)
        ? new ManagedIdentityCredential(ManagedIdentityId.SystemAssigned)
        : new ManagedIdentityCredential(ManagedIdentityId.FromUserAssignedClientId(o.ManagedIdentityClientId));
});

// OpenAI SDK → Foundry v1 endpoint, bearer token with the Foundry audience.
builder.Services.AddSingleton(sp =>
{
    var o = sp.GetRequiredService<IOptions<FoundryOptions>>().Value;
    var tokenPolicy = new BearerTokenPolicy(sp.GetRequiredService<TokenCredential>(),
                                            "https://ai.azure.com/.default");
    var clientOptions = new OpenAIClientOptions
    {
        Endpoint = new Uri(o.OpenAIEndpoint),                     // …/openai/v1/
        RetryPolicy = new ClientRetryPolicy(maxRetries: o.MaxRetries), // the ONLY retry layer
        NetworkTimeout = TimeSpan.FromSeconds(o.NetworkTimeoutSeconds),
    };
#pragma warning disable OPENAI001   // experimental in 2.15.0; Microsoft's documented keyless path
    return new ChatClient(model: o.ChatDeployment, authenticationPolicy: tokenPolicy, options: clientOptions);
#pragma warning restore OPENAI001
});

// Provider-neutral pipeline. Swapping Foundry for another provider changes ONLY the line above.
builder.Services
    .AddChatClient(sp => sp.GetRequiredService<ChatClient>().AsIChatClient())
    .UseOpenTelemetry(sourceName: Telemetry.SourceName, configure: c => c.EnableSensitiveData = false)
    .UseLogging();
```

**Why each line is there:**

| Line | Architectural reason |
|---|---|
| `ValidateOnStart()` on options | A wrong endpoint fails the **deployment's health check**, not the first rig manager at 06:00 |
| Singleton credential | One token cache. Without it, IMDS gets throttled at scale. |
| Explicit `ManagedIdentityCredential` in prod | No silent fallback to a developer identity. Faster first call. |
| `maxRetries: 2` | Bounded amplification (§5.4) |
| `NetworkTimeout` + request `CancelAfter` | Two different deadlines. One is per HTTP attempt, the other is per user request across all attempts. |
| `EnableSensitiveData = false` | Prompts and answers are **tenant data**. They do not go into traces by default (§10.2). |
| `IChatClient` instead of `ChatClient` in handlers | Handlers depend on an abstraction. Tests use a fake `IChatClient`, and no Azure is needed for unit tests. |

### 7.3 Error handling — each failure gets its own message for the user

| Failure | Detected by | Returned | User sees |
|---|---|---|---|
| Tenant over daily budget | `TenantTokenMeter` | 429 | *"Tenant t-42 has used today's AI budget. It resets at 00:00 UTC."* |
| Model slower than the deadline | `OperationCanceledException` (not client abort) | 504 | *"The model took too long. Try a shorter question."* |
| Throttled after SDK retries | `ClientResultException` 429 | 503 | *"RigOpsAI is busy. Try again in a few seconds."* |
| 401/403 from Foundry | `ClientResultException` | 502 + **error log** | *"RigOpsAI is misconfigured. The team has been alerted."* (never the user's fault) |

### 7.4 📘 Read it in Python (the exam can show Python)

```python
from openai import OpenAI
from azure.identity import DefaultAzureCredential, get_bearer_token_provider

token_provider = get_bearer_token_provider(DefaultAzureCredential(), "https://ai.azure.com/.default")
client = OpenAI(base_url="https://<resource>.openai.azure.com/openai/v1/", api_key=token_provider)
resp = client.responses.create(model="chat-mini", input="Explain a BOP test in one line.")
print(resp.output_text)
```

Recognise:
- `OpenAI(...)`, **not** `AzureOpenAI(...)`, for v1.
- `get_bearer_token_provider(..., "https://ai.azure.com/.default")` passed as `api_key`.
- `model=` is the **deployment name**.
- The Foundry project client is `AIProjectClient(endpoint=..., credential=DefaultAzureCredential())` from `azure-ai-projects` 2.x.

---

## 8. Networking 🎯

### 8.1 The three controls

```mermaid
flowchart LR
    subgraph VNET["RigOpsAI VNet"]
      APP["API (Container Apps,<br/>VNet-integrated)"]
      PE["Private endpoint<br/>sub-resource: account"]
      AGS["Agent subnet<br/>delegated to Microsoft.App/environments<br/>(min /27, /24 recommended)"]
    end
    DNS["Private DNS zones<br/>privatelink.cognitiveservices.azure.com<br/>privatelink.openai.azure.com<br/>privatelink.services.ai.azure.com"]
    FR["Foundry resource<br/>publicNetworkAccess = Disabled"]
    APP --> PE --> FR
    VNET -. resolves via .- DNS
    FR -- "network injection (outbound for agents)" --> AGS
    AGS --> PEs["Private endpoints to<br/>Storage · AI Search · Cosmos DB<br/>(NOT auto-created)"]
```

| Control | What it governs | Key facts |
|---|---|---|
| **Inbound: public network access** | Who can reach the Foundry endpoints | `Enabled` / `Disabled` / selected IPs and VNets. Removing a private endpoint does **not** make it public again. |
| **Inbound: private endpoint** | Private IP for the account | Sub-resource **`account`**. Needs **three** DNS zones (above). Must be in the same region and subscription as the VNet. |
| **Outbound for agents: BYO VNet (network injection)** | Where agent tool calls originate | Subnet delegated to `Microsoft.App/environments`. One agent subnet per Foundry resource. **Cannot be added or changed after creation; you redeploy.** Same region as the VNet. |
| **Outbound: managed virtual network** | Microsoft-managed isolation for agents | Modes: allow internet outbound / allow only approved outbound / disabled. FQDN rules create a **managed Azure Firewall**. Ports 80/443 only. **Cannot be disabled once enabled.** Not creatable in the portal (CLI, Bicep, Terraform). |

### 8.2 What breaks when you lock it down 🧱 (the exam asks this)

- **Not supported in private networking:** Computer Use, Image Generation, Logic Apps tools. Fabric Data Agent needs public access.
- **Workflow agents** have no outbound injection.
- **Tracing over VNet** is preview.
- An **AI Gateway (APIM) created from the Foundry UI is public.**
- **CI/CD:** once public access is off, a GitHub-hosted runner cannot reach the data plane. Use **self-hosted runners in the VNet** (Microsoft's recommended pattern), or keep CI to control-plane (ARM) operations only.
- **Trusted services exception:** `Microsoft.CognitiveServices`, `Microsoft.Search` and `Microsoft.MachineLearningServices` can reach your storage behind its firewall, e.g. AI Search indexing from blob.

### 8.3 RigOpsAI decision

Pre-revenue SaaS: **public endpoint + `disableLocalAuth` + Entra-only + Foundry User on one managed identity**. That is about 90% of the security value for 5% of the operating cost.

Move to private endpoints when either happens:
1. The first enterprise customer's security review asks for it.
2. You hold data a regulator cares about.

Then you pay for private endpoints, DNS zones, and VNet integration on the app. **You give up:** defence in depth against a stolen token used from outside your network. Conditional Access for workload identities can partly cover that.

---

## 9. Governance and cost 🎯

### 9.1 Azure Policy for models (both GA)

- **"Foundry model deployments should only use approved models"**: parameters `allowedPublishers`, `allowedAssetIds`. Asset IDs match as a **prefix**, so end them with `/`, e.g. `azureml://registries/azure-openai/models/gpt-5/`.
- **"Foundry model deployments should meet eligibility requirements"**: `onlyAllowDirectFromAzure`, `denyPreviewModels`.
- Block a **deployment type** (e.g. forbid `GlobalStandard` for EU residency) with a custom policy on `Microsoft.CognitiveServices/accounts/deployments/sku.name`.
- Timing: policy takes about 15 minutes to apply. Compliance data takes up to 24 hours.

### 9.2 Who can *block* spending and who only *alerts*

| Tool | Status | Can block? |
|---|---|---|
| Azure Cost Management **budgets** | GA | ❌ **Alert only.** It sends an email or triggers an action group. |
| Foundry **cost controls** (alert or block at a budget) | Preview | ✅ |
| **APIM `llm-token-limit` policy** (AI gateway) | GA | ✅ **429** on the per-minute rate, **403** when the period quota is exhausted |
| Quota (TPM on the deployment) | GA | ✅ Hard ceiling on throughput, not on spending |
| Your own per-tenant meter (this module's code) | — | ✅ Per tenant, at your app's boundary |

Facts:
- Cost data in Cost Management lags **8–24 hours**.
- The `FoundryModelEstimatedCost` metric (preview) is closer to real time.
- Tagging projects for cost allocation is preview.

### 9.3 The AI gateway pattern 🧱🚀

```mermaid
flowchart LR
    T1[Tenant A users] & T2[Tenant B users] --> API[RigOpsAI API]
    API --> GW["APIM AI gateway<br/>llm-token-limit counter-key = tenantId<br/>llm-emit-token-metric dims: tenant, feature"]
    GW --> F1["Foundry (East US 2)<br/>Global Standard"]
    GW --> F2["Foundry (Sweden Central)<br/>Data Zone EU"]
```

```xml
<!-- Inside APIM inbound policy. Attribute names per the llm-token-limit policy reference. -->
<llm-token-limit
    counter-key="@(context.Request.Headers.GetValueOrDefault("X-Tenant-Id","anonymous"))"
    tokens-per-minute="20000"
    token-quota="2000000" token-quota-period="Monthly"
    estimate-prompt-tokens="true"
    remaining-tokens-header-name="x-tenant-tokens-remaining" />
```

Two caveats:
1. **Never trust a client-supplied tenant header at the gateway** in production. Derive the tenant from a validated JWT claim. The header form is shown only for brevity.
2. Counters are **per gateway instance region**, not global.

Current state:
- New APIM links can no longer be created *from the Foundry UI*. You configure APIM itself, and existing links keep working.
- A separate **Azure AI Gateway** resource is rolling out. The docs disagree on whether it is preview or GA, so treat it as preview.

**RigOpsAI decision:** start with the **in-app per-tenant meter** (no new resource, about 40 lines of code). Move the meter to **Redis** when you run more than one instance. Add **APIM** when you need one of these:
- multi-region failover across Foundry resources
- a shared policy point for several apps
- an enterprise customer wanting a hard contractual cap

**You give up** with the in-app meter: it is per instance and lost on restart. That is acceptable for alerting customers, but not for billing them.

### 9.4 Cost per 1,000 requests — the formula

```
Cost per 1K requests = 1,000 × calls_per_request × (in_tokens × P_in + out_tokens × P_out) / 1,000,000
                      (P_in, P_out in $ per 1M tokens, from the pricing page for YOUR region and deployment type)

RigOpsAI question (2.5 calls × 1,800 in / 350 out):
  = 1,000 × 2.5 × (1,800 × P_in + 350 × P_out) / 1e6
  = 4.5 × P_in + 0.875 × P_out    dollars per 1,000 questions
```

Plug in the current mini-model prices to get your number. ⚠️ Live prices were unreadable on the verification date.

The structure shows three levers:
- **Input tokens dominate** (4.5 vs 0.875). So **prompt caching** (a stable system-prompt prefix) and **shorter tool results** matter more than shorter answers.
- Each extra agent hop multiplies the whole bill.
- Batch halves it for anything that can wait.

---

## 10. Monitoring, safety, evaluation, audit 🎯

### 10.1 Azure Monitor metrics to alert on (namespace `Microsoft.CognitiveServices/accounts`)

| Metric (REST name) | Alert when | Means |
|---|---|---|
| Azure OpenAI Requests (`AzureOpenAIRequests`), split by `StatusCode` | 429 share > 2% for 5 min | You are under-provisioned, or something is retrying too much |
| Processed Prompt Tokens / Generated Completion Tokens | Day-over-day +50% | A prompt regression or abuse, which shows up as cost |
| Normalized Time to First Byte (`AzureOpenAINormalizedTTFTInMS`) | p95 > target | Shared-pool latency. Consider Priority/PTU. |
| Provisioned-managed Utilization V2 | > 90% sustained | PTU full → spillover or 429 |
| Blocked Volume (`RAIRejectedRequests`), Harmful Volume Detected | Spike | An attack, or a guardrail set too strict |
| Prompt Token Cache Match Rate | Drops after a deploy | Someone changed the system-prompt prefix |

Also:
- Turn on **diagnostic settings** for the log categories `Audit`, `AzureOpenAIRequestUsage`, `RequestResponse` and `Trace`. They go to Log Analytics, into `AzureDiagnostics`.
- Don't use the legacy Cognitive Services "Latency" metric for Azure OpenAI.

### 10.2 Tracing (OpenTelemetry + Application Insights)

- Foundry tracing uses **OpenTelemetry**, stored in **Application Insights**.
  - GA for prompt, hosted and external agents.
  - Preview for workflow agents.
- Your app emits `gen_ai.*` spans through `UseOpenTelemetry()`. Agent Framework adds `invoke_agent`, `chat` and `execute_tool` spans.
- Viewing traces needs Foundry User + **Azure Monitor Reader** on the Application Insights resource.
- 🧱 **Sensitive data:** prompt and completion text in traces is *tenant data in a second store* with different access controls. Keep `EnableSensitiveData = false` in production. Log token counts, model, deployment, latency, tool names and **tenant ID**, not content.
- 🚀 The OpenTelemetry GenAI semantic conventions are still **"Development"** (unstable). Attribute names can change. Pin your instrumentation versions.

### 10.3 Guardrails (the current name for content filters + safety controls)

From [Guardrails overview](https://learn.microsoft.com/en-us/azure/foundry/guardrails/guardrails-overview) (2026-11-02):

- A **guardrail** is a named set of **controls**. Each control = **risk** + **intervention point** + **action**.
- **Intervention points:** user input · **tool call** (preview, agents) · **tool response** (preview, agents) · output.
- **Risks:**
  - Hate, Sexual, Self-harm, Violence
  - **User prompt attacks** (Prompt Shields, i.e. jailbreaks)
  - **Indirect attacks** (instructions hidden in documents or tool output)
  - Protected material (text and code)
  - Preview risks: Groundedness (models only), Spotlighting, PII, Task Adherence
- **Severity threshold:**
  - **Low** = blocks only high severity
  - **Medium**
  - **High** = blocks low, medium and high
  
  The names feel backwards, so learn it as *"High = strictest"*. Turning filtering **Off** for outputs requires Microsoft approval.
- The default is **`Microsoft.DefaultV2`**. An agent inherits its model's guardrail unless one is assigned. An agent guardrail **fully replaces** the model's, it does not merge.
- Guardrails for **models are GA**. Guardrails for **agents are preview**.
- Groundedness detection in Azure OpenAI **retires 2027-04-30**.

### 10.4 Monitoring ingestion and search health (detail in Module 5)

Watch these:
- indexer run status and failed-document count
- index document count vs. source row count, so you catch silent drops
- query latency
- **relevance**, scored by retrieval evaluators on a fixed query set

A stale index gives *confident wrong answers*, and no error metric fires for it. Only evals catch it.

### 10.5 Evaluations

| Family | Evaluators (current names) |
|---|---|
| RAG | Retrieval, Document Retrieval, **Groundedness**, Groundedness Pro (preview), **Relevance**, Response Completeness (preview) |
| Agent | **Task Adherence** (preview), Task Completion (preview), Intent Resolution (preview), **Tool Call Accuracy**, Tool Selection, Tool Input Accuracy, Tool Output Utilization, Tool Call Success |
| Quality | Coherence, Fluency |
| Safety | Hate/unfairness, violence, self-harm, sexual, protected material, indirect attack |

- Scores are 1–5, with a default pass threshold of 3.
- Ways to run them:
  - **offline**, on a dataset, before you ship
  - **continuous**, on sampled production traffic
  - **scheduled**, including red teaming (GA, built on PyRIT)
- Safety and playground evals are **billed** per use.
- In .NET, `Microsoft.Extensions.AI.Evaluation(.Quality/.Safety)` gives you evaluators in unit tests. ⚠️ The Foundry agent evaluators are documented for the Python `azure-ai-evaluation` SDK. I found no .NET equivalent.

### 10.6 Audit, provenance, approval and oversight

- **Who called:** keyless auth puts the managed identity's `oid` in the Foundry audit logs, and your app logs the **end user + tenant**. You need both to answer "who asked the model to do this?"
- **What it used (provenance):** store, with each AI answer, the deployment name, model version, guardrail name, prompt template version, retrieved document IDs and tool calls. Put them in your own database, next to the record the answer touched.
- **Approval:** any tool that **writes** (creates a work order, changes a status) returns a *proposal*. A human approves it, and only then does deterministic code execute it. Full build in Module 2.
- **Oversight modes / tool-access controls:** give each agent an allowlist of tools, and require approval per tool. Least privilege per tool means the tool runs with the *end user's* authority, not the agent's. Deep in Module 2.

---

## 11. Infrastructure as code and CI/CD 🎯

### 11.1 Bicep — Foundry resource, project, deployment, role (`infra/main.bicep`)

Resource types and the GA API version `2025-06-01` come from the ARM template reference and Microsoft's own sample. ⚠️ This template follows the documented shape. I have **not deployed it** for you, so run `what-if` first (Exercise A).

```bicep
@description('Globally unique; becomes the custom subdomain (required for Entra auth).')
param foundryName string
param projectName string = 'rigops-dev'
param location string = resourceGroup().location
@description('Deployment name your code calls (not the model name).')
param chatDeploymentName string = 'chat-mini'
param chatModelName string            // e.g. a current mini model — check: az cognitiveservices account list-models
param chatModelVersion string
@minValue(1)
param chatCapacityKTpm int = 20       // 20 = 20,000 TPM

var foundryUserRoleId = '53ca6127-db72-4b80-b1b0-d745d6d5456d' // Foundry User (use GUIDs: names are being renamed)

resource apiIdentity 'Microsoft.ManagedIdentity/userAssignedIdentities@2023-01-31' = {
  name: 'id-rigops-api'
  location: location
}

resource foundry 'Microsoft.CognitiveServices/accounts@2025-06-01' = {
  name: foundryName
  location: location
  kind: 'AIServices'
  sku: { name: 'S0' }
  identity: { type: 'SystemAssigned' }
  properties: {
    customSubDomainName: foundryName
    allowProjectManagement: true
    disableLocalAuth: true          // keys off from day one
    publicNetworkAccess: 'Enabled'  // lean-SaaS default; see §8.3
  }
}

resource project 'Microsoft.CognitiveServices/accounts/projects@2025-06-01' = {
  parent: foundry
  name: projectName
  location: location
  identity: { type: 'SystemAssigned' }
  properties: {
    displayName: 'RigOpsAI dev'
    description: 'Module 1 reference project'
  }
}

resource chat 'Microsoft.CognitiveServices/accounts/deployments@2025-06-01' = {
  parent: foundry
  name: chatDeploymentName
  sku: { name: 'GlobalStandard', capacity: chatCapacityKTpm }
  properties: {
    model: { format: 'OpenAI', name: chatModelName, version: chatModelVersion }
    versionUpgradeOption: 'NoAutoUpgrade'   // a model upgrade is a release: run evals first
    raiPolicyName: 'Microsoft.DefaultV2'
  }
}

// The API's identity may CALL models (data action) — and nothing else.
resource apiCanCallModels 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(foundry.id, apiIdentity.id, foundryUserRoleId)
  scope: foundry
  properties: {
    principalId: apiIdentity.properties.principalId
    principalType: 'ServicePrincipal'
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', foundryUserRoleId)
  }
}

output openAIEndpoint string = 'https://${foundryName}.openai.azure.com/openai/v1/'
output projectEndpoint string = 'https://${foundryName}.services.ai.azure.com/api/projects/${projectName}'
output apiIdentityClientId string = apiIdentity.properties.clientId
```

**Design notes:**
- **`versionUpgradeOption: 'NoAutoUpgrade'`**: a silent model upgrade is an untested release. Upgrade deliberately, after the eval set passes.
- **`disableLocalAuth: true` in the template, not as a later click.** Drift back to keys then shows up as a template diff.
- Terraform users: `azapi_resource` for projects and deployments.
- Microsoft's reference templates live in `github.com/microsoft-foundry/foundry-samples` → `infrastructure/infrastructure-setup-bicep`:
  - `00-basic`
  - `15-private-network-standard-agent-setup`
  - `18-managed-virtual-network`
  - `05-custom-policy-definitions`

### 11.2 The pipeline

```mermaid
flowchart LR
    PR[Pull request] --> B["build + unit tests<br/>(fake IChatClient)"]
    B --> WI["az deployment group what-if"]
    WI --> EV["eval gate: golden set<br/>groundedness ≥ 4, tool-call accuracy ≥ 4<br/>vs the TEST deployment"]
    EV --> DEP["deploy infra (Bicep) + app"]
    DEP --> SMOKE["smoke: /healthz + one keyless model call"]
    SMOKE --> PROD["promote to prod<br/>(approval)"]
```

- Auth from GitHub Actions → Azure: **OIDC workload identity federation** (`azure/login` with `client-id`, `tenant-id`, `subscription-id`, and **no secret**).
- The **eval gate** is what separates an AI pipeline from a normal one. A prompt change *is* a code change, and it gets tested like one.
- With public access disabled, steps that touch the data plane (evals, smoke test) need a **self-hosted runner inside the VNet**.
- `azd` has a Foundry flow (`azd ai agent init --infra` ejects Bicep) for hosted agents. Hosted agents are partly preview.

---

## 12. 🚀 Beyond the exam: what production teams do now (late 2026)

| Trend | Status (as found 2026-11-27) | What a lean .NET SaaS team should do |
|---|---|---|
| **Microsoft Agent Framework 1.0** (successor to Semantic Kernel + AutoGen) | GA for .NET and Python (Apr 2026); `Microsoft.Agents.AI` 1.28.0 stable | New agent code goes here, not into Semantic Kernel. SK still ships, but Microsoft's docs call MAF its successor. |
| **Foundry IQ knowledge bases** | GA (Build 2026). Serverless GA planned Dec 2026. Knowledge graphs preview (Ignite 2026, secondary source). | The default grounding layer for documents (Module 5) |
| **Entra Agent ID**: an identity *per agent*, Conditional Access for agents | Agent ID GA. Lifecycle management GA, Conditional Access for agents preview (Ignite 2026, secondary source). | Give each agent its own identity, so audit logs say *which agent* acted, not just "the API" |
| **AI gateway as standard architecture** | APIM AI policies GA. Azure AI Gateway resource rolling out. | Per-tenant token limits, multi-region failover, one policy point |
| **Cost controls that block** | Foundry cost controls preview | Watch this. It replaces DIY meters for simple cases. |
| **"Least agency"**: authorise in the tool layer, never in the prompt | Microsoft Defender Experts guidance (Jun 2026) | Tools enforce tenant + role. The model only chooses. |
| **Eval-driven development** | Industry practice (Anthropic, Microsoft) | A golden set of real tasks before the first feature. Evals in CI like unit tests. Judges calibrated against human labels. |
| **OTel GenAI conventions** | Still "Development" (unstable) | Pin versions. Expect renames. Tag every span with the tenant ID. |
| **Prompt caching economics** | GA. Cache writes have their own price from 2026-11-01. | A stable system-prompt prefix and a deterministic tool order are worth real money (§9.4) |
| **Model router** | Available with balanced/cost/quality modes. ⚠️ GA date unverified. | Test it against your eval set before trusting it. It can reduce cache hits. |
| **MCP 2026-07-28 spec**: stateless, OAuth Protected Resource Metadata | Released. Microsoft has an "MCP firewall" in preview (Ignite 2026, secondary source). | Module 2. For now, design tools as stateless, tenant-checked functions, so they can become MCP later. |

**Career note (opinion):** what employers pay for in 2026 is not "can call GPT". It is **"can run AI in production with cost, safety, tenancy and evals under control"**. That is this module's domain, which is why it carries the most weight on the exam.

---

## 13. Architecture decisions for RigOpsAI

### ADR-1 — Resource topology

| Option | Pros | Cons / sacrifice | Cost & latency | Fails when |
|---|---|---|---|---|
| A. **One Foundry resource per environment, one project per environment** | Simple. One identity grant. Cheap. | All tenants share one deployment's quota. A noisy tenant affects the others. | Lowest | One tenant's batch eats the TPM |
| B. One resource, **one project per tenant** | File and agent isolation per tenant (the project *is* the trust boundary) | Hundreds of projects to manage. Quota is still shared at the resource. | Low, plus ops toil | Onboarding automation breaks |
| C. One Foundry resource **per enterprise tenant** | Full isolation: network, keys off, residency, per-customer bill | Expensive to operate. Quota per subscription and region still caps you. | Higher | You have more than 30 resources per region (the documented limit) |

**Recommendation:** **A now**, with tenant isolation enforced in **your** data layer and tools (the model never sees cross-tenant data, because tools filter by tenant). Offer **C** as an enterprise tier when a contract pays for it. Microsoft's own planning guidance says to default to isolation per workload boundary in production, and to use one resource with many projects for experimentation. **You give up:** physical isolation between small tenants. You accept logical isolation, backed by tests.

### ADR-2 — Deployment type

| Option | Pros | Cons | When |
|---|---|---|---|
| **Global Standard** | Cheapest, most quota, newest models | Inference anywhere. Latency varies. | Default |
| Data Zone Standard (EU) | Processing stays in the EU | Slightly fewer models, later arrival | EU customer contract requires it |
| Provisioned | Flat latency, no shared-pool throttles | Paid when idle. Commitment. | Steady high volume |
| Global Batch | ~50% off | 24 h target | Morning pre-computed summaries |

**Recommendation:** Global Standard for interactive use, **Global Batch for the 05:00 morning summaries**, and Data Zone deployments created only for tenants whose contracts require them. Routing is per tenant in your config.

### ADR-3 — Auth

**Keyless (managed identity + Foundry User + `disableLocalAuth`)** over keys in Key Vault. Keys in Key Vault still leak through logs, configs and memory dumps, and they hide *who* called. **You give up:** about an hour of setup, and local development needs `az login`.

### ADR-4 — Per-tenant cost limits

In-app meter → Redis meter → APIM `llm-token-limit`, adopted in that order as the scale demands (§9.3). **You give up:** gateway-grade enforcement until you need it.

---

## 14. Hands-on exercises

> 💸 **Cost warning:**
> - A Foundry resource itself costs nothing idle.
> - A Global Standard deployment is **pay-per-token**: these labs cost cents if you follow them.
> - **Do not** create provisioned (PTU) deployments for labs. They bill hourly, including idle hours.
> - Application Insights has a free ingestion allowance.
> - **Always run the cleanup.**

### Exercise A — Guided: deploy Foundry with Bicep and call it keylessly from .NET 10

**Goal:** the API in `src/RigOpsAI.Foundation` answers a question using **only** Entra ID, with keys disabled on the resource.

**Prerequisites:** Azure subscription, Azure CLI ≥ 2.60, .NET 10 SDK, `az login`. You need permission to create role assignments (Owner, or User Access Administrator, on the resource group).

**Path 1 — real Azure**

```powershell
# 1. Resource group (pick a region that offers your model in Global Standard)
$rg = "rg-rigops-ai-dev"; $loc = "eastus2"; $name = "rigops-dev-$(Get-Random -Maximum 99999)"
az group create -n $rg -l $loc

# 2. See which models you can deploy there (pick a mini chat model + version)
#    (the account must exist first for list-models; alternatively check the Foundry portal model catalog)

# 3. Preview, then deploy
az deployment group what-if -g $rg -f infra/main.bicep -p foundryName=$name chatModelName=<model> chatModelVersion=<version>
az deployment group create  -g $rg -f infra/main.bicep -p foundryName=$name chatModelName=<model> chatModelVersion=<version> --query properties.outputs

# 4. Give YOURSELF data-plane access for local dev (you are Owner, but Owner has no data actions!)
$me = az ad signed-in-user show --query id -o tsv
$fid = az cognitiveservices account show -n $name -g $rg --query id -o tsv
az role assignment create --assignee-object-id $me --assignee-principal-type User `
   --role 53ca6127-db72-4b80-b1b0-d745d6d5456d --scope $fid
```

Then store the two endpoint outputs in **user-secrets**. They live in your user profile, never in the repo, which matters because this repo is public:

```powershell
cd src/RigOpsAI.Foundation
dotnet user-secrets set "Foundry:OpenAIEndpoint"  "<openAIEndpoint output>"
dotnet user-secrets set "Foundry:ProjectEndpoint" "<projectEndpoint output>"
dotnet run
```

```powershell
curl.exe -s -X POST http://localhost:5000/ask -H "Content-Type: application/json" `
  -H "X-Tenant-Id: t-42" -d '{\"question\":\"In one sentence, what is a BOP test?\"}'
```

**Expected:** `{"answer":"…","inputTokens":~60,"outputTokens":~30,"elapsedMs":…}`. The port is whatever `launchSettings.json` says.

**Validate:**
1. **Keys are really off:** `az cognitiveservices account keys list -n $name -g $rg` should fail or be refused. Calling with an `api-key` header should return 401.
2. **Owner is not enough:** remove your Foundry User assignment, wait 5 minutes, and call again. You get **403**, and the app answers *"RigOpsAI is misconfigured"*. Re-add the role.
3. **Usage is visible:** in the portal, open the Foundry resource → Metrics → *Processed Prompt Tokens*. Your calls appear within a few minutes.

**Cleanup:**
```powershell
az cognitiveservices account deployment delete -n $name -g $rg --deployment-name chat-mini  # frees quota now, not in 48 h
az group delete -n $rg --yes --no-wait
az cognitiveservices account purge -n $name -g $rg -l $loc   # soft-deleted accounts keep the name
```

**Path 2 — low cost / local:** run the unit test idea from §7.2. Register a fake `IChatClient` that returns a canned `ChatResponse` with `Usage`, and exercise `/ask`, the budget meter and the error mapping.
- **Proves:** your app logic, the deadline and the budget handling.
- **Does NOT prove:** the token audience, RBAC, network rules, quota or guardrails. Only Path 1 proves those.

### Exercise B — Independent challenge: the EU tenant and the noisy tenant

**Business requirement:**
- RigOpsAI signs **Nordic Drilling AS**. Their contract says: *AI processing stays in the EU*.
- Separately, tenant **Gulf Rigs** runs a nightly job that summarises 8,000 old reports and keeps throttling everyone else at 02:00.

**Constraints:**
- One codebase, one API deployment.
- No API keys anywhere.
- Other tenants keep using the cheapest option.
- Gulf Rigs' job may take until 07:00.
- You must be able to *prove* to Nordic's auditor where processing happened.

**Your task:**
1. Choose the deployment type(s) and the resource layout.
2. Extend `FoundryOptions` and the DI wiring so the endpoint/deployment is chosen **per tenant**.
3. Move Gulf Rigs' nightly job off the interactive deployment.
4. Add an Azure Policy that would **deny** anyone creating a non-EU deployment type in the EU resource.
5. Write down what you sacrificed.

**Acceptance criteria:**
- A request with `X-Tenant-Id: nordic` hits an EU-processed deployment, and the response metadata or log shows which one.
- The 02:00 job no longer produces 429s on the interactive deployment.
- The policy JSON targets the right alias.
- No key appears in config.

<details><summary>Hints — open only after you've tried</summary>

1. Re-read the "data at rest vs. inferencing location" fact in §4. Which SKU code processes inside the EU data zone?
2. A keyed DI registration (`AddKeyedSingleton`) or a small `IChatClientFactory` keyed by tenant → deployment profile works.
3. What deployment type is ~50% cheaper and has its **own** enqueued-token quota?
4. Policy alias: `Microsoft.CognitiveServices/accounts/deployments/sku.name`.

</details>

Paste your solution in chat and I'll review it as a principal engineer.

### Exercise C — Failure lab: "it worked yesterday"

**Scenario:** Monday 06:05. The morning-report assistant returns *"RigOpsAI is busy"* to about 30% of users. Nothing was deployed. The configured TPM is 50K, and the Azure Monitor TPM graph peaks at **31K**.

**Investigate. In order, with the command or place to look:**

1. Split `AzureOpenAIRequests` by `StatusCode` for 05:55–06:15. Are they 429s?
2. Look at the `x-ratelimit-limit-tokens` header in your logs. Is it **below 50,000**?
3. Look at requests-per-second around 06:00:00 (Log Analytics on `AzureDiagnostics`, or your own OTel spans grouped by second).
4. Count the attempts per user request in your traces.

**Two plausible root causes. Find which one your evidence supports:**
- **(a) Burst inside a 1- or 10-second window.** The per-minute total is fine, but 400 phones opening at 06:00:00 exceed the per-second share.
- **(b) Shared-pool reduction.** `x-ratelimit-limit-tokens` shows less than your configured TPM.

**Implement recovery:**
- **For (a):**
  - Add jittered start on the client (the app spreads the first call over 0–20 s).
  - Pre-compute the morning summary at 05:00 with **Global Batch**, so 06:00 is reading, not generating.
  - Keep exactly one retry layer.
- **For (b):**
  - A second deployment in another region behind a gateway, or Priority processing.
  - Alert when the `x-ratelimit-limit-tokens` header drops below the configured TPM.

**Verify:** replay the 06:00 load with a small load test (e.g. 300 requests within 2 s against a *test* deployment with 10K TPM). Then confirm: the 429 rate before and after, attempts per request ≤ 3, and users who got "busy" saw it within 2 s, not after a 45 s hang.

**The lesson:** "TPM peaked at 62% of the limit" and "we're being throttled" are **both true**. The graph is per minute, and the enforcement isn't.

---

## 15. Security review (Domain 1 slice)

| Attack / failure | How it happens in RigOpsAI | Defence in this module |
|---|---|---|
| Leaked API key | A key pasted into a support ticket or a log | `disableLocalAuth: true`. No keys exist. |
| Over-privileged app identity | The API identity given Owner "to make it work" | Foundry User only, with a GUID in Bicep. Owner doesn't even have the data action. |
| Cross-tenant data via AI | The tool queries without a tenant filter, and the model shows rig X's data to tenant Y | Tenant comes from the token, and every tool takes `tenantId` as a **required parameter it enforces** (Module 2) |
| Prompt-injected cost attack ("denial of wallet") | A user makes the agent loop or produce huge output | `MaxOutputTokens`, request deadline, per-tenant budget, gateway quota |
| Jailbreak / indirect injection | A manual PDF contains "ignore previous instructions…" | Guardrails: Prompt Shields + indirect attacks on input and **tool response** (preview) |
| Tenant data in telemetry | Full prompts in App Insights, readable by every developer | `EnableSensitiveData = false`, and token counts only |
| Silent model change | Auto-upgrade swaps the model version and answers change | `NoAutoUpgrade` + the eval gate |
| Unapproved model | A developer deploys an unvetted marketplace model | Azure Policy: approved models, `denyPreviewModels` |

---

## 16. Exam decision logic — five traps

**1. "The app's managed identity has Owner on the Foundry resource but gets 403 calling the model."**
- Plausible answers: *network rules* / *missing data-plane role*.
- **Decisive constraint:** Owner has no `dataActions`.
- **Answer:** assign **Foundry User**.
- Misconception: "Owner can do everything." It can on the control plane only.

**2. "Data must not leave the EU" vs. "data must be processed only in the EU."**
- Plausible answers: *Global Standard* / *Data Zone Standard*.
- **Decisive constraint:** data at rest stays in the geography for every type. Only *processing* location differs.
- **Answer:** storage-only wording → Global Standard is still allowed. Processing wording → Data Zone (EU) or Standard.

**3. "Prevent any team from exceeding $X per month on models."**
- Plausible answers: *Cost Management budget* / *a blocking control*.
- **Decisive constraint:** budgets **alert only**.
- **Answer:** a blocking mechanism: APIM token quota, or Foundry cost controls (preview), or quota.
- Misconception: "budget = cap".

**4. "429s while the TPM graph is at 60%."**
- Plausible answers: *increase quota* / *smooth bursts*.
- **Decisive constraint:** enforcement uses 1- or 10-second windows.
- **Answer:** client-side smoothing / queue first. Quota second.

**5. "Need Hugging Face open-source models on managed compute plus agents."**
- Plausible answers: *Foundry project* / *hub-based project*.
- **Decisive constraint:** managed compute exists only in hub-based projects.
- **Answer:** a hub for that model. Foundry projects for agents. Recognise that the scenario needs both shapes, or a serverless alternative from the catalog.

---

## 17. Mock exam — 10 questions (answers at the end)

> Original questions in AI-103 style. Not real exam content.

**Q1.** Contoso's RigOpsAI API runs in Azure Container Apps with a user-assigned managed identity. It calls a Foundry deployment through `https://contoso-ai.openai.azure.com/openai/v1/`. After the security team sets `disableLocalAuth` to true, calls fail with **401**. The identity has Foundry User on the Foundry resource. The code requests a token for `https://cognitiveservices.azure.com/.default`. What should you do?
- A. Assign Foundry Owner to the identity
- B. Request the token for `https://ai.azure.com/.default`
- C. Re-enable local auth and store the key in Key Vault
- D. Add a private endpoint for the account

**Q2.** A European operator requires that **prompts and completions are processed only within the EU**. Traffic is variable, and the team wants the lowest pay-as-you-go price that meets the requirement. Which deployment type?
- A. Global Standard
- B. Data Zone Standard (EU)
- C. Regional Provisioned
- D. Global Batch

**Q3.** *(Select two.)* A developer has Owner on the subscription. They can create deployments in the portal, but their test app gets 403 calling the model. Which two role assignments would each **independently** fix the 403 with the least privilege?
- A. Foundry User on the Foundry resource
- B. Contributor on the resource group
- C. Foundry Owner on the Foundry resource
- D. Cognitive Services Usages Reader on the subscription
- E. Foundry Account Owner on the Foundry resource

**Q4.** A deployment has 60K TPM. Monitoring shows a peak of 38K TPM per minute, but users get 429 errors every morning at 07:00:00, when a scheduled job fires 200 requests at once. What is the **first** thing to change?
- A. Request a quota increase to 120K TPM
- B. Move to a provisioned deployment
- C. Spread the job's requests over time with a queue and jitter, and keep a single retry layer
- D. Increase the SDK's max retries from 2 to 10

**Q5.** Finance wants model spending for the "pilot" project **blocked** once it reaches $500 per month. Which option meets the requirement **today, using GA features only**?
- A. An Azure Cost Management budget at $500 with an email action
- B. An APIM AI gateway in front of the deployment, with `llm-token-limit` using a monthly token quota sized to $500
- C. Tag the project and use cost analysis
- D. Set the deployment's capacity to 1K TPM

**Q6.** You must lock a Foundry resource to private access. Agents must call tools inside your VNet. The resource already exists, with agents in use. Which statement is true?
- A. You can add network injection to the existing resource from the portal
- B. Outbound network injection cannot be added after creation. You must redeploy the resource with the agent subnet.
- C. A private endpoint alone gives agents outbound access to your VNet
- D. A managed virtual network can be disabled later if it causes problems

**Q7.** A provisioned deployment occasionally hits 100% utilization during month-end. You want those requests served instead of rejected, at standard token rates, with no code change. What do you configure?
- A. A second provisioned deployment and client-side failover
- B. `spilloverDeploymentName` on the provisioned deployment, pointing to a Global Standard deployment of the same model and version in the same resource
- C. Priority processing on the provisioned deployment
- D. A model router deployment

**Q8.** *(Select two.)* Your CI pipeline runs on GitHub-hosted runners. It deploys Bicep and then runs an evaluation against the dev Foundry project. After public network access is disabled, the Bicep step still succeeds but the evaluation step fails. Which two changes fix it with no secrets stored?
- A. Store a Foundry API key as a GitHub secret
- B. Run the evaluation step on a self-hosted runner inside the VNet
- C. Use OIDC workload identity federation for the runner's Azure login
- D. Re-enable public network access permanently
- E. Move the evaluation into the Bicep deployment

**Q9.** An agent built in a Foundry project has its own guardrail. The model deployment it uses has `Microsoft.DefaultV2`. A tester finds the agent allows content that the model's guardrail would have blocked. Why?
- A. Guardrails are merged, and the least strict level wins
- B. The agent's guardrail fully overrides the model's guardrail
- C. Guardrails apply only to the playground
- D. Guardrails don't apply to agents

**Q10.** RigOpsAI wants to answer *"Which work orders are blocked because a spare part is out of stock?"* across 2 million rows, accurately, for a single tenant. Which design is most appropriate?
- A. Embed every work order into a vector index and use RAG
- B. A typed tool that runs a parameterized SQL join, filtered by tenant, which the model calls; the model then explains the result
- C. Fine-tune a model on the work-order table
- D. Give the model a read-write SQL connection and let it write queries

---

## 18. Answer key

**Q1 — B.**
- The current Foundry audience is `https://ai.azure.com/.default`. A wrong audience gives **401** (authentication), not 403.
- A: the role is already correct, and it is about authorisation, not authentication.
- C undoes the security goal.
- D is networking and would not produce a 401.
- *Principle:* 401 = who are you (token), 403 = what may you do (role).

**Q2 — B.**
- Data Zone Standard processes inside the EU zone, and it is pay-per-token.
- A can process anywhere.
- C meets residency, but it is reserved capacity, not the lowest variable price.
- D is batch, not interactive, and global.
- *Constraint:* processing location vs. storage location.

**Q3 — A and C.**
- Both carry data actions. Foundry User is least privilege, and Foundry Owner also works.
- B and Contributor have no data actions.
- D only reads quota.
- E (Account Owner) manages projects and models but has **no data actions**.
- *Trap:* "Account Owner" sounds powerful.

**Q4 — C.**
- 200 simultaneous requests break the 1- or 10-second window, even though the minute total is fine. Smoothing fixes the cause.
- A and B buy capacity for a shape problem.
- D multiplies load during throttling (retry amplification).

**Q5 — B.**
- APIM `llm-token-limit` returns 403 once the period quota is exhausted, and it is GA.
- A only alerts.
- C only reports.
- D caps throughput, not monthly spending. It still allows continuous spending at 1K TPM, and it would break the pilot.
- Foundry cost controls can block, but they are **preview**, so they are excluded by "GA only".

**Q6 — B.**
- Network injection cannot be added or changed after creation. You redeploy.
- A is false.
- C: a private endpoint is **inbound** only.
- D: a managed VNet **cannot be disabled** once enabled.

**Q7 — B.**
- That is exactly what spillover does: same model and version, same resource, standard rates for the spilled requests, no code change when set on the deployment.
- A needs code and doubles the reserved cost.
- C is a Standard-family tier.
- D changes which model answers.

**Q8 — B and C.**
- The data plane is now private, so the runner must be inside the network. OIDC removes stored secrets.
- A adds a secret, and keys may be disabled anyway.
- D abandons the requirement.
- E: Bicep is control plane. It does not run evaluations.
- The Bicep step still works because ARM is not behind the resource's network rules.

**Q9 — B.**
- An agent-assigned guardrail replaces the model's guardrail entirely.
- A is false: there is no merging.
- C and D are false.

**Q10 — B.**
- This is a relational fact needing exact joins over current data, with tenant isolation enforced in code.
- A: similarity search cannot express "blocked because out of stock", and the result goes stale.
- C: a model cannot memorise live rows.
- D: read-write access lets an LLM change data, and it bypasses tenant enforcement.
- *Principle:* the model chooses the tool, and the tool computes the answer.

---

## 19. Completion checklist

**Concepts — can you explain, without notes:**
- [ ] Foundry resource vs. project vs. deployment, and where quota lives
- [ ] When a hub-based project is still required
- [ ] All Standard / Provisioned / Batch deployment types, and the at-rest vs. processing distinction
- [ ] TPM → RPM, the 1- or 10-second windows, the three causes of a 429, the rate-limit headers
- [ ] Retry amplification, and why RigOpsAI has one retry layer
- [ ] The five Foundry roles, and which carry data actions
- [ ] Token audience `ai.azure.com`, and 401 vs. 403
- [ ] Inbound (public access, private endpoint) vs. outbound (injection, managed VNet), and what each can't undo
- [ ] Which cost tools block and which only alert
- [ ] Guardrail = risk + intervention point + action. Agent guardrails override model guardrails.
- [ ] The evaluator families, and offline vs. continuous evaluation

**Built:**
- [ ] Exercise A: keyless call working, keys provably off, 403 reproduced and fixed
- [ ] Exercise B: per-tenant deployment routing + batch offload + policy, reviewed in chat
- [ ] Exercise C: burst vs. pool reduction diagnosed from evidence, recovery verified

**Self-assessment (score each 0–2; 18+ of 22 = ready for Module 2):**

| | 0 | 1 | 2 |
|---|---|---|---|
| Resource model | Confused | Can describe | Can design for a new client |
| Deployment types | Memorised names | Can pick one | Can defend it on residency + cost |
| Quota maths | — | Can read the numbers | Can size a peak and spot burst limits |
| Identity | Uses keys | Uses managed identity | Least-privilege roles in IaC |
| Networking | — | Knows private endpoints | Knows what breaks and what is irreversible |
| Cost controls | — | Knows budgets | Knows blocking vs. alerting, per tenant |
| Safety | — | Knows filters | Configures guardrails per agent |
| Observability | — | Has logs | OTel + metrics alerts + no tenant data in traces |
| Evals | — | Knows names | Has an eval gate in CI |
| IaC/CI | Portal clicks | Bicep | Bicep + OIDC + eval gate |
| Mock exam | < 6 | 6–8 | 9–10 |

**Gaps this module leaves for later:**
- agent tools, MCP and approval flows (Module 2)
- vision (Module 3)
- language and speech (Module 4)
- indexing, Foundry IQ and Content Understanding (Module 5)

**Revision priority:** §4 (deployment types) → §6 (roles) → §5 (quota) → §10.3 (guardrails). Those four sections hold most of this domain's exam questions.

---

### Sources (all read 2026-11-27)

- Study guide: https://learn.microsoft.com/en-us/credentials/certifications/resources/study-guides/AI-103
- What is Foundry: https://learn.microsoft.com/en-us/azure/foundry/what-is-foundry
- Foundry GA / preview table: https://learn.microsoft.com/en-us/azure/foundry/concepts/general-availability
- Planning: https://learn.microsoft.com/en-us/azure/foundry/concepts/planning
- RBAC: https://learn.microsoft.com/en-us/azure/foundry/concepts/rbac-foundry
- Authentication: https://learn.microsoft.com/en-us/azure/foundry/concepts/authentication-authorization-foundry
- Deployment types: https://learn.microsoft.com/en-us/azure/foundry/foundry-models/concepts/deployment-types
- Spillover: https://learn.microsoft.com/en-us/azure/foundry/openai/how-to/spillover-traffic-management
- Quota: https://learn.microsoft.com/en-us/azure/foundry/openai/how-to/quota · Limits: https://learn.microsoft.com/en-us/azure/foundry/openai/quotas-limits
- API lifecycle / v1: https://learn.microsoft.com/en-us/azure/foundry/openai/api-version-lifecycle
- .NET language support: https://learn.microsoft.com/en-us/azure/foundry/openai/supported-languages
- SDK overview: https://learn.microsoft.com/en-us/azure/foundry/how-to/develop/sdk-overview
- Private link: https://learn.microsoft.com/en-us/azure/foundry/how-to/configure-private-link
- Agent VNets: https://learn.microsoft.com/en-us/azure/foundry/agents/how-to/virtual-networks
- Managed VNet: https://learn.microsoft.com/en-us/azure/foundry/how-to/managed-virtual-network
- Model deployment policy: https://learn.microsoft.com/en-us/azure/foundry/how-to/model-deployment-policy
- Manage costs: https://learn.microsoft.com/en-us/azure/foundry/concepts/manage-costs
- AI gateway: https://learn.microsoft.com/en-us/azure/foundry/configuration/enable-ai-api-management-gateway-portal
- APIM llm-token-limit: https://learn.microsoft.com/en-us/azure/api-management/llm-token-limit-policy
- Monitoring reference: https://learn.microsoft.com/en-us/azure/foundry/openai/monitor-openai-reference
- Observability: https://learn.microsoft.com/en-us/azure/foundry/concepts/observability
- Guardrails: https://learn.microsoft.com/en-us/azure/foundry/guardrails/guardrails-overview
- Agent evaluators: https://learn.microsoft.com/en-us/azure/foundry/concepts/evaluation-evaluators/agent-evaluators
- ARM: https://learn.microsoft.com/en-us/azure/templates/microsoft.cognitiveservices/accounts/projects
- Build 2026 Foundry: https://devblogs.microsoft.com/foundry/whats-new-in-microsoft-foundry-build-2026/
- Agent Framework 1.0: https://devblogs.microsoft.com/agent-framework/microsoft-agent-framework-version-1-0/
- Ignite 2026 (secondary, trade press): https://virtualizationreview.com/articles/2026/11/17/microsoft-ignite-2026-top-azure-announcements-for-enterprise-it.aspx
