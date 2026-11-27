# Week 1 · Day 1 — How a model call works, end to end

> **Level:** from scratch. You only need to know that apps talk to servers over HTTP.
> **Exam domain:** D1, Plan and manage (the resource model). This lesson is the foundation for every later one.
> **Matching Learn module:** [A1 — Plan and prepare to develop AI solutions on Azure](https://learn.microsoft.com/en-us/training/modules/prepare-azure-ai-development/)
> **Written:** 2026-11-27

---

## 1. The idea in one sentence

Your app sends an **HTTP request** to an **endpoint** that belongs to *your* Azure resource. Azure checks who you are and how much you're allowed to use, then routes the request to a **deployment** you created. A model running on Microsoft's GPUs produces the reply, and the tokens used are **metered** and billed to your subscription.

Every word in bold is a separate concept. The rest of this lesson unpacks them one at a time.

---

## 2. What actually travels over the wire

Calling an AI model is an ordinary web API call. It's the same kind of call your Angular app makes to a .NET backend. There's no special "AI protocol".

An HTTP request has four parts:

| Part | In a model call | Why it's there |
|---|---|---|
| **Method** | `POST` | You are sending data for the server to process |
| **URL** | `https://myres.openai.azure.com/openai/v1/responses` | The **hostname** (`myres…`) says *whose* resource. The **path** (`/responses`) says *which operation*. |
| **Headers** | `Authorization: Bearer eyJ…` and `Content-Type: application/json` | They prove who you are, and say that the body is JSON |
| **Body** | JSON (below) | What you want the model to do |

### The "AI JSON" is called an API format

The body follows a fixed schema called an **API**. Azure supports two, both originally designed by OpenAI and copied by most providers. That's why the same code shape works against OpenAI, Azure, Gemini's compatible endpoint, and others.

**Responses API** (newer; this is the one the AI-103 exam centres on):
```json
{
  "model": "my-chat",
  "input": "Summarise this drilling report: ...",
  "instructions": "You are a concise drilling engineer."
}
```

**Chat Completions API** (older, still everywhere):
```json
{
  "model": "my-chat",
  "messages": [
    { "role": "system", "content": "You are a concise drilling engineer." },
    { "role": "user",   "content": "Summarise this drilling report: ..." }
  ]
}
```

They do the same basic job. The differences:
- **Responses** is designed for tools, agents and multi-turn conversations stored on the server.
- **Chat Completions** makes *you* resend the whole conversation every time.

Day 3 goes deeper on this.

> **Note:** `"model"` does **not** contain the model's name. It contains the **deployment** name. See §6.

---

## 3. The Azure objects your request passes through

Azure organises things in a strict hierarchy. Each level exists because it owns a different responsibility.

```
Subscription                    ← who PAYS; where QUOTA lives
 └── Resource group             ← a folder for cleanup and permissions
      └── Foundry resource      ← the ENDPOINT, and who's ALLOWED IN
           ├── Project          ← workspace: agents, files, evaluations
           └── Deployment       ← the NAME your code calls, + its share of quota
                └── Model       ← the weights (gpt-4.1, etc.), run by Microsoft
```

### Subscription
This is your billing account with Microsoft. Every cost lands here. **Quota** is set at this level too. Quota is the maximum throughput Microsoft lets you have, counted as **tokens per minute (TPM)** for each **region × model × deployment type**.

*Why quota lives here:* Microsoft has a fixed number of GPUs per region and has to share them between all customers. Quota is your slice.

### Resource group
This is a folder. It has no effect when a request runs. It exists so you can manage things as a group: give a person access to everything in it, or **delete everything in it at once**. That second use is why every lab week gets its own resource group.

### Foundry resource
This is the thing your app actually talks to. Its technical type is `Microsoft.CognitiveServices/accounts`, of kind `AIServices`. It owns:
- **The endpoint hostname**, e.g. `myres.openai.azure.com`. The hostname is how Azure knows which customer's resource the request is for.
- **Security:** whether API keys are allowed, which identities have which roles, and which networks can reach it.
- **The region** it lives in, e.g. Sweden Central or East US 2.

*Why it's the security boundary:* everything below it inherits its door. If the door rejects you, nothing behind it is reachable.

### Project
This is a workspace inside the resource. It holds things that *build on* models: agents, uploaded files, evaluation runs and connections. A plain model call doesn't need a project, but agents do (week 3). One resource can hold many projects, e.g. one per team or app.

### Deployment
This is a **named slot you create** that binds together:
- a **model + version** (e.g. gpt-4.1, version 2025-04-14)
- a **deployment type** (e.g. Global Standard; day 2 covers these)
- **capacity**, a slice of your subscription's quota (e.g. 10K TPM)
- **guardrail** settings (content filtering)

You give it any name you like, and that name is what your code sends in `"model"`.

### Model
These are the actual trained weights. You don't manage servers or GPUs; Microsoft runs the model. You only choose it when creating a deployment.

---

## 4. The journey, step by step

Here is what happens to one request, roughly in this order. Each step exists for a reason, and each has its own error when it fails. Those errors are a big part of the exam.

```
 Your app
   │  HTTPS POST
   ▼
 ① DNS + hostname → finds YOUR Foundry resource
 ② Network check  → is your IP / virtual network allowed?          fail → 403
 ③ Auth check     → valid key or token? Does the identity
                     have a role that allows calling models?       fail → 401 / 403
 ④ Deployment     → look up the name in "model"                    fail → 404
 ⑤ Rate limit     → is this deployment under its TPM/RPM?          fail → 429
 ⑥ Input guardrail→ harmful content? prompt-injection attack?      fail → 400 (content_filter)
 ⑦ Model runs     → text → tokens → output tokens, one at a time
 ⑧ Output guardrail→ checks the generated text                     flagged → finish reason content_filter
 ⑨ Response       → JSON body + usage counts + rate-limit headers
 ⑩ Metering       → tokens × price → billed to the subscription
```

**① Find the resource.** The hostname in the URL resolves to Azure, and Azure maps it to your resource. That's why a resource needs a globally unique name: it *becomes* the hostname.

**② Network check.** A resource can accept traffic from anywhere (the default), from selected networks only, or only privately through your own virtual network. If your network isn't allowed, the request stops here. Week 2 covers this.

**③ Authentication and authorisation.** These are two different questions:
- *Authentication:* who are you? You prove it with either an **API key** (a shared secret string) or an **Entra ID token** (a short-lived signed pass issued to your identity). A bad or missing credential gives **401 Unauthorized**.
- *Authorisation:* are you allowed to do *this*? Your identity needs a **role** on the resource that permits calling models. Valid identity but no such role gives **403 Forbidden**.

Day 3 covers tokens and roles properly. For now: **401 = "I don't know who you are", 403 = "I know who you are, and you can't do this."**

**④ Find the deployment.** Azure reads `"model"` from the body and looks for a deployment with that name *in this resource*. If there isn't one, you get **404** (error code `DeploymentNotFound`).

**⑤ Rate limit.** The deployment has a capacity, e.g. 10K TPM. Azure estimates what this request will cost in tokens and checks it against what's left in the current window. If it's over, you get **429 Too Many Requests**, and **the model never runs**. Failed requests still count against your limit. Day 4 covers this.

**⑥ Input guardrail.** Before the model sees your text, classifiers check it for harmful content (hate, violence, sexual, self-harm) and for **prompt attacks** (attempts to override the model's instructions). If it's blocked, you get **400** with error code `content_filter`. Day 7 covers this.

**⑦ The model runs.** Your text is split into **tokens**, and the model reads them all. It then generates the answer **one token at a time**, each new token depending on all the tokens before it. That's why long answers take longer, and why responses can be **streamed** word by word.

**⑧ Output guardrail.** The generated text is checked too. If it's flagged, the output is cut off and the response says why (`finish_reason: "content_filter"` in Chat Completions).

**⑨ The response comes back.** The body contains the answer *and* a usage count:
```json
{
  "id": "resp_abc123",
  "output": [ { "type": "message",
                "content": [ { "type": "output_text", "text": "The well reached..." } ] } ],
  "usage": { "input_tokens": 812, "output_tokens": 164, "total_tokens": 976 }
}
```
The response **headers** report your rate-limit state, e.g. `x-ratelimit-remaining-tokens`. Day 4 uses these.

**⑩ Metering.** Azure records the tokens used. Cost is roughly:

```
cost = input_tokens × input_price + output_tokens × output_price
       (prices are quoted per 1 million tokens; output usually costs more)
```

The charge goes to the **subscription**. Azure isn't a prepaid wallet you top up like OpenAI's website. What happens when money runs out depends on the subscription type:
- **Pay-as-you-go:** nothing stops you. You get an invoice, so a big mistake becomes a big bill. A **budget** in Cost Management only *sends an alert*; it never blocks.
- **Free account / credit-based** (e.g. the $200 trial): there's a **spending limit**. When the credit runs out, your resources are disabled until you upgrade or the credit renews.

---

## 5. Tokens — the unit everything is measured in

A **token** is a chunk of text the model processes as one unit. In English it's roughly **4 characters, or ¾ of a word**:
- "drilling" might be 1–2 tokens
- a 1,000-word report is about 1,300 tokens
- other languages, code and numbers often use *more* tokens per word

Tokens are the unit for four separate things, which is why they come up in every topic:

| Measured in tokens | What it limits | Where you'll meet it |
|---|---|---|
| **Price** | Money: input and output priced separately, per million | Day 2, week 2 (cost) |
| **Rate limit** | Throughput: tokens per minute per deployment | Day 4 |
| **Context window** | The maximum tokens one request can hold (input + output) | Day 6 (RAG) |
| **Latency** | Time: output is generated one token at a time | Day 2 |

---

## 6. The most common confusion: deployment name ≠ model name

**Scenario:** a colleague deploys gpt-4.1 and names the deployment `chat`. Your code sends `"model": "gpt-4.1"`.

**Result:** the call fails at **step ④** with **404 DeploymentNotFound**. Azure looks for a deployment *called* `gpt-4.1` in that resource, finds none, and stops. The model is there, but your code has no way to reach it except through a deployment name. The fix is to send `"model": "chat"`.

**Why Azure is designed this way:** you can have **several deployments of the same model** with different settings. For example:

| Deployment name | Model | Type | Capacity | Used by |
|---|---|---|---|---|
| `chat-interactive` | gpt-4.1 | Global Standard | 50K TPM | the live chat screen |
| `chat-nightly` | gpt-4.1 | Global Batch | (batch quota) | overnight report summaries, about 50% cheaper |
| `chat-eu` | gpt-4.1 | Data Zone Standard (EU) | 20K TPM | a customer whose data must be processed in the EU |

If your code sent just "gpt-4.1", Azure couldn't know which of the three you meant. The deployment name picks the model **and** the price, speed, quota and data-location rules that come with it.

**Why people get confused:** the portal suggests the model's name as the default deployment name. Many deployments end up named `gpt-4.1`, and it *looks* like you're sending the model name. You aren't. It only works because someone accepted the default.

**Compared with OpenAI directly:** on api.openai.com there are no deployments, so `"model"` really is the model name. This is one of the few places where the Azure and OpenAI formats look identical but mean different things.

---

## 7. Where each object appears in the portal (A1 lab)

When you do the A1 lab, find each of these:

| Object | Where to look | What to notice |
|---|---|---|
| Subscription | Azure portal → Subscriptions | Its name and ID; the billing link |
| Resource group | Azure portal → Resource groups → `rg-ai103-w1` | The Foundry resource appears inside it |
| Foundry resource | The Foundry portal (ai.azure.com), or the resource in the Azure portal | **Endpoint** hostnames, **region**, **Keys and Endpoint** page |
| Project | Foundry portal → your project | Its own endpoint: `…services.ai.azure.com/api/projects/<name>` |
| Deployment | Foundry portal → Models / Deployments | Empty for now. You create the first one on day 2. |

There are **two portals**, which confuses everyone at first:
- **portal.azure.com** manages Azure *resources*: create and delete them, networking, roles, cost.
- **ai.azure.com** (the Foundry portal) is where you *work with* AI: deployments, playground, agents, evaluations.

Both look at the same underlying resource.

---

## 8. Key ideas to keep

1. A model call is a normal **HTTPS POST** with a JSON body in a standard **API format** (Responses or Chat Completions).
2. **Subscription** pays and holds quota. **Resource group** is a folder. **Foundry resource** is the endpoint and the security door. **Project** holds agents and evaluations. **Deployment** is the named slot your code calls. **Model** is the weights.
3. `"model"` in the request is the **deployment name**.
4. Each step has its own failure: **401** unknown identity · **403** no permission or wrong network · **404** no such deployment · **429** over the rate limit · **400 content_filter** blocked input.
5. **Tokens** measure price, throughput, context size and latency.
6. Azure **meters and bills afterwards**. Budgets alert; they don't block. Credit-based subscriptions have a spending limit that disables resources.

---

## Sources

- What is Microsoft Foundry: https://learn.microsoft.com/en-us/azure/foundry/what-is-foundry
- Foundry planning (resource model): https://learn.microsoft.com/en-us/azure/foundry/concepts/planning
- Deployment types: https://learn.microsoft.com/en-us/azure/foundry/foundry-models/concepts/deployment-types
- Quota and limits: https://learn.microsoft.com/en-us/azure/foundry/openai/quotas-limits
- Foundry RBAC: https://learn.microsoft.com/en-us/azure/foundry/concepts/rbac-foundry
- Learn module A1: https://learn.microsoft.com/en-us/training/modules/prepare-azure-ai-development/
