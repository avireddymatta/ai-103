# AI-103 Learning System — Index

> **Exam:** AI-103 *Developing AI Apps and Agents on Azure* →
> **Microsoft Certified: Azure AI Apps and Agents Developer Associate**
> **Syllabus verified:** 2026-11-27 against the live study guide ("Skills measured as of April 16, 2026", page updated 2026-11-05).
> **Case study throughout:** RigOpsAI — a multi-tenant SaaS for drilling operations, built in C# / .NET.

Each module has two layers, labelled on every heading where it matters:

| Label | Meaning |
|---|---|
| 🎯 **EXAM** | Maps to an official AI-103 skill bullet. Testable. |
| 🚀 **TREND** | What production teams do now (late 2026). Not testable, but it is what makes you employable. |
| 🧱 **ENRICHMENT** | Architecture depth beyond the bullet: why it works, what breaks at scale. |

---

## 1. Exam facts (verified 2026-11-27)

| Fact | Value | Source |
|---|---|---|
| Duration | 120 minutes | certification page |
| Passing score | 700 / 1000 | study guide |
| Status | No "beta" label on the cert page any more. Beta opened 2026-04-16, GA was expected June 2026. Exact GA date not published. | cert page, Tech Community post |
| Replaces | AI-102 (retired **2026-06-30**, 11:59 PM CST) | AI-102 study guide |
| Languages | English, Chinese (Simpl./Trad.), French, German, Japanese, Korean, Italian, Portuguese (BR), Spanish | cert page |
| Retake | 24 h after first attempt; later retakes vary | cert page |
| Renewal | Annual, free online assessment on Microsoft Learn | study guide |
| Price | By country — not shown on the page | cert page |
| Preview features | "Most questions cover features that are GA. The exam may contain questions on Preview features if those features are commonly used." | study guide |
| Audience | "experience developing apps by using **Python**" — C# is not named (AI-102 named both) | study guide |
| Beta discount | `AI103Claxton` — **expired** (2026-05-07) | Tech Community post |

**What the Python line means for you:** the exam can show code in Python. You will build in C#, but every module has a short *"Read it in Python"* box with the equivalent calls, so you can recognise the Python SDK on the exam.

### Official prep resources
- Study guide — https://learn.microsoft.com/en-us/credentials/certifications/resources/study-guides/AI-103
- Certification — https://learn.microsoft.com/en-us/credentials/certifications/azure-ai-apps-and-agents-developer-associate/
- Course AI-103T00-A (4 days) — https://learn.microsoft.com/en-us/training/courses/ai-103t00
- Free practice assessment — http://aka.ms/AI103-PA
- Exam sandbox (try the UI) — https://aka.ms/examdemo
- Exam prep video — https://aka.ms/AI103-ExamPrep

---

## 2. What changed from AI-102 (why AI-103 is the career exam)

| AI-102 (retired) | AI-103 | Meaning |
|---|---|---|
| Plan & manage 20–25% | **25–30%** | Operating AI (quota, cost, security, monitoring) now weighs the most per area |
| Generative 15–20% + Agentic 5–10% | **Generative + agentic 30–35%** | Agents are now the centre of the exam |
| NLP 15–20% | Text analysis 10–15% | Classic NLP shrank; LLM prompting replaces much of it |
| Knowledge mining 15–20% | Information extraction 10–15% | Content Understanding + agentic retrieval |
| Custom Vision, CLU, Question Answering | **Removed** | Trained classic models are gone |
| — | **New:** image/video generation, Content Understanding, agent governance, approval flows | |

---

## 3. The official syllabus (64 skill bullets, verbatim)

### Domain 1 — Plan and manage an Azure AI solution (25–30%) → Module 1

**Choose the appropriate Foundry services for generative AI and agents**
- Choose an appropriate model for each task, including large language models (LLMs), small language models, multimodal models, and Foundry Tools
- Choose the appropriate Foundry services for generative tasks, grounding, vector search, agent workflows, or multimodal processing
- Choose an appropriate method for retrieval and indexing
- Choose appropriate memory, tool, and knowledge integration services for agent solutions

**Set up AI solutions in Foundry**
- Design Azure infrastructure for AI apps and agent-based solutions
- Choose appropriate deployment options
- Configure model and agent deployments
- Integrate Foundry projects with continuous integration and continuous deployment (CI/CD) pipelines

**Manage, monitor, and secure AI systems**
- Manage quotas, scaling, rate limits, and cost footprints for model and agent workloads
- Monitor model performance, drift, safety events, and grounding quality
- Monitor data ingestion quality, search index health, and relevance performance
- Configure security, including managed identity, private networking, keyless credentials, and role policies

**Implement responsible AI across generative AI and agentic systems**
- Configure safety filters, guardrails, risk detection, and content moderation
- Apply responsible AI instrumentation, including evaluators, safety evaluations, and explanation tooling
- Implement auditing through trace logging, provenance metadata, and approval workflows
- Govern agent behavior with oversight modes, constraints, and tool-access controls

### Domain 2 — Implement generative AI and agentic solutions (30–35%) → Module 2

**Build generative applications by using Foundry**
- Deploy and consume LLMs, small models, code models, and multimodal models
- Implement retrieval-augmented generation (RAG) in an application
- Design workflows, tool-augmented flows, and multistep reasoning pipelines
- Evaluate models and apps, including detecting fabrications, relevance, quality, and safety
- Integrate generative workflows into applications by using Foundry SDKs and connectors
- Configure an application to connect to a Foundry project

**Build agents by using Foundry**
- Define agent roles, goals, conversation-tracking approach, and tool schemas
- Build agents that integrate retrieval, function-calling, and conversation memory
- Integrate agent tools, including APIs, knowledge stores, search, content understanding, and custom functions
- Implement orchestrated multi-agent solutions
- Build autonomous or semiautonomous workflows with safeguards and approval flow controls
- Integrate monitoring into deployed agents, evaluate agent behavior, and perform error analysis

**Optimize and operationalize generative AI systems**
- Tune generation behavior, such as prompt engineering and adjusting model parameters
- Implement model reflection, chain-of-thought evaluations, and self-critique loops
- Set up observability by implementing tracing, token analytics, safety signals, and latency breakdowns
- Orchestrate multiple models, flows, or hybrid LLM and rules engines

### Domain 3 — Implement computer vision solutions (10–15%) → Module 3

**Design and implement image- and video-generation solutions**
- Implement a solution that generates images from text prompts and reference media
- Implement a solution that generates videos from text prompts and reference media
- Configure image-editing workflows, including inpainting, mask‑based edits, and prompt‑driven modifications
- Implement workflows to edit generated videos
- Select and apply appropriate generation and editing controls provided by the platform

**Design and implement multimodal understanding workflows**
- Build a solution that analyzes visual context by using multimodal models
- Configure apps to produce concise or detailed captions for single or multiple images
- Implement a solution that enables question‑answering grounded in visual evidence
- Configure generation of alt‑text and extended image descriptions aligned to accessibility guidelines
- Implement visual understanding by configuring Azure Content Understanding in Foundry Tools to extract visual characteristics
- Implement video analysis workflows to process and interpret video segments
- Configure single‑task and pro‑mode Content Understanding pipelines
- Implement solutions that identify objects, components, or regions within images or video

**Implement responsible AI for multimodal content**
- Implement filters to classify unsafe or disallowed visual content
- Detect and mitigate indirect prompt injection by using embedded text in images
- Enforce visual policy rules, such as applying watermarks, flagging prohibited symbols, upholding brand usage requirements, and detecting potentially inappropriate content

### Domain 4 — Implement text analysis solutions (10–15%) → Module 4

**Apply language model text analysis**
- Implement solutions to extract entities, topics, summaries, and structured JSON outputs by using generative prompting and Foundry Tools
- Configure detection of sentiment, tone, safety issues, and sensitive content
- Build solutions that translate text by using Azure Translator in Foundry Tools or LLM‑powered translation flows
- Customize language model outputs for domain tasks, such as compliance summarization and domain extraction

**Implement speech solutions**
- Implement workflows to convert speech to text and text to speech for agentic interactions
- Integrate speech as an agent modality, including custom speech models
- Enable multimodal reasoning from audio inputs
- Translate speech into other languages by using language models and Foundry Tools

### Domain 5 — Implement information extraction solutions (10–15%) → Module 5

**Build retrieval and grounding pipelines**
- Ingest and index content, such as documents, images, audio, and video
- Configure semantic search, hybrid search, and vector search for grounding
- Implement enrichment by using custom or built-in skills for text, images, and layout
- Configure RAG ingestion flow, including documents and using optical character recognition (OCR)
- Connect retrieval pipelines directly to workflows and agent tools

**Extract content from documents**
- Extract information by using multimodal pipelines that combine OCR, layout analysis, and field extraction
- Produce clean, grounded representations to use with agents and RAG by using Content Understanding
- Implement analyzers for generating structured or markdown outputs for downstream reasoning by using Content Understanding

---

## 4. Module plan and status

| # | File | Domain | Builds (cumulative RigOpsAI reference) | Status |
|---|---|---|---|---|
| 1 | `AI103_Module_01_Plan_Manage_Azure_AI_Solutions.md` | D1 · 25–30% | Foundry resource + project, model deployment, managed identity, keyless .NET client, cost guardrails | ✅ written 2026-11-27 · code in `src/RigOpsAI.Foundation`, IaC in `infra/main.bicep` |
| 2 | `AI103_Module_02_Generative_AI_and_Agents.md` | D2 · 30–35% | Chat, tool calling, agents, MCP, multi-agent, human approval | not started |
| 3 | `AI103_Module_03_Computer_Vision.md` | D3 · 10–15% | Equipment-photo inspection assistant | not started |
| 4 | `AI103_Module_04_Text_Analysis_and_Speech.md` | D4 · 10–15% | Maintenance-report processing + voice | not started |
| 5 | `AI103_Module_05_Information_Extraction_and_Grounding.md` | D5 · 10–15% | Document-grounded knowledge assistant | not started |
| 6 | `AI103_Module_06_Capstone_Architecture_Review.md` | all | The integrated RigOpsAI reference + architecture review | not started |

**Suggested study weight:** spend about 60% of your time on Modules 1–2. Together they are 55–65% of the exam, and they are also the core of RigOpsAI.

## 5. How to work through a module

1. Read sections 1–4: the mechanism and the decisions.
2. Run Exercise A: guided, with the full solution.
3. Attempt Exercise B **before** opening its hints, then paste your code into chat for a principal-engineer review.
4. Run Exercise C: the failure lab.
5. Take the 10-question mock **without** looking at the answer key, then check it.
6. Tick off the completion checklist, and say "continue AI-103" to start the next module.
