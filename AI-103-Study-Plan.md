# AI-103 — The Plan

**Exam:** AI-103 *Developing AI Apps and Agents on Azure* → **Microsoft Certified: Azure AI Apps and Agents Developer Associate**
**Written:** 2026-11-27. Every fact below was read from Microsoft Learn, NuGet or Azure pages on that date, unless it is marked ⚠️ *unverified*.
**For:** a .NET/Angular developer who also has a real app with AI features to apply each domain to.

---

## 0. How to use this file (read first in every new session)

This is the **only** file for AI-103. It holds:
- the strategy
- the week-by-week route
- the study notes
- the real-app build track
- the progress log (§11)

**Continuing in a new Claude session:** open this folder and say:

> *"Read `AI-103-Study-Plan.md`. I'm on week N, step X. Here's what I did: … Quiz me / explain Y / review my code."*

**Lessons:** each day's teaching is saved as study material in [`learn/`](learn/README.md), one file per day. Quizzes and grading stay in chat and in §11.

Claude's role in this plan (fixed):
1. Explain anything you're stuck on, from first principles.
2. Quiz you after every learning path, using hard scenario questions, with answers held back until you reply.
3. Review your lab or app code like a principal engineer.
4. Update §11 with your scores and what's next.
5. Re-check facts against Microsoft Learn whenever something looks changed. Azure AI changes monthly.

---

## 1. The strategy, and why it's built this way

| Decision | Why |
|---|---|
| **Microsoft's official AI-103 learning paths are the main road** | The four official paths (31 modules, about 30 hours) cover the exam's content in Microsoft's own words, with hands-on exercises. Re-writing them as custom modules is slower and goes out of date. |
| **Domain 1 gets its own reading list** | Domain 1 ("Plan and manage") is **25–30% of the exam**, but **no learning path covers it fully**: only one module touches it. This is the biggest trap in AI-103 prep. §4 fills it from the docs. |
| **Do the labs in Python** | The audience profile says "experience developing apps by using **Python**", and the course audience says "familiar with Python". Exam code snippets will be Python. The labs are short scripts. Your C#/TS skill makes this easy. |
| **Build in a real app, not a toy** | Your own app already has an AI layer. Each exam domain becomes a real improvement there. That is real experience, not a demo. |
| **Measure first, then study** | Microsoft's free practice assessment on day 1, taken cold, shows which domains are weak. Time goes there. |
| **Trends after the exam** | The exam is fixed (outline "as of April 16, 2026"). Trends (§10) are career depth. Study them once the certificate is done. |

```mermaid
flowchart LR
    P0["Phase 0<br/>Baseline<br/>practice assessment cold"] --> P1["Phase 1 · Weeks 1–6<br/>Learn: 4 paths + Domain 1 docs<br/>labs in Python"]
    P1 --> P3["Phase 3 · Week 7<br/>Exam prep<br/>re-take assessment · sandbox · book"]
    P0 -.-> P2["Phase 2 · alongside weeks 1–6<br/>Apply: one real-app change per domain"]
    P2 -.-> P3
    P3 --> P4["Phase 4 · after the exam<br/>Trends: MCP, A2A, evals in CI,<br/>agent identity, cost routing"]
```

**Time budget:** about 1–1.5 hours a day, roughly 8–10 hours a week. Seven weeks. Christmas week is the buffer.

| Week | Dates (Mon–Sun) | Focus |
|---|---|---|
| 0 | Sat 2026-11-28 | Baseline |
| 1 | 2026-11-30 → 12-06 | Path A (generative AI) + Domain 1 part 1 |
| 2 | 12-07 → 12-13 | Domain 1 part 2 (identity, network, quota, cost, safety, monitoring, CI/CD) |
| 3 | 12-14 → 12-20 | Path B (agents) modules 1–5 |
| 4 | 12-21 → 12-27 | Path B modules 6–10 (light week: holidays) |
| 5 | 12-28 → 2027-01-03 | Path D (vision + information extraction + AI Search) |
| 6 | 01-04 → 01-10 | Path C (text + speech) |
| 7 | 01-11 → 01-17 | Review, practice assessment again, exam sandbox, **take the exam** |

> **Updated 2026-11-27:** the time budget is now **2 hours every day from Fri 2026-11-27**, about 14 h a week instead of 8–10. Study starts **from scratch**: every topic covers what happens underneath, not only what to remember. Week 1 below runs Fri 11-27 → Thu 12-03. The table above will be re-dated at the end of week 1, based on the pace you actually achieve.

### Week 1, day by day (Fri 2026-11-27 → Thu 2026-12-03)

**Practice assessment: moved, not cold.** For a from-scratch start, a cold attempt would score low on every domain and tell us nothing about where to spend time. The first attempt is now **Fri 12-04 (day 8)**, after week 1. At that point the domain differences mean something.

**Each 2-hour day has the same shape:**
1. **10 min recall.** Claude quizzes you on yesterday. Answer from memory, with no notes.
2. **~90 min learn and do.** Read the Learn units and run the lab or experiment.
3. **20 min explain-back.** Write 5–8 sentences in your own words on that day's "underneath" question, then paste them to Claude. Claude marks what is wrong or vague. "Sounds right" is not a pass.

| Day | Date | Learn and do | The "underneath" question you must be able to answer | Plan § |
|---|---|---|---|---|
| 1 | Fri 11-27 | **A1** units 1–6 (~30 min). **A1 lab** (30 min): create the first Foundry resource and project in RG `rg-ai103-w1`. In the portal, find the endpoints, keys and project. | When your code "calls GPT", what objects sit between your HTTP request and the GPU (subscription → resource → deployment → model)? What does each one own: billing, security, quota, the name your code uses? | 4.1 |
| 2 | Sat 11-28 | **A2** (63 min, including a 20-min lab): catalog, benchmarks, deploy, evaluate. Deploy one model as **Global Standard, 10K TPM**. | Why is Global Standard the cheapest, with the most quota? What exactly moves between regions, and what never moves? Why does a PTU cost money while idle and a standard deployment doesn't? | 4.2 |
| 3 | Sun 11-29 | Python setup (§7). **A3** (53 min): Responses vs Chat Completions. Then **your own script with no API key** (the §8 snippet). Break it on purpose twice: wrong token audience, then remove your role. | Trace a keyless call step by step: who issues the token, what is inside it (audience, identity), who checks it, and why the wrong audience gives **401** but a missing role gives **403**. | 4.4 |
| 4 | Mon 11-30 | **Quota experiment** (no Learn module): read §4.3 and the Quota page. Lower the deployment to 1K TPM, then write a script that fires a burst and logs `x-ratelimit-*`, `retry-after-ms` and the status codes. | Why do you get a 429 when the per-minute graph is under the limit? How is TPM turned into RPM? Why does adding retries in every layer make it worse? | 4.3 |
| 5 | Tue 12-01 | **A4** (60 min): tools. Then write a **function-calling loop by hand**: model → `function_call` → your code runs it → `function_call_output` → model. | The model never runs your function. What does it actually emit, who executes it, and how many round-trips (and tokens) does one tool call cost? Where does `tool_choice` act? | 5 (D2) |
| 6 | Wed 12-02 | **A5** units 1–5 (~90 min): prompt engineering, RAG, fine-tuning, comparison. No lab today. | Prompt engineering vs RAG vs fine-tuning: what does each one change (the input, the knowledge available at call time, the weights)? For each of 3 example problems, pick one and give the reason. | 5 (D2) |
| 7 | Thu 12-03 | **A5 lab** (~45 min). **A6** (45 min): plan → map → measure → mitigate harms, and the guardrails lab. If any lab created AI Search, **delete it today**. | Where in the request flow does a guardrail run (input, tool call, tool response, output)? Why does an agent's guardrail *replace* the model's instead of adding to it? | 4.7 |
| 8 | Fri 12-04 | **Practice assessment, attempt 1** (https://aka.ms/AI103-PA, Chrome). Record each domain's score in the table in §11. Claude re-plans weeks 2–7 from the scores. | — | 11 |

**Cost for week 1:** a Global Standard deployment has **no idle cost**, because you pay only per token. You can keep `rg-ai103-w1` across the week. Things that do bill while idle: AI Search (Basic or higher) and any PTU deployment, so neither should exist overnight. Set the $20 budget alert on day 1.

**Missed a day?** Log it as `missed` in the daily log (§11) and carry the work forward. Don't double up: two 2-hour days back to back is fine, but don't squeeze two days into one evening. If two days are missed, day 8 moves back.

---

## 2. Exam facts (verified 2026-11-27)

| | |
|---|---|
| Duration | **120 minutes**. May have "interactive components". Microsoft does not publish which exams contain labs. |
| Passing score | 700 |
| Status | The cert page no longer says beta. Beta opened 2026-04-16. AI-102 retired **2026-06-30**. |
| Domain weights | Plan & manage **25–30%** · Generative AI & agents **30–35%** · Vision 10–15% · Text & speech 10–15% · Information extraction 10–15% |
| Preview features | "Most questions cover features that are GA. The exam may contain questions on Preview features if those features are commonly used." |
| During the exam | **Microsoft Learn is open** (learn.microsoft.com only), with no extra time. Learn to *find* things in the docs fast. |
| Booking | Pearson VUE, online or at a centre. Use a personal Microsoft account. Price depends on your country. ⚠️ The INR price was not visible. Check when booking. |
| Retake | After 24 hours. Exam Replay (a voucher plus a retake) exists. ⚠️ Current price/availability unverified. |
| Student discount | Not offered in India |
| Renewal | Yearly, with a free online assessment |
| Free practice assessment | **https://aka.ms/AI103-PA** (AI Skills Navigator; sign-in; unlimited attempts; rationale + links per question). Users report it works in Chrome, not Edge. |
| Exam sandbox (try the UI) | https://aka.ms/examdemo |
| Exam prep video | https://aka.ms/AI103-ExamPrep |
| Study guide (the source of truth) | https://learn.microsoft.com/en-us/credentials/certifications/resources/study-guides/AI-103 |

### What's different from AI-102 (so you ignore old material)

- **Removed:** Custom Vision training, CLU authoring, custom question answering. Old AI-102 dumps and courses teach these, so skip them.
- **New:**
  - agents and multi-agent orchestration
  - MCP and A2A
  - image and video generation (gpt-image, Sora 2)
  - Content Understanding
  - Foundry IQ (agentic retrieval)
  - guardrails and agent governance
  - approval flows
- **Renamed:**
  - Azure AI Foundry → **Microsoft Foundry**
  - Azure AI Services → **Foundry Tools**
  - Azure AI Search → **Foundry IQ (Azure AI Search)**
  - "Azure AI User" role → **Foundry User** (same GUID)

---

## 3. The official route — 4 learning paths, 31 modules, 1,826 min (about 30.4 h)

These are the paths in course **AI-103T00** (https://learn.microsoft.com/en-us/training/courses/ai-103t00). Durations come from the Learn catalog API. They are self-paced reading time, and labs take longer.

**Lab rules:**
- Exercises need **your own Azure subscription** with admin rights. There is no Learn sandbox.
- They are Python.
- Run each lab's cleanup.

### Path A — Develop generative AI apps in Azure · 412 min · 6 modules → **Week 1**
https://learn.microsoft.com/en-us/training/paths/develop-generative-ai-apps/

| # | Module | Min | Exam domain |
|---|---|---|---|
| A1 | [Plan and prepare to develop AI solutions on Azure](https://learn.microsoft.com/en-us/training/modules/prepare-azure-ai-development/) | 60 | D1 |
| A2 | [Select, deploy, and evaluate Microsoft Foundry models](https://learn.microsoft.com/en-us/training/modules/model-catalog-evaluate/) | 63 | D1, D2 |
| A3 | [Develop a generative AI chat app with Microsoft Foundry](https://learn.microsoft.com/en-us/training/modules/foundry-sdk/) | 53 | D2 |
| A4 | [Develop generative AI apps that use tools](https://learn.microsoft.com/en-us/training/modules/use-generative-ai-tools/) | 60 | D2 |
| A5 | [Optimize generative AI model performance with Microsoft Foundry](https://learn.microsoft.com/en-us/training/modules/optimize-generative-ai-model-performance/) | 131 | D2 |
| A6 | [Implement a responsible generative AI solution in Microsoft Foundry](https://learn.microsoft.com/en-us/training/modules/responsible-ai-studio/) | 45 | D1 |

### Path B — Develop AI agents on Azure · 642 min · 10 modules → **Weeks 3–4** (largest domain)
https://learn.microsoft.com/en-us/training/paths/develop-ai-agents-azure/

| # | Module | Min |
|---|---|---|
| B1 | [Develop AI agents with Microsoft Foundry and Visual Studio Code](https://learn.microsoft.com/en-us/training/modules/develop-ai-agents-azure-vs-code/) | 95 |
| B2 | [Integrate custom tools into your agent](https://learn.microsoft.com/en-us/training/modules/build-agent-with-custom-tools/) | 53 |
| B3 | [Integrate MCP Tools with Azure AI Agents](https://learn.microsoft.com/en-us/training/modules/connect-agent-to-mcp-tools/) | 51 |
| B4 | [Build knowledge-enhanced AI agents with Foundry IQ](https://learn.microsoft.com/en-us/training/modules/introduction-foundry-iq/) | 71 |
| B5 | [Integrate web-based knowledge into your agent with Web IQ](https://learn.microsoft.com/en-us/training/modules/get-started-web-iq/) | 50 |
| B6 | [Integrate your agent with Microsoft 365](https://learn.microsoft.com/en-us/training/modules/integrate-foundry-agent-with-m365/) | 74 |
| B7 | [Build agent-driven workflows using Microsoft Foundry](https://learn.microsoft.com/en-us/training/modules/build-agent-workflows-microsoft-foundry/) | 64 |
| B8 | [Develop an AI agent with Microsoft Agent Framework](https://learn.microsoft.com/en-us/training/modules/develop-ai-agent-with-semantic-kernel/) | 55 |
| B9 | [Orchestrate a multi-agent solution using the Microsoft Agent Framework](https://learn.microsoft.com/en-us/training/modules/orchestrate-semantic-kernel-multi-agent-solution/) | 73 |
| B10 | [Discover Microsoft Foundry agents with A2A](https://learn.microsoft.com/en-us/training/modules/discover-agents-with-a2a/) | 56 |

> ⚠️ **B7 note:** Foundry's visual **workflows retire on 2026-12-01**. New workflows go to Microsoft Agent Framework. Learn the *concepts* in B7 (sequential, human-in-the-loop, group chat). Don't invest in the portal designer.

### Path D — Extract insights from visual data on Azure · 426 min · 8 modules → **Week 5**
https://learn.microsoft.com/en-us/training/paths/insight-visual-data/ (it covers **both** vision and information extraction)

| # | Module | Min | Domain |
|---|---|---|---|
| D1 | [Develop a vision-enabled generative AI application](https://learn.microsoft.com/en-us/training/modules/develop-generative-ai-vision-apps/) | 43 | D3 |
| D2 | [Generate images with AI](https://learn.microsoft.com/en-us/training/modules/generate-images-azure-openai/) | 33 | D3 |
| D3 | [Generate videos with Microsoft Foundry (Sora 2)](https://learn.microsoft.com/en-us/training/modules/generate-video-with-foundry/) | 48 | D3 |
| D4 | [Analyze images with Content Understanding](https://learn.microsoft.com/en-us/training/modules/analyze-images-with-content-understanding/) | 43 | D3 |
| D5 | [Create a multimodal analysis solution with Azure Content Understanding](https://learn.microsoft.com/en-us/training/modules/analyze-content-ai/) | 60 | D5 |
| D6 | [Create an Azure Content Understanding client application](https://learn.microsoft.com/en-us/training/modules/analyze-content-ai-api/) | 60 | D5 |
| D7 | [Extract data with Azure Document Intelligence](https://learn.microsoft.com/en-us/training/modules/extract-data-with-document-intelligence/) | 71 | D5 |
| D8 | [Create a knowledge mining solution with Azure AI Search](https://learn.microsoft.com/en-us/training/modules/ai-knowldge-mining/) | 68 | D5 |

### Path C — Develop natural language solutions in Azure · 346 min · 7 modules → **Week 6**
https://learn.microsoft.com/en-us/training/paths/develop-language-solutions-azure-ai/

| # | Module | Min |
|---|---|---|
| C1 | [Analyze text with Azure Language in Foundry Tools](https://learn.microsoft.com/en-us/training/modules/analyze-text-ai-language/) | 46 |
| C2 | [Develop a text analysis agent with the Azure Language MCP server](https://learn.microsoft.com/en-us/training/modules/develop-text-analysis-agent-language-mcp/) | 52 |
| C3 | [Develop a speech-capable generative AI application](https://learn.microsoft.com/en-us/training/modules/develop-generative-ai-audio-apps/) | 43 |
| C4 | [Create speech-enabled apps with Azure Speech in Microsoft Foundry Tools](https://learn.microsoft.com/en-us/training/modules/create-speech-enabled-apps/) | 53 |
| C5 | [Develop a speech agent with the Azure Speech MCP server](https://learn.microsoft.com/en-us/training/modules/develop-speech-agent-speech-mcp/) | 52 |
| C6 | [Develop an Azure Speech Voice Live Agent in Microsoft Foundry](https://learn.microsoft.com/en-us/training/modules/develop-voice-live-agent/) | 52 |
| C7 | [Translate text and speech with Microsoft Foundry Tools](https://learn.microsoft.com/en-us/training/modules/translate-text-speech/) | 48 |

### Optional Applied Skills: free, lab-based, a good warm-up for "interactive" exam items

- [Get started developing agents in Microsoft Foundry](https://learn.microsoft.com/en-us/credentials/applied-skills/get-started-developing-agents-in-microsoft-foundry/) (beginner): after Path B.
- [Develop a Generative AI Chat App Using the Microsoft Foundry SDK](https://learn.microsoft.com/en-us/credentials/applied-skills/build-a-generative-ai-chat-app/) (intermediate; Python **or C#**): after Path A.
- A failed attempt locks you out for 72 hours, so do it when ready.

---

## 4. Domain 1 — the reading list no path gives you (Week 1–2)

Read these Microsoft Learn pages in this order. **The notes under each are the exam-relevant facts, already extracted.** Read the page, then check yourself against the notes.

### 4.1 The resource model — [What is Foundry](https://learn.microsoft.com/en-us/azure/foundry/what-is-foundry) · [Planning](https://learn.microsoft.com/en-us/azure/foundry/concepts/planning)

```mermaid
flowchart TB
    S["Subscription — QUOTA lives here<br/>(per region × model × deployment type, in TPM)"] --> FR
    FR["Foundry resource<br/>Microsoft.CognitiveServices/accounts · kind AIServices<br/>= security, network and billing boundary<br/>endpoints · disableLocalAuth · public access"] --> DEP["Model deployments<br/>(your code calls the DEPLOYMENT name)"]
    FR --> PR["Projects (accounts/projects)<br/>agents · files · evals · connections<br/>each has its own managed identity<br/>= the trust boundary for files"]
```

- **One Foundry resource with projects** replaces hub + Azure OpenAI + AI Services.
- An existing Azure OpenAI resource can be **upgraded in place**, keeping its endpoint and keys.
- **A hub-based project is still needed only for:** managed compute (open-source models such as Hugging Face on your VMs) and prompt flow. Agents are GA on Foundry projects and only preview on hubs.
- The new portal shows only Foundry projects. Hubs and standalone Azure OpenAI resources live in **Foundry (classic)**.
- **Endpoints:**
  - OpenAI v1: `https://<res>.openai.azure.com/openai/v1/` (no `api-version`)
  - Project: `https://<res>.services.ai.azure.com/api/projects/<project>`
- **Entra-only features** (keys don't work for them): agents, evaluations, datasets, Content Understanding, workflows, Toolboxes.
- The Assistants API **retires 2026-08-26**. The Responses API + Conversations replace it.
- Production topology advice: isolate per workload boundary. Use one resource with many projects for experimentation.

### 4.2 Deployment types — [Deployment types](https://learn.microsoft.com/en-us/azure/foundry/foundry-models/concepts/deployment-types) ← **the most-tested table**

| Type | SKU | Inference location | Billing |
|---|---|---|---|
| Global Standard | `GlobalStandard` | any region | per token. **Default**: cheapest, most quota, new models first |
| Data Zone Standard | `DataZoneStandard` | within US / EU / APAC zone | per token |
| Standard | `Standard` | within the geography | per token |
| Global / Data Zone / Regional Provisioned | `GlobalProvisionedManaged` / `DataZoneProvisionedManaged` / `ProvisionedManaged` | as named | reserved **PTU**, paid even when idle, consistent latency |
| Global / Data Zone Batch | `GlobalBatch` / `DataZoneBatch` | as named | **about 50% off**, 24-hour target, its own quota |
| Developer | `DeveloperTier` | no residency guarantee | fine-tuned model evaluation only, 24 h lifetime, no SLA |

- 🎯 **Data at rest stays in your geography for every type.** Only *processing* location differs. "Stored in the EU" still allows Global. "Processed only in the EU" needs Data Zone (EU) or Standard.
- **Spillover:** a provisioned deployment overflows (on 429/500/503) to a standard deployment of the **same model and version in the same resource**. Set it with `spilloverDeploymentName`, or per request with the `x-ms-spillover-deployment` header. The response header `x-ms-spillover-from-deployment` tells you it happened. [Spillover](https://learn.microsoft.com/en-us/azure/foundry/openai/how-to/spillover-traffic-management)
- **Priority processing** (pay more for speed) on Global/Data Zone Standard. **Flex** (cheaper, delay-tolerant) is preview.
- **Model router** deployment: Foundry picks the model per request, with balanced / cost / quality modes.

### 4.3 Quota and 429s — [Quota](https://learn.microsoft.com/en-us/azure/foundry/openai/how-to/quota) · [Limits](https://learn.microsoft.com/en-us/azure/foundry/openai/quotas-limits)

- Quota = **TPM per subscription × region × model × deployment type**. You allocate it to deployments. Standard `sku.capacity` is in **thousands of TPM**.
- **RPM is derived from TPM** at a model-specific ratio (e.g. 6 RPM per 1K TPM for older chat models, 1 per 1K for o3/o4-mini). Look up your model's ratio.
- 🎯 **Enforced over 1- or 10-second windows.** A burst gets a 429 even when the per-minute graph is well under the limit. Fix the *shape* first (queue, jitter, batch), then buy quota.
- **Causes of 429:** your limit; system capacity; temporary reduction of your effective limit in shared pools. You can see the last one when `x-ratelimit-limit-tokens` is **below** your configured TPM.
- **Headers:** `x-ratelimit-limit-/remaining-/reset-requests|tokens`, and `retry-after-ms` on a 429. Failed requests still count.
- **Retry amplification:** retries multiply across layers (SDK × HTTP handler × app × gateway). Keep **one** retry layer.
- Viewing quota needs **Cognitive Services Usages Reader at subscription scope**. A resource-group scope is not enough.
- Delete deployments **before** deleting a resource. Otherwise the quota stays locked for 48 h until purge.
- Usage tiers on the Standard family: exceeding the monthly tier means about 2× latency variance, not a block.

### 4.4 Identity — [Foundry RBAC](https://learn.microsoft.com/en-us/azure/foundry/concepts/rbac-foundry) · [Auth](https://learn.microsoft.com/en-us/azure/foundry/concepts/authentication-authorization-foundry)

| Role | Data actions (can call models)? | Notes |
|---|---|---|
| Foundry Agent Consumer | agents only | call agent endpoints |
| **Foundry User** | ✅ | **least privilege for apps and developers** |
| Foundry Project Manager | ✅ | + publish agents, assign Foundry User |
| Foundry Account Owner | ❌ | create projects, **manage deployments**, but **cannot call models** |
| Foundry Owner | ✅ | everything |
| Azure Owner / Contributor / Reader | ❌ | control plane only (Contributor can deploy models) |

- 🎯 Token audience: **`https://ai.azure.com/.default`**. Wrong audience = **401**. Missing role = **403**.
- Production: **`ManagedIdentityCredential`**, not `DefaultAzureCredential` (Microsoft warns about latency and probing). CI: **OIDC workload identity federation**, with no secret.
- `disableLocalAuth: true` turns API keys off. Managed identity can't be combined with key auth.
- Fine-tuning needs data + control plane: Foundry Owner, or Foundry User + Foundry Account Owner.
- Agent-scope role assignments **don't isolate project files**. The project is the trust boundary.
- Seeing cost needs Cost Management Reader / Reader. No Foundry role shows cost.
- Don't use "Azure AI Developer" (it is for AML/hubs). Don't assign `Cognitive Services*` roles, except Usages Reader.

### 4.5 Networking — [Private link](https://learn.microsoft.com/en-us/azure/foundry/how-to/configure-private-link) · [Agent VNets](https://learn.microsoft.com/en-us/azure/foundry/agents/how-to/virtual-networks) · [Managed VNet](https://learn.microsoft.com/en-us/azure/foundry/how-to/managed-virtual-network)

- **Inbound:**
  - public network access: Enabled / Disabled / selected networks
  - private endpoint: sub-resource `account`, with 3 DNS zones (`privatelink.cognitiveservices.azure.com`, `privatelink.openai.azure.com`, `privatelink.services.ai.azure.com`)
  - Removing a private endpoint does **not** make the resource public again.
- **Outbound for agents, BYO VNet:**
  - subnet delegated to `Microsoft.App/environments` (min /27, /24 recommended)
  - one per Foundry resource, in the same region
  - 🎯 **cannot be added or changed after creation; you redeploy**
- **Outbound, managed VNet:**
  - modes: allow internet / allow only approved / disabled
  - FQDN rules create a managed Azure Firewall, ports 80/443 only
  - 🎯 **cannot be disabled once enabled**
  - not creatable in the portal
- **Breaks in private mode:**
  - Computer Use, Image Generation and Logic Apps tools are not supported
  - workflow agents have no outbound injection
  - tracing over VNet is preview
  - an AI gateway created from the Foundry UI is public
- **CI with public access off:** use a self-hosted runner inside the VNet. ARM (Bicep) still works from outside.

### 4.6 Cost and governance — [Manage costs](https://learn.microsoft.com/en-us/azure/foundry/concepts/manage-costs) · [Model policy](https://learn.microsoft.com/en-us/azure/foundry/how-to/model-deployment-policy) · [llm-token-limit](https://learn.microsoft.com/en-us/azure/api-management/llm-token-limit-policy)

| Tool | Status | Blocks spending? |
|---|---|---|
| Cost Management budgets | GA | ❌ **alert only** |
| Foundry cost controls | Preview | ✅ |
| APIM `llm-token-limit` | GA | ✅ 429 on rate, **403** when the period quota is used up |
| Deployment TPM quota | GA | caps throughput, not money |

- Cost data lags **8–24 h**.
- Built-in policies (GA):
  - "Foundry model deployments should only use approved models": asset IDs match by **prefix**, so end them with `/`.
  - "…should meet eligibility requirements": `denyPreviewModels`, `onlyAllowDirectFromAzure`.
- Block a deployment type with a custom policy on `Microsoft.CognitiveServices/accounts/deployments/sku.name`.
- Cost formula to know: `cost per request = calls × (in_tokens × P_in + out_tokens × P_out) / 1M`. Input tokens usually dominate, so **prompt caching** (a stable prefix) and short tool results save the most.

### 4.7 Safety — [Guardrails](https://learn.microsoft.com/en-us/azure/foundry/guardrails/guardrails-overview)

- **Guardrail** = a set of controls. Each control = **risk + intervention point + action**.
- **Intervention points:** user input · tool call (preview) · tool response (preview) · output.
- **Risks:** hate, sexual, self-harm, violence, **user prompt attacks** (Prompt Shields), **indirect attacks**, protected material. Preview risks: groundedness, spotlighting, PII, task adherence.
- **Levels:** Low = blocks only high severity … **High = strictest**. Turning output filtering off needs Microsoft approval.
- Default: `Microsoft.DefaultV2`. 🎯 **An agent's guardrail fully replaces the model's. They do not merge.**
- Guardrails are GA for models and preview for agents.
- Prompt Shields: user-prompt detection is **on** by default, document-attack detection is **off** by default.
- Groundedness detection retires 2027-04-30.

### 4.8 Monitoring, tracing, evaluation — [Monitor reference](https://learn.microsoft.com/en-us/azure/foundry/openai/monitor-openai-reference) · [Observability](https://learn.microsoft.com/en-us/azure/foundry/concepts/observability) · [Agent evaluators](https://learn.microsoft.com/en-us/azure/foundry/concepts/evaluation-evaluators/agent-evaluators)

- **Metrics to alert on:**
  - Requests by `StatusCode` (429 share)
  - Processed Prompt / Generated Completion Tokens
  - Normalized Time to First Byte
  - Provisioned-managed Utilization V2
  - Blocked Volume / Harmful Volume Detected
  - Prompt Token Cache Match Rate
- Tokens-per-second metrics are **not available for Standard** deployments.
- **Tracing:**
  - OpenTelemetry → Application Insights
  - GA for prompt, hosted and external agents
  - Viewing needs Foundry User + **Azure Monitor Reader** on App Insights
  - Keep prompt text out of traces in production
- **Evaluators** (1–5, pass at 3):
  - RAG: Groundedness, Relevance, Retrieval, Response Completeness
  - Agent: **Task Adherence**, Intent Resolution, Task Completion, **Tool Call Accuracy**, Tool Selection, Tool Input Accuracy, Tool Output Utilization, Tool Call Success
  - Quality: Coherence, Fluency
  - Safety: violence, hate, …
  - The rubric evaluator is the recommended primary measure.
- **Run modes:** offline (dataset) · continuous (sampled production) · scheduled · **AI Red Teaming Agent** (preview, PyRIT, metric = Attack Success Rate).

### 4.9 CI/CD

- **Bicep types:**
  - `Microsoft.CognitiveServices/accounts` (kind `AIServices`, `allowProjectManagement: true`, `customSubDomainName`, `disableLocalAuth`)
  - `accounts/projects`
  - `accounts/deployments` (`sku.name` = deployment type, `sku.capacity` = K TPM, `versionUpgradeOption`, `raiPolicyName`, `spilloverDeploymentName`)
- Microsoft's templates: `github.com/microsoft-foundry/foundry-samples` → `infrastructure/infrastructure-setup-bicep`.
- **Pipeline shape:** build → `what-if` → **eval gate** → deploy → smoke test. GitHub → Azure via OIDC.

---

## 5. Study notes for Domains 2–5 (check yourself after each path)

### Domain 2 — Generative AI and agents (30–35%) · after Paths A + B

- **Agent types now:**
  - **prompt agents** (configured: model + instructions + tools; Foundry runs them)
  - **voice prompt agents** (Voice Live)
  - **hosted agents** (your code: Agent Framework, LangGraph, the OpenAI/Anthropic SDKs; Foundry hosts the container with its own Entra identity)
- Workflows are no longer an agent type.
- **The Responses API is the single way to call agents.**
  - Runtime objects: **agent · conversation · response**.
  - Agents are identified by **name + version**, with no GUID. Versions are snapshotted automatically.
  - Calling with the definition in your code = an "ephemeral agent".
- **Publishing** gives a stable endpoint, distributed via Teams / M365 Copilot / the Entra Agent Registry. Protocols include **A2A (v1.0 GA)**.
- **Tools:**

  | Group | Tools |
  |---|---|
  | In a Toolbox or direct | MCP, web search, Foundry IQ, code interpreter, file search, OpenAPI, A2A, browser automation (GA) |
  | Direct only | function calling (client-side), Bing grounding, computer use, image generation (preview), SharePoint, Fabric data agent, Azure Functions |

  - `tool_choice`: auto / required / none.
  - Tools need both **model and region** support.
- **Toolbox:** one MCP-compatible endpoint for many tools, with central auth, guardrails on tool input and output, versioning, and `tool_search` so hundreds of tool definitions don't flood the context.
- 🎯 **Human approval:**
  - **Foundry MCP:** `require_approval="always"` → the agent emits `mcp_approval_request` → you reply with `mcp_approval_response` (`approval_request_id`, `approve`).
  - **Agent Framework:** .NET `ApprovalRequiredAIFunction` → `ToolApprovalRequestContent` → `CreateResponse(true/false)`. Python `@tool(approval_mode="always_require")`.
- **Microsoft Agent Framework:**
  - successor to Semantic Kernel + AutoGen; 1.0 GA (Apr 2026) for .NET and Python
  - .NET types: `AIAgent`, `ChatClientAgent`, `AgentSession`, `AsAIAgent(...)`. Python: `pip install agent-framework`
  - **Orchestrations:** Sequential · Concurrent · **Handoff** · Group Chat · **Magentic** (a manager coordinates specialists)
  - Middleware: agent-run, function-calling, chat-client
  - Use an **agent** for open-ended tasks and a **workflow** when the steps are fixed
- **Memory** (preview): user profile, chat summary and procedural memory. Phases: extract → consolidate → retrieve. 100 scopes per store, 10k memories per scope, **no VNet support**. Use a knowledge base for curated org content, file search for user documents, and memory for learned per-user context.
- **Reasoning models:**
  - reasoning tokens are **billed as output**
  - cap them with `max_output_tokens` (Responses) or `max_completion_tokens` (Chat Completions)
  - `reasoning_effort` has model-specific values (none … max)
  - `developer` role ≈ system
- **Structured outputs:**
  - `response_format: json_schema, strict: true` (Chat) or `text.format` (Responses)
  - every field `required` (use a `null` union for optional), `additionalProperties: false`
  - ≤100 properties, 5 levels deep
  - no `minLength`/`pattern`/`minimum`…
  - set `parallel_tool_calls: false`
  - **JSON mode ≠ structured outputs:** JSON mode only guarantees valid JSON, not your schema
- **Fine-tuning:** SFT and DPO (gpt-4.1 family, gpt-4o), RFT (o4-mini, gpt-5). Distillation = SFT on teacher-generated data. Developer tier for evaluating the result.
- **Evaluating an agent (Python):**
  1. Upload a JSONL dataset.
  2. `client.evals.create(... testing_criteria=[builtin.<name> ...])`.
  3. `client.evals.runs.create(... target azure_ai_agent)`.

### Domain 3 — Computer vision (10–15%) · after Path D 1–4

- **Image generation:**
  - gpt-image family: gpt-image-2, 2.5-flare (fastest) and 2.5-sunburst (best editing) are GA; gpt-image-1.x is limited-access preview
  - **DALL-E 3 retired 2026-03-04**
  - Endpoints: `images/generations`; `images/edits` (multipart, up to 16 input images)
  - **Inpainting** = `mask` PNG of the same size, where **transparent pixels mark the edit area**
  - Controls: `size`, `quality` (low/medium/high, plus xhigh/max on 2.5), `n` 1–10, `background: transparent` (PNG), `output_format` png/jpeg (no webp), `input_fidelity` (edits; keeps faces), streaming with `partial_images`
  - Default 5 images/min per deployment
  - FLUX models (Black Forest Labs) are also sold by Azure: FLUX.2 takes multiple reference images
- **Video, Sora 2** (preview):
  - **asynchronous job**: create → poll → download, typically 1–5 min
  - `seconds` 4/8/12; `size` 720x1280 default or 1280x720
  - `input_reference` image = first-frame anchor, which must match the output size
  - **remix** with `remix_video_id` for targeted edits
  - billed per second
  - blocks IP and photorealistic people
- **Vision in chat models:**
  - `image_url` (URL or base64); for blob access use a SAS or a managed identity + Storage Blob Reader
  - `detail`: `low` (512px, cheapest) / `high` (tiles) / `auto`
  - Captions, visual QA and alt-text are *prompting*, not a separate API
- **Content Understanding (images and video):**
  - API `2025-11-01` GA; `2026-06-01-preview` adds agentic mode
  - video analyzers: `prebuilt-videoAnalysis` / `prebuilt-videoSearch` → transcript (WEBVTT), key frames, shots
  - `enableSegment` + `contentCategories` for custom segments
  - about 1 fps, frames resized to 512×512
- **Image Analysis 4.0 is deprecated and retires 2028-09-25.** Use GPT models / Content Understanding / Document Intelligence / Face instead. Custom Vision-style training inside Image Analysis retired in 2025.
- **Safety:**
  - Content Safety *Analyze Image* (4 harm categories). Analyze Multimodal is preview and **retires 2027-04-30**
  - 🎯 **Indirect prompt injection via text in images or documents** → Prompt Shields document attacks + spotlighting (preview) + treat extracted text as untrusted
  - **Provenance:** Content Provenance Detection API (preview) detects **C2PA** credentials and watermarks

### Domain 4 — Text analysis and speech (10–15%) · after Path C

- **Azure Language now:**
  - **Recommended:** PII (text/conversation/document), language detection, NER, text analytics for health
  - **Legacy:** CLU (retires **2029-03-31**), custom text classification, key phrases, sentiment/opinion mining, summarization, question answering
  - Microsoft points new NLU work to **LLMs in Foundry**
  - The **Language MCP server** and intent-routing agents are preview
- **Translator:**
  - text API `2026-06-06` GA, with breaking changes vs v3: `inputs`/`value`
  - choose **NMT or an LLM deployment** per request; the LLM option needs a Foundry resource and supports tone and gender
  - NMT is billed per character, LLM per token
  - document translation: async batch (Blob + SAS or managed identity) or sync single-file; glossaries; custom models
- **Speech:**
  - STT: real-time · fast transcription (files) · batch (async REST) · **custom speech** (acoustic/language/pronunciation data)
  - TTS: neural voices (SSML: pitch/rate/volume) · HD voices · batch synthesis for audio over 10 min
  - **Custom neural voice is limited access**
  - Speech translation: speech→speech / speech→text in real time
- **Voice Live API:** managed speech-to-speech over **WebSocket** (STT + model + TTS in one), compatible with Realtime API events, with noise suppression, end-of-turn detection, function calling and avatars.
- **Audio models in Foundry:**
  - `gpt-realtime` (GA) and newer realtime models
  - `gpt-live-transcribe` (recommended for real-time transcription)
  - `gpt-transcribe` (files, 25 MB)
  - `gpt-4o-mini-tts`
  - realtime models bill by duration
- **Structured extraction from text:** structured outputs (Domain 2 notes), or Content Understanding fields with confidence + grounding.

### Domain 5 — Information extraction and grounding (10–15%) · after Path D 5–8

- **Azure AI Search = "Foundry IQ (Azure AI Search)".**
  - Vector algorithms: **HNSW** (approximate; `m`, `efConstruction`, `efSearch`, metric cosine/dotProduct/euclidean) vs **exhaustive KNN** (exact). An HNSW field can still run `"exhaustive": true` per query.
  - **Hybrid** = text + vector merged with **RRF**. Hybrid + **semantic ranker** gives the best relevance in Microsoft's benchmark.
  - **Compression:** scalar int8 (about 4×) · binary (1-bit, up to about 28×, best above 1,024 dimensions) · rescoring with oversampling · `truncationDimension` (Matryoshka, text-embedding-3) · `Edm.Half`.
  - **Indexer → skillset → index:**
    - Built-in skills: OCR, Image Analysis, entity recognition, PII, translation, key phrases
    - **Utility skills:** Text Split, Text Merge, Shaper, Conditional, Document Extraction
    - **Azure-hosted skills:** Azure OpenAI Embedding (**integrated vectorization**), **GenAI Prompt**, **Content Understanding**
    - **Document Layout skill** for structure-aware chunking, with **index projections** (one document → many chunks)
    - **Custom skills:** Web API or AML
  - **Tiers:** Free, Basic, S1–S3, S3 HD (many small indexes), L1/L2 (storage-optimized), and **Serverless** (consumption, billed since 2026-09-13; no private indexers).
- **Agentic retrieval / knowledge bases:**
  - A **knowledge base** = knowledge sources + an optional LLM for **query planning** and **answer synthesis**.
  - It splits the question into sub-queries run in parallel, semantic-reranks and merges them, and returns answer + **activity log** + **references**.
  - Reasoning effort: minimal / low / medium.
  - API `2026-04-01` GA (sources `searchIndex`, `azureBlob`, `indexedOneLake`, `web`).
  - API `2026-10-01` GA adds model-backed planning, answer synthesis, messages, and **document-level permission filtering** for Blob/ADLS/indexed SharePoint.
  - Agents connect with the **Foundry IQ tool**.
- **Content Understanding:**
  - analyzers (prebuilt or custom) for **document, image, audio, video**
  - output = **Markdown** (for RAG) or **JSON fields** matching your schema
  - field methods: **extract** (documents only), **classify**, **generate**
  - `estimateFieldSourceAndConfidence` gives confidence + grounding
  - uses **your own** Foundry model deployments, so guardrails come from them
  - `prebuilt-read` / `prebuilt-layout` need no LLM
  - pro mode (multi-step reasoning across documents, documents only, no grounding/confidence) is preview; the 2026-06 preview adds an "agentic mode"
- **Document Intelligence** v4.0 (`2024-11-30` GA): Read (OCR), **Layout**, prebuilt (invoice, receipt, ID…), custom models.
- 🎯 Microsoft's guidance:
  - OCR/layout only → Content Understanding prebuilt-read/layout
  - standard forms (invoices) → a Document Intelligence prebuilt model, or a CU prebuilt analyzer if one fits
  - custom fields across modalities → a Content Understanding custom analyzer

---

## 6. Phase 2 — the real-app build track (one real change per domain)

The idea is to apply each domain to **a real app you own** that already calls an LLM, instead of only running toy labs. The changes below assume a typical app AI layer:
- one interface for model calls
- a set of tools the model can call
- a per-customer usage budget
- per-request usage and cost logging
- a cloud deployment

> Plan each change in that app's own repo and session, following its rules. This list says *what* each domain becomes. That session decides *how*.

| Week | Domain | Change in your app | What it teaches |
|---|---|---|---|
| 1–2 | D1 | **Keyless model provider.** Call a Foundry `/openai/v1/` deployment with an Entra token from a managed identity (audience `https://ai.azure.com/.default`) instead of an API key. Deploy the Foundry resource with `disableLocalAuth: true` + Foundry User for the app's identity, in Bicep. Compare your app's own budget logic with an APIM `llm-token-limit`. | Resource model, deployment type, identity, quota headers, cost |
| 2 | D1 | **Measure 429 behaviour.** Log the `x-ratelimit-*` headers per request in your usage log. Alert on 429 share. | Rate limits, monitoring |
| 3–4 | D2 | **Approval for writes.** Audit which tools *write*. Each one must return a proposal a person approves before it executes (compare with Foundry's `mcp_approval_request` pattern). | Human-in-the-loop, tool governance |
| 4 | D2 | **Evaluate the assistant with Foundry evaluators.** Export a set of real user questions as JSONL. Run Tool Call Accuracy, Task Adherence and Groundedness in Foundry. Keep the score as a baseline. | Agent evaluation, error analysis |
| 5 | D3 | **Read photos.** One tool: send a photo (`detail: low` first) and get structured observations back (structured outputs). Treat text inside photos as untrusted (indirect injection). | Multimodal understanding, safety |
| 5 | D5 | **Ground answers in your documents.** Index procedures and manuals into a knowledge base (hybrid + semantic) with **document-level permissions**, then answer with references. Try Content Understanding `prebuilt-layout` on a spec sheet. | Indexing, hybrid search, agentic retrieval, extraction |
| 6 | D4 | **Report summaries and PII.** Summarise a long report into a fixed JSON schema. Run PII detection before any text leaves the tenant boundary. Optional: voice input via Speech fast transcription. | Structured outputs, Language, Speech |

**Cost guard for Phase 2:**
- Use Global Standard, pay-per-token deployments only.
- **Never** create provisioned (PTU) deployments for practice. They bill hourly, including idle hours.
- Delete deployments when a week is done.

---

## 7. Lab environment and money

| Option | What you get | Use it for |
|---|---|---|
| **Azure free account** | **$200 credit for 30 days**, plus 12 months of free services and 65+ always-free services. Card + phone required. Afterwards, upgrade to pay-as-you-go. | Weeks 1–4 labs |
| Pay-as-you-go (after the credit) | Per-token billing | Weeks 5–7. Labs cost very little if cleaned up. |
| Azure for Students | $100 / 12 months, no card, needs a university email | Only if eligible |

⚠️ The free-credit page doesn't say whether the $200 covers Foundry model tokens. Check Cost Management after your first lab.

**Rules that keep the bill near zero:**
1. One resource group per week, deleted at the end of the week.
2. Global Standard deployments with small capacity (10–20K TPM).
3. No PTU. Avoid long video generation runs (Sora bills per second). Image generation in small numbers only.
4. AI Search: **Free** tier for learning (one per subscription), or delete Basic the same day.
5. Set a Cost Management **budget alert** at $20. It only alerts, so also check daily during lab weeks.

**Python setup for the labs** (once):
```powershell
winget install Python.Python.3.12
python -m venv .venv; .\.venv\Scripts\Activate.ps1
pip install azure-identity azure-ai-projects openai
az login
```

---

## 8. Read-it-in-Python cheat sheet (the exam shows Python)

```python
# Keyless call to a Foundry deployment over the v1 API
from openai import OpenAI
from azure.identity import DefaultAzureCredential, get_bearer_token_provider
tp = get_bearer_token_provider(DefaultAzureCredential(), "https://ai.azure.com/.default")
client = OpenAI(base_url="https://<res>.openai.azure.com/openai/v1/", api_key=tp)   # OpenAI(), not AzureOpenAI()
r = client.responses.create(model="<DEPLOYMENT name>", input="…")
print(r.output_text)

# Project client: agents, evals, datasets
from azure.ai.projects import AIProjectClient
project = AIProjectClient(endpoint="https://<res>.services.ai.azure.com/api/projects/<p>",
                          credential=DefaultAzureCredential())
openai = project.get_openai_client()             # OpenAI client scoped to the project
conv = openai.conversations.create()
resp = openai.responses.create(conversation=conv.id, input="…",
        extra_body={"agent_reference": {"name": "rigops-helper", "type": "agent_reference"}})

# Agent Framework tool that needs a human yes/no
from agent_framework import tool
@tool(approval_mode="always_require")
def close_work_order(order_id: str) -> str: ...
```

| Spot this | Meaning |
|---|---|
| `OpenAI(base_url=".../openai/v1/")` | The current v1 API, with no `api-version` |
| `AzureOpenAI(api_version="2024-…")` | The older dated-version style. Still seen, not the current recommendation. |
| `model="…"` | Always the **deployment** name |
| `require_approval="always"` | An MCP tool needs approval |
| `response_format={"type":"json_schema", "strict": True}` | Structured outputs |

**C# equivalents** (verified by compiling on .NET 10, 2026-11-27):
- the `OpenAI` 2.15.0 `ChatClient(model, new BearerTokenPolicy(credential, "https://ai.azure.com/.default"), new OpenAIClientOptions { Endpoint = … })`. This constructor is marked experimental (`OPENAI001`), so suppress the warning at that line.
- `Azure.AI.Projects` 3.0.0: `new AIProjectClient(uri, credential)`, `.ProjectOpenAIClient.GetProjectResponsesClientForModel(...)`, `.Deployments.GetDeploymentsAsync()`.

---

## 9. Phase 3 — exam week checklist (Week 7)

- [ ] Re-take the practice assessment. Target **≥ 85%** on two attempts with different question sets.
- [ ] Re-read §4.2 (deployment types), §4.4 (roles), §4.3 (quota), §4.7 (guardrails). Most Domain 1 points come from these four.
- [ ] Ask Claude for a 30-question hard mock built from your weakest domain.
- [ ] Practise **finding answers on Microsoft Learn in under 60 seconds**, since it's open during the exam: deployment types table, RBAC page, guardrails page, structured outputs page.
- [ ] Try the exam sandbox (aka.ms/examdemo), so the UI holds no surprises.
- [ ] Book at least 3 days ahead. Online proctoring needs a clean desk and a webcam check.

**Ten traps that decide answers:**
1. Owner gets **403** calling a model → assign Foundry User. Owner has no data actions.
2. 401 + keys disabled → wrong token **audience**.
3. "Stored in EU" ≠ "processed in EU".
4. 429 below the per-minute limit → per-second windows. Smooth the burst before buying quota.
5. Budgets **alert**. APIM token quota / Foundry cost controls **block**.
6. Agent guardrail **replaces** the model guardrail.
7. Network injection and managed VNet are **one-way doors** (no change after create / no disable).
8. Hub only for **managed compute / prompt flow**.
9. JSON mode ≠ structured outputs.
10. Foundry workflows retire **2026-12-01**. Agent Framework is the forward path.

---

## 10. Phase 4 — after the exam: what production teams do now

Each line below gives the current state as found on 2026-11-27.

| Topic | Where it stands | Why it matters to you |
|---|---|---|
| **MCP spec 2026-07-28** | Stateless (no `initialize`, no session header), OAuth Protected Resource Metadata (RFC 9728), issuer validation, Streamable HTTP (SSE deprecated) | An app's tools could be exposed as an MCP server. Design them as stateless and tenant-checked. |
| **A2A 1.0** | GA in Foundry publishing. Linux Foundation, 150+ organisations | Only needed when your agents must talk to other vendors' agents |
| **Entra Agent ID** | GA; agent identity lifecycle GA (Ignite 2026) | One identity per agent, so audit logs say *which* agent acted |
| **Toolboxes + MCP firewall** | Toolbox GA per the Foundry GA table; MCP firewall preview (Ignite 2026, secondary source) | Central control of what tools agents may call |
| **Evals in CI** | Industry practice (Microsoft, Anthropic engineering posts) | A golden set of real user questions run on every prompt change, with judges calibrated against human labels |
| **OpenTelemetry GenAI conventions** | Still "Development" (unstable) | Pin versions. Tag every span with tenant ID. |
| **Context engineering** | Anthropic and Microsoft guidance | Load data just in time, keep the tool list small (Toolbox `tool_search`), keep the prompt prefix stable for caching |
| **OWASP Top 10 for LLM apps and agentic apps** | Agentic list published 2025-12; ⚠️ the 2026 LLM edition's contents were seen only in secondary sources | Excessive agency, prompt injection, cross-tenant vector leakage. Use it as the security review checklist. |
| **Model router, SLMs, batch** | Router available; batch about 50% off | Route easy questions to small models, and test with evals before trusting the router |

---

## 11. Progress log (update this every session)

| Date | Week/step | Done | Score / result | Next |
|---|---|---|---|---|
| 2026-11-27 | — | Plan written | — | Week 0: practice assessment, cold |
| 2026-11-27 | — | Re-planned: 2 h/day, from scratch, cold assessment moved to day 8 | — | Week 1 day 1 |
| 2026-11-27 | W1 · D1 | Day 1 partly done: cold diagnostic and the first lesson. A1 and its lab not started. | — | Day 2: finish day 1's carry-forward first, then start A2. Re-plan if the week slips. |
| | | | | |

**Daily log (week 1).** Status is one of `done`, `partial` or `missed`. The explain-back grade is Claude's: ✅ solid · 🟡 vague · ❌ wrong.

| Day | Date | Status | Minutes | Covered | Recall quiz | Explain-back | Carry forward |
|---|---|---|---|---|---|---|---|
| 1 | Fri 11-27 | partial | — | Cold answer on how a request reaches the model: broad shape right (HTTP + JSON, cloud processes, reply), the layers unknown. Taught the resource model, the 10-step journey with error codes, tokens, and deployment name ≠ model name (lesson `learn/W1-D1`). | Deployment-name question: unsure → taught (404 `DeploymentNotFound` at step ④) | not done | Read `learn/W1-D1` · A1 units 1–6 + lab in `rg-ai103-w1` · set the $20 budget alert · check the subscription type (pay-as-you-go or credit) · explain-back. **Do these first on day 2.** |
| 2 | Sat 11-28 | | | | | | |
| 3 | Sun 11-29 | | | | | | |
| 4 | Mon 11-30 | | | | | | |
| 5 | Tue 12-01 | | | | | | |
| 6 | Wed 12-02 | | | | | | |
| 7 | Thu 12-03 | | | | | | |
| 8 | Fri 12-04 | | | | | | |

**Practice assessment scores**

| Attempt | Date | Overall | D1 Plan | D2 GenAI+Agents | D3 Vision | D4 Text+Speech | D5 Extraction |
|---|---|---|---|---|---|---|---|
| 1 (cold) | | | | | | | |
| 2 | | | | | | | |
| 3 | | | | | | | |

**Path checklist**
- [ ] Domain 1 reading list (§4.1 – §4.9)
- [ ] Path A: A1 · A2 · A3 · A4 · A5 · A6
- [ ] Path B: B1 · B2 · B3 · B4 · B5 · B6 · B7 · B8 · B9 · B10
- [ ] Path D: D1 · D2 · D3 · D4 · D5 · D6 · D7 · D8
- [ ] Path C: C1 · C2 · C3 · C4 · C5 · C6 · C7
- [ ] Real app: keyless provider · 429 logging · write approvals · Foundry evals baseline · photo reading · grounded documents · report summary + PII
- [ ] Exam booked: ____ · Exam taken: ____ · Result: ____

---

## 12. Sources (all read 2026-11-27)

- Study guide: https://learn.microsoft.com/en-us/credentials/certifications/resources/study-guides/AI-103
- Certification page: https://learn.microsoft.com/en-us/credentials/certifications/azure-ai-apps-and-agents-developer-associate/
- Course AI-103T00: https://learn.microsoft.com/en-us/training/courses/ai-103t00
- Learn catalog API (durations): https://learn.microsoft.com/api/catalog/
- Practice assessments: https://learn.microsoft.com/en-us/credentials/certifications/practice-assessments-for-microsoft-certifications
- Exam experience: https://learn.microsoft.com/en-us/credentials/support/exam-duration-exam-experience
- Foundry docs: https://learn.microsoft.com/en-us/azure/foundry/ (what-is-foundry, planning, rbac-foundry, deployment-types, quota, guardrails, observability, agents/overview, agents/concepts/toolbox-overview, agents/how-to/tools/model-context-protocol, agents/concepts/what-is-memory, agents/concepts/workflow, openai/how-to/reasoning, openai/how-to/structured-outputs)
- Agent Framework: https://learn.microsoft.com/en-us/agent-framework/overview/ · tool approval: https://learn.microsoft.com/en-us/agent-framework/agents/tools/tool-approval
- AI Search: https://learn.microsoft.com/en-us/azure/search/ (vector-search-ranking, vector-search-how-to-quantization, cognitive-search-predefined-skills, search-sku-tier, agentic-retrieval-how-to-migrate)
- Content Understanding: https://learn.microsoft.com/en-us/azure/ai-services/content-understanding/overview
- Image generation: https://learn.microsoft.com/en-us/azure/ai-foundry/openai/how-to/dall-e · Sora 2: https://learn.microsoft.com/en-us/azure/ai-foundry/openai/concepts/video-generation
- Language: https://learn.microsoft.com/en-us/azure/ai-services/language-service/overview · Translator: https://learn.microsoft.com/en-us/azure/ai-services/translator/text-translation/overview · Speech: https://learn.microsoft.com/en-us/azure/ai-services/speech-service/overview · Voice Live: https://learn.microsoft.com/en-us/azure/ai-services/speech-service/voice-live
- Content Safety: https://learn.microsoft.com/en-us/azure/ai-services/content-safety/overview
- Azure free account: https://azure.microsoft.com/en-us/pricing/purchase-options/azure-account
- Build 2026 Foundry: https://devblogs.microsoft.com/foundry/whats-new-in-microsoft-foundry-build-2026/ · Agent Framework 1.0: https://devblogs.microsoft.com/agent-framework/microsoft-agent-framework-version-1-0/
- MCP changelog: https://modelcontextprotocol.io/specification/2026-07-28/changelog
