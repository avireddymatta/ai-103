# AI-103 → Production: building AI apps and agents on Microsoft Foundry with .NET

A study series and working code for **Microsoft Certified: Azure AI Apps and Agents Developer Associate (exam AI-103)**.

It is written for people who want to *pass the exam* **and** *run AI in production*. Every topic is taught three ways:
- the exam objective
- the mechanism underneath it
- the industry practice as of late 2026

A single running case study carries all of it: **RigOpsAI**, a multi-tenant SaaS for drilling operations.

> Exam objectives verified 2026-11-27 against the [official study guide](https://learn.microsoft.com/en-us/credentials/certifications/resources/study-guides/AI-103) ("Skills measured as of April 16, 2026").
> Independent study material. Not affiliated with or endorsed by Microsoft. Mock questions are original, not exam content.

---

## What's in this repo

```mermaid
flowchart TB
    IDX["00-INDEX.md<br/>exam facts · full syllabus · module plan"] --> M1
    M1["Module 1 — Plan & manage<br/>(25–30%)"] --> M2["Module 2 — Generative AI & agents<br/>(30–35%)"]
    M2 --> M3["Module 3 — Computer vision"] & M4["Module 4 — Text & speech"] & M5["Module 5 — Information extraction & grounding"]
    M3 & M4 & M5 --> CAP["Capstone — integrated RigOpsAI architecture review"]
    M1 -. builds .-> S1["src/RigOpsAI.Foundation<br/>keyless .NET 10 API"]
    M1 -. builds .-> I1["infra/main.bicep<br/>Foundry + project + deployment + role"]
```

| Path | What it is | Status |
|---|---|---|
| [`00-INDEX.md`](00-INDEX.md) | Exam facts, AI-102 → AI-103 changes, all 64 skill bullets, module plan | ✅ |
| [`AI103_Module_01_Plan_Manage_Azure_AI_Solutions.md`](AI103_Module_01_Plan_Manage_Azure_AI_Solutions.md) | Foundry resource model, deployment types, quota math, identity, networking, cost, guardrails, evals, IaC, 3 labs, 10-question mock | ✅ |
| [`src/RigOpsAI.Foundation/`](src/RigOpsAI.Foundation/README.md) | .NET 10 minimal API: keyless Foundry call, `IChatClient` pipeline, OpenTelemetry, per-tenant budget | ✅ compiles |
| [`infra/main.bicep`](infra/main.bicep) | Foundry resource (keys disabled) + project + Global Standard deployment + managed identity + Foundry User role | ✅ `az bicep build` passes |
| Modules 2–5, capstone | — | planned |

## How each module is built

| Part | Purpose |
|---|---|
| 🎯 **EXAM** labels | Ties a section to an official skill bullet |
| 🧱 **DEPTH** | What happens inside: request lifecycle, tokens, identity, network |
| 🚀 **TREND** | What production teams do now, beyond the exam |
| ⚠️ **UNVERIFIED** | Anything not confirmed from a primary source is marked, never presented as fact |
| Architecture decisions | Competing options, what each one sacrifices, a recommendation for a lean team |
| Exercises A / B / C | Guided build · independent challenge (hints hidden) · production failure lab |
| Mock exam | 10 scenario questions, with the answer key at the end |

## The one idea that runs through everything

**Not every AI question is RAG.** In RigOpsAI:

| Question | Answered by |
|---|---|
| "Show me all overdue maintenance jobs" | SQL, through a typed, tenant-checked tool |
| "Compare costs across facilities" | A precomputed view, with the model writing the narrative |
| "What does the BOP procedure say about hold time?" | RAG over documents, with citations |
| "Create an action plan from recent failures" | An agent with tools, and **human approval before anything is written** |

The model chooses *which* tool to use. The tool computes the answer.

## Tech stack

**.NET 10 (LTS)**, plus:
- `Microsoft.Extensions.AI`
- the `OpenAI` SDK against Foundry's `/openai/v1/` endpoint
- `Azure.AI.Projects` 3.x
- Microsoft Agent Framework (from Module 2)
- Azure AI Search / Foundry IQ
- Bicep

The exam's audience profile names **Python**, so each module includes a short *"Read it in Python"* box.

## Security of this repo

- **No secrets, keys or real endpoints are committed.**
- `appsettings.json` contains placeholders only.
- Local values go in `dotnet user-secrets`, which live in your user profile, not in the repo.
- The Foundry resource is deployed with `disableLocalAuth: true`, so **no API key exists to leak**.
- `.gitignore` excludes local settings, `.env` files, certificates and deployment outputs.

## Cost warning for the labs

Labs use pay-per-token **Global Standard** deployments and cost cents if you follow them. Never create provisioned (PTU) deployments for practice, because they bill hourly even when idle. Every lab ends with cleanup commands. Run them.

## License

Not chosen yet. Add a `LICENSE` file before publishing. MIT is the usual choice for study code.
