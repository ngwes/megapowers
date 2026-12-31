# megapowers

A development process for teams that work with coding agents, packaged as a plugin for **Claude Code** and **GitHub Copilot CLI**. It also works with [other agents](#other-agents) that can read skills.

The idea fits in five lines:

- **Design first.** The technical choices are discussed and approved before the code exists.
- **Small stacked PRs.** The reviewer reads small PRs and already knows the design behind them.
- **The developer decides.** The agent asks before it chooses anything that matters, then works alone until the end.
- **It is a choice.** Each developer decides whether to use it. Whoever works in [another way](#working-another-way) follows one rule only: a PR with the design first, then the code in stacked PRs.
- **One command, then plain words.** You start it with `/megapowers`. After that you just [say what you want](#one-command-then-plain-words).

**Contents:** [The name](#the-name) · [Why a fork](#why-a-fork) · [How it works](#how-it-works) · [What it is made of](#what-it-is-made-of) · [Install](#install) · [Other agents](#other-agents) · [Together with superpowers](#using-it-together-with-superpowers) · [Quick start](#quick-start) · [End-to-end example](#end-to-end-example) · [Other use cases](#other-use-cases) · [Choices you will be asked to make](#choices-you-will-be-asked-to-make) · [The rules in detail](#the-rules-in-detail) · [Troubleshooting](#troubleshooting) · [What is tested](#what-is-tested) · [Contributing](#contributing) · [Maintaining your own fork](#maintaining-your-own-fork) · [Credits and license](#credits-and-license)

## The name

It is a nod to [superpowers](https://github.com/obra/superpowers) by Jesse Vincent, the plugin megapowers is a fork of. Superpowers gives an agent the habits of a good engineer: think before building, write the test first, look for the root cause, have the work reviewed. Megapowers keeps those habits and builds a **team** process on top of them, with approved designs, stacked PRs and decisions that stay with the developer.

## Why a fork

Superpowers works well for one developer who hands a job to an agent and looks at the result. A team has another need: the choices must be seen, and approved, by people who weren't in that conversation. On that point the two processes pull in opposite directions.

| | superpowers 7.1.0 | megapowers |
|---|---|---|
| **Who starts it** | The agent, on its own, whenever a skill might apply | The developer, with a command. Then the developer starts each phase |
| **After the design** | You approve it in the chat and the agent goes on to the plan | It becomes a PR of its own. No code until the approver of the repo has agreed |
| **A doubt during the work** | The agent decides, writes down its choice and goes on: "Rulings, not stalls" | The agent asks the developer. To avoid interruptions, the questions are collected before it starts |
| **Reviews by the agent** | Part of the process | Optional: the developer chooses none, light or full, and what to fix |
| **The result** | A local merge or one PR | A stack of small PRs, merged together |
| **Decisions made during the work** | Listed in the final message of the session | In the PR description, and in an ADR when they are architectural |

Neither is wrong. Letting the agent decide is faster when one person answers for everything. When others have to review the work, it means that they discover the technical choices while reading the code, when changing them is expensive.

**Why not just add these rules on top of superpowers?** With the rules in `AGENTS.md` and the original skills installed, the agent receives two sets of instructions that contradict each other: "stop and wait for the approval" and "go on to the plan". Which one it follows can change from one session to the next. The rules have to be inside the skills, at the point where the agent needs them.

**Why not depend on it?** An update of superpowers could change the process without warning. With a fork, what to take and when is a choice.

**What it costs.** Improvements to superpowers don't arrive on their own, and somebody has to maintain the fork: see [Maintaining your own fork](#maintaining-your-own-fork).

The two can stay installed on the same machine: see [Using it together with superpowers](#using-it-together-with-superpowers).

## How it works

```mermaid
flowchart LR
  G["/megapowers"] --> R[Card or spoken request]
  R --> D["/brainstorming<br/>design document"]
  D --> P1["PR 1: design only"]
  P1 --> A{Approved?}
  A -- no --> D
  A -- yes --> W["/writing-plans<br/>plan of one PR"]
  W --> S["/start-plan<br/>questions, code, tests, review"]
  S --> PN[Code PR]
  PN -- next PR of the stack --> W
  PN -- all approved --> M[Merge the whole stack]
```

| Phase | You say | How it ends |
|---|---|---|
| Start | `/megapowers`, or "use megapowers" | The process is active in this session. The agent tells you where the work is and what you can do next |
| Design | "Let's design this" or `/brainstorming`, with a card or a description | A document in `docs/design`, published as PR 1. Then the agent **stops** until the design is approved |
| Plan | "The design is approved, let's go on" or `/writing-plans` | The plan of **one** PR, in `.megapowers/plans`, not versioned. Then the agent stops |
| Execution | "Run the plan" or `/start-plan` | One round of questions, then code and tests to the end, an optional review, an ADR if needed, and the PR |

Plan and execution repeat for each PR of the stack. When every PR is approved, the whole stack is merged in one operation.

A trivial change doesn't need any of this: see [A trivial change](#a-trivial-change).

### One command, then plain words

The agent never starts megapowers on its own. Until you do, it works as if the plugin weren't there. There are three ways to start it:

- type `/megapowers`, alone or followed by what you want: `/megapowers do docs/card/ORD-1.md`;
- say it in words: "use megapowers for this card";
- type the command of a phase, such as `/brainstorming` or `/start-plan`.

From then on, and until the session ends, you can ask in your own words and in your own language. The agent loads the right skill:

| Phase | For example |
|---|---|
| Design | "Let's design this card: docs/card/ORD-1.md" |
| Plan | "The design is approved, let's go on" |
| Execution | "Run the plan" |

When a phase is finished you can also just say "let's go on": the agent should understand from the conversation which phase comes next. If it doesn't, name the phase.

To stop, say so: "go on without megapowers". **A new session starts without it**, so start it again when you come back to the work. If the branch has a megapowers plan, and the repo has the [working rules](#prepare-each-repo) in its `AGENTS.md`, the agent asks you whether to resume it.

**Be explicit about the design.** Even when megapowers is active, the agent never starts one on its own. If you only describe a feature ("we need to let customers cancel an order") or say "do this card", it checks whether the change is [trivial](#when-a-design-is-needed): if it isn't, it asks you whether to start the design. To skip that question, say that you want a design or type `/brainstorming`.

### Working another way

Megapowers isn't mandatory. A developer can use another tool, prompt the agent in their own way or write the code by hand. What must not change is **what the reviewers receive**:

1. a first PR with only the design, unless the change is [trivial](#when-a-design-is-needed);
2. the code in the next PRs, stacked on it.

The rule is in the text you add to the `AGENTS.md` of [each repo](#prepare-each-repo), so every agent follows it, with or without megapowers. The design can be short, but it says at least what is asked, the approach chosen and why, the contracts that change and the PRs that will follow.

For example, without starting megapowers:

> **You:** Do docs/card/ORD-4.md.
>
> **Agent:** This changes an event read by other services, so the first PR must contain only the design. Shall I write it now, or do you prepare it?
>
> **You:** Write it, half a page.

Then the code goes in the next PR. There is no plan to approve, no mode to choose and no review to accept or refuse: you lead the work as you like.

An agent reads `AGENTS.md`, a person can forget it. The last check is the reviewer's: no code without its design below.

## What it is made of

Thirteen skills. A skill is a text file with instructions that the agent loads when it needs them.

**This one starts the process:**

| Skill | What it does |
|---|---|
| `megapowers` | Makes the process active in the session. The other skills stay still until then |

**Then you start these three**, in your own words or with the command of the same name, such as `/brainstorming`:

| Skill | What it does |
|---|---|
| `brainstorming` | Reads the code, asks what is missing, proposes two or three approaches, writes the design document with today/after diagrams |
| `writing-plans` | Turns one PR of the approved design into a plan: tasks, files, names, exact tests |
| `start-plan` | Collects every decision in one round of questions, then starts the execution |

**The process calls these when it needs them:**

| Skill | What it does |
|---|---|
| `executing-plans` | Runs the plan with a single agent |
| `subagent-driven-development` | Runs the plan with one subagent per task and a review after each |
| `requesting-code-review` | Offers a [review](#which-review-none-light-or-full) of the design or of the code: none, light or full |
| `finishing-a-development-branch` | Checks the tests, writes the [ADR](#adrs) if there is something to record, asks how to publish |
| `test-driven-development` | For a change you ask for directly: checks whether it needs a design and on which branch it goes. Then the test first, and the code after |
| `systematic-debugging` | The root cause first, then the fix |
| `receiving-code-review` | Checks the reviewers' comments before applying them |
| `verification-before-completion` | No "it works" without having run the check |
| `using-git-worktrees` | A separate working folder, only when you ask for it. It isn't part of the process [yet](https://github.com/ngwes/megapowers/issues/2) |

They can also be used on their own: see [Other use cases](#other-use-cases).

**In this repo:**

| Folder | Contents |
|---|---|
| [`plugin/`](plugin) | The plugin: this is what gets installed |
| [`docs/agent-instructions.md`](docs/agent-instructions.md) | The text to add to the `AGENTS.md` of your repos |
| [`CHANGELOG.md`](CHANGELOG.md) | What changed in each version |
| [`test-env/`](test-env) | A container with Claude Code, Copilot CLI and a sample repo, and the [guide to test the process](test-env/README.md) |

## Install

You need:

- Claude Code or GitHub Copilot CLI (for the others, see [Other agents](#other-agents));
- [GitHub CLI](https://cli.github.com) 2.90 or later, logged in with `gh auth login`, and Git 2.36 or later;
- the extension for stacked PRs: `gh extension install github/gh-stack`;
- to publish the PRs, a repo on GitHub.

**Claude Code**

```bash
claude plugin marketplace add ngwes/megapowers
claude plugin install megapowers@megapowers
```

To update:

```bash
claude plugin marketplace update megapowers
claude plugin update megapowers@megapowers
```

**GitHub Copilot CLI**

```bash
copilot plugin marketplace add ngwes/megapowers
copilot plugin install megapowers@megapowers
```

To update:

```bash
copilot plugin marketplace update megapowers
copilot plugin update megapowers@megapowers
```

### Prepare each repo

1. Add `.megapowers/` to its `.gitignore`. The agent keeps its plans and working notes in that folder: they are useful only while you work, and in a PR they would be extra files for the reviewer to read. The decisions worth keeping are already in the design document, in the ADRs and in the PR description. The agent also hides the folder from git by itself when it writes the first plan, so this line is a safety net in case it forgets.
2. Add the text in [`docs/agent-instructions.md`](docs/agent-instructions.md) to its `AGENTS.md`. It holds the rule for everybody: the design first, then the code in stacked PRs. Without it, only those who start megapowers follow it.
3. If your branches use types other than `feature`, `bugfix` and `hotfix`, list them in `AGENTS.md` or `CLAUDE.md`. The agent then offers yours instead of the standard ones:

   ```markdown
   Branch types in this repo: `story`, `fix`, `chore`.
   ```

   If you copied the text of step 2, change the types in its line about branches too.
4. If you also use superpowers, see [how to keep both](#using-it-together-with-superpowers).

## Other agents

**The whole process is tested on Claude Code.** The other agents support megapowers in the same way: the skills are plain text files in the open [Agent Skills](https://agentskills.io) format, each agent loads the same ones, and none of them needs a feature that only Claude Code has. The table says what has been checked on each one.

| Agent | How to install it | Checked |
|---|---|---|
| **Claude Code** | See [Install](#install) | The full process, from design to merge |
| **GitHub Copilot CLI** | See [Install](#install) | It installs and finds the skills |
| **Codex CLI** | `codex plugin marketplace add ngwes/megapowers`<br/>`codex plugin add megapowers@megapowers` | It installs and finds the skills |
| **Gemini CLI** | Clone this repo, then `gemini skills install <clone>/plugin/skills` | It installs and finds the skills |
| **OpenCode** | Copy the folders in `plugin/skills` to `~/.agents/skills`, or to `.agents/skills` in your repo | It finds the skills |
| **Copilot in VS Code** | Install it with Copilot CLI: according to the [VS Code documentation](https://code.visualstudio.com/docs/agent-customization/agent-plugins), it finds those plugins by itself | Not checked |

Any other agent that reads `SKILL.md` files should work too: copy the folders in `plugin/skills` to the place where it looks for skills.

### What might not work

| What | What happens | What to do |
|---|---|---|
| **Starting it** | Not every agent turns skills into `/` commands | Ask in words: "use megapowers", then say what you want |
| **The question window** | Some agents don't have one | Nothing: the skills tell the agent to ask in the chat and wait |
| **Questions skipped** | Some autonomous modes tell the model to decide without asking. The skills say that these questions must be asked anyway, but the model may not listen | Turn that mode off until the questions have been answered |
| **Subagents** | Without them there is no review after each task, and the final review is done by the same agent that wrote the code, so it is weaker | Choose the single agent mode, and ask for the final review in a new session |
| **A different model for each role** | Some agents use the same model for everything | Choose the model of the session with the hardest part in mind |
| **Publishing the PRs** | Some agents run commands without network access, so `gh` fails | Allow the command when asked, or publish yourself with `gh stack submit` |
| **Scripts** | The execution of a plan uses a few Bash scripts, with a single agent too | On Windows you need Git Bash |
| **The repo's instructions** | Some agents don't read `AGENTS.md`: Gemini CLI, for example, looks for `GEMINI.md` | Put the same text in the file your agent reads |
| **Superpowers on the same machine** | Only Claude Code and Copilot CLI read the file described [below](#using-it-together-with-superpowers). If you copied the skills by hand, two skills can also end up with the same name | Turn superpowers off with the command of your agent |

The **model** matters more than the agent: small, fast models follow the rules less, whichever tool they run in.

If you use one of these agents, run [test 1](test-env/README.md#test-1-decisions-and-changes-nobody-asked-for) first and write down what goes wrong. It takes a few minutes and shows most of the problems above.

## Using it together with superpowers

You can keep both installed, and superpowers can be somebody's [other way of working](#working-another-way) in the same repo. But whoever uses megapowers in a repo should turn superpowers off there **for themselves**: everywhere else it keeps working as before.

**Why it is needed.** Skills with the same name are not the problem: both tools tell them apart by the name of the plugin, as in `megapowers:brainstorming` and `superpowers:brainstorming`. The problem is that superpowers tells the agent to start its skills on its own, before any answer. With both turned on, the agent can follow superpowers also after you have started megapowers.

**1. Find the id of your superpowers.** It ends with the marketplace it was installed from:

```bash
claude plugin list     # or: copilot plugin list
```

**2. Turn it off in the repo.** Create `.claude/settings.local.json` in the root of the repo, or add these lines to it if it exists:

```json
{
  "enabledPlugins": {
    "superpowers@claude-plugins-official": false,
    "superpowers@superpowers-marketplace": false
  }
}
```

These are the two most common ids. If yours is different, add it. An id that isn't installed does no harm.

With Claude Code you can also let a command write the file. Run it from the root of the repo:

```bash
claude plugin disable superpowers@claude-plugins-official --scope local
```

**3. Choose who it applies to.**

| You want it for | File | Commit it? |
|---|---|---|
| Only yourself | `.claude/settings.local.json` | No |
| The whole team, if nobody uses superpowers in this repo | `.claude/settings.json` | Yes |

**4. Check.** Open a new session, or run the command of step 1 again inside the repo: superpowers must be shown as `disabled`. Copilot CLI reads the file only after you have trusted the folder, which it asks the first time you open it.

To turn superpowers on again in that repo, remove the lines.

Don't use `copilot plugin disable` for this: it turns the plugin off in every repo.

## Quick start

1. Open the agent in your repo, on an up-to-date `main`.
2. Type `/megapowers`: the process is active until you close the session.
3. Say that you want to design something, and give the path of a card or describe what you need, in your own language: "let's design docs/card/ORD-1.md". The command is `/brainstorming`.
4. Answer the questions. When the document is ready, let the agent publish PR 1 and have it approved.
5. Say "the design is approved, let's go on". The agent writes the plan of the next PR.
6. Say "run the plan", answer the questions, and let it work until it calls you. The command is `/start-plan`.
7. Repeat 5 and 6 for each PR, then merge the stack.

## End-to-end example

This is the condensed version of a full test run on the [sample repo](test-env/sample-repo/main): a small order service that publishes an `OrderCreated` event read by billing and warehouse. The agent's messages are shortened. It starts with `/brainstorming`, which also makes megapowers active.

Here **PR 1, PR 2 and PR 3** are the positions in the stack. On GitHub each PR has its own number, which will be different for you: `gh stack view` shows them.

### 1. Design

> **You:** /brainstorming we need to let customers cancel an order and tell the other services about it

The agent reads the code before it answers. Then it asks for what it can't know:

> **Agent:** Today `OrderService` creates an order and publishes `OrderCreated`, but it doesn't keep the order anywhere. To cancel one it first has to remember it.
>
> - Which type of branch is this: `feature`, `bugfix` or `hotfix`?
> - Is there a card? Without a code, the names simply leave it out.
> - There are no acceptance criteria. This is my draft, correct it: *an order can be cancelled until it is shipped; a shipped order can't be cancelled, and the request is rejected with a clear message; …*
> - How does this service learn that an order has been shipped?
>
> **You:** feature, ORD-4. The criteria are fine, add that an order already cancelled can't be cancelled again. The warehouse tells us when it ships.

The questions go on, one at a time, only on points that change what gets built. For example:

> **Agent:** The warehouse marks an order as shipped at the same moment the customer cancels it. Without protection, a parcel could leave for a cancelled order. I recommend handling the two requests one after the other: the second gets an error. We can also ignore the problem, and I'll write it in the document.
>
> **You:** Handle it.

Then it proposes two or three ways to build it, with their trade-offs, and you pick one. Only now does it write the document, in English: `docs/design/2026-12-23-ord-4-cancel-order-design.md`. It contains the criteria, the approaches, the diagrams and the planned PRs:

```mermaid
flowchart LR
  W[warehouse<br/>CHANGED, outside this stack] -- "NEW, PR 2: MarkShipped" --> S["CHANGED, PR 2 and 3: OrderService"]
  C[caller] -- "NEW, PR 3: Cancel" --> S
  S -- OrderCreated --> B[billing, warehouse]
  S -- "NEW, PR 3: OrderCancelled" --> B
```

> 1. This document.
> 2. Order state and `MarkShipped`.
> 3. `Cancel` and the `OrderCancelled` event.

Before publishing, the agent:

- offers a **review of the document** (none, light or full) and lets you choose what to fix;
- lists **the choices it made on its own** that change behavior, for example: "if publishing the event fails, the order stays as it was and the customer can try again". You confirm or correct them.

> **Agent:** How do we publish? *I publish it now / You publish it / Keep it local*
>
> **You:** Publish it.
>
> **Agent:** PR 1 is open as a draft: `feature/ORD-4-cancel-order-design`. I stop here. The plan starts when the design is approved.

### 2. Approval

Mark the PR as ready (`gh pr ready <number>`, or the button on GitHub) and ask the approver to read it. They read one page with two diagrams, not the code. If they want a different approach, it costs a conversation, not a rewrite.

From here on, PR 1 isn't touched any more.

### 3. Plan of PR 2

> **You:** The design is approved, let's go on.
>
> **Agent:** I take the approval from your word. The plan of PR 2 is ready in `.megapowers/plans/feature-ORD-4-mark-order-shipped.md`: 3 tasks.

### 4. Execution of PR 2

> **You:** /start-plan

One round of questions, with the recommended answer first ([what they mean](#choices-you-will-be-asked-to-make)):

> **Agent:** This is how I read the rules: `MarkShipped("O1")` on a new order makes it shipped; called twice, the second call does nothing; on an unknown id it gives an error. I will change `Order.cs`, `OrderService.cs` and its tests, nothing else.
>
> - **Mode:** subagents (recommended) or single agent?
> - **Model that implements?** I recommend a mid-tier one.
> - **Model that reviews each task?** I recommend a mid-tier one.
> - **Two orders with the same id:** the design doesn't say. Reject the second (recommended) or replace the first?

You answer, and then you can do something else:

> **Agent:** Implementation started: 3 tasks, with subagents. I will call you if a review finds something to decide, and for the final review.

For each task a subagent writes the failing test, then the code, and another one reviews the result. At the end:

> **Agent:** Three tasks done, 13 tests pass. Do you want a review of the whole PR? *Light (recommended) / Full / None*
>
> **You:** Light.
>
> **Agent:** Two findings. Which ones do I fix?
> 1. The test for simultaneous requests passes even without the protection.
> 2. The test for an unknown id doesn't check the message.
>
> **You:** Only the first.

Then it writes an ADR, because "orders are kept in memory" is a choice that someone will ask about in a year. It asks whether the finding you left out should be mentioned in the description, and publishes PR 2 on top of PR 1.

### 5. PR 3

You don't have to wait for the review of PR 2:

> **You:** Let's go on.

Same steps: plan, `/start-plan`, questions, work, review. The new event is a contract read by other services, so it gets an ADR. The result is PR 3, `feature/ORD-4-cancel-order`.

### 6. Review and merge

The reviewers read two small PRs and compare them with a design they know. When all three are approved, **you** merge them, from the topmost branch:

```bash
gh stack view          # shows the PRs of the stack, with their numbers
gh pr ready <number>   # once for each PR
gh stack merge
```

Choose the whole stack and **squash**: `main` receives one commit per PR. If one PR can't be merged, none is.

What remains in the repo: the code, its tests, one design document and two ADRs.

## Other use cases

In all these examples megapowers is already active in the session: you started it with `/megapowers`, or with the command you see. If it isn't, the agent works [without it](#working-another-way).

### From a written card

> **You:** /brainstorming docs/card/ORD-1.md

Paste the text of the card if it isn't in the repo. The agent takes the code and the acceptance criteria from it, and asks only about what the card doesn't say. Everything else is like the example above.

### A trivial change

Every change has a design document, unless it is [trivial](#when-a-design-is-needed). If it is, ask for it directly:

> **You:** Branch `feature/ORD-7-order-line-notes`. Add an optional `Notes` text to `OrderLine`, with a test.

The agent writes the test and the code, offers a review, then asks how to publish. If you don't name the branch, it asks for the type before it touches anything. If the change doesn't look trivial to it, it says why and asks whether to start a design. A stack can contain a single PR.

### A small change that touches a contract

> **You:** Do docs/card/ORD-3.md, it's a trivial change.
>
> **Agent:** ORD-3 renames a field of `OrderCreated`, which billing and warehouse read: when we publish the new name, their code stops finding the old one. I recommend a short design first. Shall I write it, or do you want to go on without it?

One line of code can still break other services. The same goes for database schema and data, permissions and sensitive data, new dependencies and new infrastructure. The design can be a few lines long. If you insist, the agent says what is being skipped and does it.

### A bug

> **You:** An order with a discount higher than its total still costs €6.90. Find out why.

`systematic-debugging` starts on its own: it reproduces the problem, looks for the root cause and tells you before it touches the code. The fix comes with a test that fails without it. If the bug is in a PR of the stack you are working on, the fix goes in that PR. Otherwise it gets a branch of type `bugfix`:

> **You:** Right, fix it. Branch `bugfix/ORD-8-discount-over-total`.

If the root cause calls for a change of design, start `/brainstorming` from what you found.

### An urgent fix

Urgency doesn't change the process: what counts is how complex the change is.

| Urgent change | What to do |
|---|---|
| Trivial | Straight to the code |
| Small, but it touches a contract, data, permissions or infrastructure | A design of a few lines and a quick approval |
| Everything else | The full flow, with more people on it |

### A plan without a design

For work with nothing to decide but several steps, such as a large mechanical change:

> **You:** Make a plan to rename `OrderLine` to `OrderItem` everywhere.

You don't have to say that there is no design: the agent looks for one and tells you what it found.

| What it finds | What it does |
|---|---|
| No design, and the work is [trivial](#when-a-design-is-needed), however long | Asks for the type of branch and writes the plan, with your request in place of the design |
| No design, and the work isn't trivial | Says why, recommends a design and waits for you |
| A design you haven't declared approved | Asks whether it is approved |

If you add "no design needed", it names the risk in one line, if there is one, and goes on. Then `/start-plan` runs the plan.

### A feature that spans several repos

Start a design in each repo, from the point of view of that service:

> **You:** /brainstorming docs/card/ORD-9.md. This also changes the billing service: its design is at https://github.com/acme/billing/pull/42

- The documents link each other, and both show the diagram of the whole application.
- Each contract is defined only in the document of the service that exposes it.
- The code starts when the designs of **all** the repos are approved.

### The design changes half-way

> **You:** We found out that billing also needs the reason of the cancellation. Add it.

The agent stays on the branch you are on, tells you what changes in the design and, after your yes, updates the document **in the PR it is working on**, never in PR 1, so the new choice is approved together with the code that needs it. If the approved approach doesn't hold up at all, the work stops until there is a new one.

The same goes for anything you add to the PR you are on. If that PR is already published, the agent also adds the new decision to its description, and asks before it realigns the PRs above. If what you ask changes the work of **another** PR of the stack, it tells you which one and asks you to switch to it.

### Comments from a reviewer

Switch to the branch of that PR with `gh stack checkout feature/ORD-4-mark-order-shipped`, then:

> **You:** This PR has comments. Look at them.

The agent checks each comment against the code before it applies it, and tells you if one is wrong. You decide what to change. If the PR has others on top, they have to be realigned with `gh stack rebase --no-trunk` and `gh stack push`: it asks first, because this rewrites the branches. PR 1 stays as it was approved.

### Work that was interrupted

You closed the terminal, or the PC restarted. Reopen the session with `claude --continue`, or open a new one on the branch of the plan and type:

> **You:** /start-plan resume the plan of feature/ORD-4-cancel-order

The agent keeps a log of tasks and decisions in `.megapowers/sdd`. It starts again from the first unfinished task and doesn't repeat questions you already answered.

### Only a review

> **You:** Review this branch against `main`, full.

It works on any branch, even one written by hand. If there is no design, the agent asks for the acceptance criteria; without any, it skips that check and says so. The reviewers only report: you choose what to fix.

### Skipping a step

> **You:** Skip the plan, write the code directly.
>
> **Agent:** We are skipping the plan, so there is no list of tasks to resume from if we get interrupted. I start.

Your word overrides the process. The agent says in one line what is being skipped, then does it. The code still goes in the next PR of the stack, on top of the design.

## Choices you will be asked to make

The agent asks these questions during the work, always with a recommended answer. If you don't know what to choose, take that one.

### Which review: none, light or full?

The agent offers a review twice, both times before other people look at the work: on the **design document**, so that the approver receives a text without gaps and contradictions, and on the **finished code**, before each PR is published. You can always say no.

| Level | How it works | Choose it for |
|---|---|---|
| None | No review by the agent | Small changes you have checked yourself |
| Light | One reviewer, who hasn't seen the conversation | A contained change inside one service |
| Full | Several reviewers, each on one aspect only. The results are merged at the end | Contracts, data, permissions, several services, architectural choices |

In a full review the aspects are these, and you can change them:

- **for the design:** is anything in the card missing, does the approach hold up, what happens to the other services;
- **for the code:** does it follow the design and the plan, edge cases, security, simplicity and the conventions of the repo.

The review of the code, light or full, always goes through the acceptance criteria one by one, and says which code and which test cover each.

Reviewers only report: you choose what to fix. The question also includes the minor problems found while the single tasks were being reviewed.

### A single agent or subagents?

| Mode | Choose it when | What you get |
|---|---|---|
| Single agent | There are few tasks, or they are tightly linked, or you want to follow the code closely | One conversation, lower cost |
| Subagents | There are many independent tasks | Each task has its own agent and its own review |

### Which model?

In general a powerful model leads and cheaper ones write the code.

| Role | Recommended model |
|---|---|
| Design, plan, leading the work | Powerful |
| Writing the code of the tasks | Cheap or mid-tier |
| Review after each task | Mid-tier |
| Light review | Mid-tier or powerful, depending on the risk |
| Full review | Powerful |

The model of the design and of the plan is the one of your session: choose it with `/model` before you start.

## The rules in detail

The agent applies these rules on its own. You don't need to know them to start, but they explain why it behaves the way it does.

### When a design is needed

**Always, unless the change is trivial.** You can say that it is trivial, or let the agent judge. For the agent a change is trivial when all of these are true:

- there is one sensible way to do it;
- it leaves open no choice about behavior that you would want to make (for a detail with an obvious default, the agent takes the default and says it);
- it doesn't touch a contract used by other services (API, event, message), a database schema or its data, authentication, permissions or sensitive data, a new dependency or a new piece of infrastructure.

The number of lines doesn't count: renaming a class in fifty files can be trivial, renaming one field of an event isn't.

If you say that a change is trivial and it touches something in the last point, the agent tells you once and waits for your answer. Your word decides.

The document can be short: for a small change, a line or two for each point. If you start `/brainstorming` for something trivial, the agent may show you the change itself and ask for your yes and for the branch, without writing a document. Say so if you want one anyway.

### What the design document contains

- the **acceptance criteria**, taken from the card or confirmed by you. Without a written card, also the request in a few lines;
- why it is done, goals and non-goals, constraints;
- two or three approaches with their trade-offs, the chosen one and the reason;
- the diagrams;
- the planned stack of PRs: which ones, and what each does. It is a forecast: if the split changes, the document isn't updated.

Before publishing it, the agent closes every open decision and tells you the choices it made on its own that change behavior, such as a default value or what happens on an error.

**Documents are history.** Each card gets a new document and old ones aren't updated: they tell the decision made at that moment. To know how the system works today, read the code.

**After the approval, PR 1 isn't touched again.** If the design changes, the document changes in the PR that needs it, and is approved there. If the approved approach doesn't hold up at all, the work stops until the new one is approved.

### Diagrams

They show what changes without reading the code. They are written in Mermaid, which GitHub draws directly in the PR.

| View | When | What it shows |
|---|---|---|
| Repo | Always | The parts of the repo touched by the change and what they talk to |
| Application | The feature changes more than one repo | The services involved and the contracts between them |

Each view has two diagrams with the same layout, **today** and **after the stack**. In the second, everything new, changed or removed names the PR that does it. The application view is in the document of every repo, so each approver sees the whole. What the agent can't read in the code, it asks you or marks as not verified.

### Requests that arrive at the same time

If the change reads some data, decides and then writes or publishes, two requests at the same moment can cause trouble: two orders with the same id, a cancellation while the parcel is leaving. The agent asks you what should happen and recommends a solution.

You can choose to ignore the problem. The document says so in one line and nobody reopens it, not even the reviews. When the change does none of this, the agent doesn't mention it.

### ADRs

An ADR (*Architecture Decision Record*) is a page that says why an architectural choice was made: context, decision, alternatives and consequences, with a link to the design. They live in `docs/adr`.

The agent writes one before publishing a PR, **only if that PR contains such a choice**, and at most one per PR:

- a change to a contract read by other services always goes in, if there was an alternative;
- any other decision goes in if it had a real alternative, if it constrains future work or is expensive to undo, and if somebody would ask why in a year;
- names, rounding, the card's own rules, tests and review fixes stay out.

Each decision is recorded once, in the PR that puts it into effect. Before publishing, the agent tells you what it put in the ADR, and you can add or remove. If a decision changes later, a new ADR is written that cites the old one.

### When the agent asks and when it goes ahead

To let it work alone for a long time, the decisions are collected at the start, in one round of questions. Before it touches the code, the agent:

- asks for the mode and the models;
- shows how it reads the rules of the plan, with an example in numbers, and which files it will change;
- asks about what the plan doesn't say;
- asks whether to clean up a `TODO` or a duplication, if there is one in the code it has to change.

Then it runs to the end. Every decision about behavior gets its own tests, edge cases included.

It **stops and asks** only if something new comes up: the plan or the design is ambiguous, incomplete or wrong; it would have to depart from the plan; the choice concerns behavior, contracts, data, code structure or dependencies. A question that comes from a subagent is passed on to you, not answered in your place.

It **goes ahead** on local details already covered by the conventions of the repo, such as the name of a variable. If it asked about those too, you would end up confirming without reading.

It **changes only what the task needs**. Other problems it notices are listed at the end, not fixed.

### The stack of PRs

It is managed by GitHub and by the `gh stack` extension. There is one plan for each PR.

| Moment | Command | Who runs it |
|---|---|---|
| Create the stack with the design branch | `gh stack init` | The agent |
| Add the branch of the next PR on top | `gh stack add` | The agent |
| Publish branches and PRs | `gh stack submit` | The agent or you, as you choose |
| Move to another branch of the stack | `gh stack checkout <branch>` | You |
| Realign after a change lower down | `gh stack rebase --no-trunk`, then `gh stack push` | The agent, after asking you |
| Solve a conflict with `main` | `gh stack rebase`, then `gh stack push` | The agent, after asking you |
| Merge the whole stack in one operation | `gh stack merge` | You |

- PR 1 contains only the design, and stays open until the whole stack is merged.
- Every other PR contains the code, the tests and, if needed, the ADR.
- Build and tests of each PR pass without the ones that come after.
- The review of a PR looks only at that PR, not at the ones below it.
- **The agent creates new branches, you move between the existing ones.** If you are on the wrong one, it tells you which one is needed and waits. A new card starts from an up-to-date `main`, never from the branch of another card.
- PRs are created as drafts, and the agent never merges.
- **A conflict with `main` blocks the whole stack**, and GitHub doesn't show it on the upper PRs, because it compares each one with the PR below. The agent looks for it when it publishes. To solve it the whole stack moves onto the latest `main`, PR 1 included: its document doesn't change, but the repo may ask you to approve it again.
- The merge happens once, when every PR is approved. The checks and approvals required by the repo apply to each PR.

### Names and language

- **Language.** Talk to the agent in your language. Documents, plans, branches, commits and PRs are in English. Names in the code follow the repo.
- **Branches** are named `<type>/<card>-<name>`, for example `feature/CARD-1-discount-design` and then `feature/CARD-1-discount-storage`. Without a card, `<type>/<name>`. You choose the type (`feature`, `bugfix`, `hotfix`), the agent chooses the name. A repo can have [its own types](#prepare-each-repo). It asks for the type once, at the start.
- **Plans** take the name of the branch: `feature-CARD-1-discount-storage.md`.
- **No signature** of the agent in commits or PRs.

### What is kept and what isn't

- **Versioned:** design documents in `docs/design`, ADRs in `docs/adr`.
- **Not versioned:** `.megapowers`, on your machine only. `plans` holds the plans; `pr` the descriptions of the PRs; `sdd` holds, for each plan, the decisions, the instructions to the subagents, the review reports and the test logs.
- The decisions made during the work end up in the PR description. If you publish the PR yourself, the agent leaves the text ready in `.megapowers/pr`.
- The agent never deletes these files. After the merge you can delete them all.
- If somebody takes over your work, send them the plan: they can't find it in the repo.

### The most important one

**You must be able to explain the PR.** If you can't, it isn't ready.

## Troubleshooting

| What you see | What to do |
|---|---|
| The agent doesn't follow the process | Megapowers isn't active in this session: type `/megapowers`. It has to be started again in every new session |
| It is active, but the agent designs or codes without asking anything | Ask for the design explicitly, or type `/brainstorming` or `/start-plan`. Check that superpowers is [turned off in this repo](#using-it-together-with-superpowers). Small, fast models follow the rules less: change it with `/model` |
| The agent uses megapowers and you don't want it | Say "go on without megapowers" |
| `/brainstorming` starts the skill of another plugin | Use the full name: `/megapowers:brainstorming` |
| "`gh stack` is missing" | `gh extension install github/gh-stack` |
| The agent can't publish | `gh auth status`: log in with `gh auth login` |
| It seems stuck | Ask "are you working?": it answers with the task in progress and how many are left |
| It asks too many questions while it works | The plan was too vague. Tell it to improve the plan first |
| A colleague can't find the plan | It is only on the PC of whoever wrote it. Send them the file |

## What is tested

Megapowers is tested on a [sample repo](test-env/sample-repo/main), a small .NET order service, by following a [guide](test-env/README.md) that says what the agent must do at each step.

| Area | What the tests cover |
|---|---|
| **The process** | From the design to the merge of the stack on GitHub, starting from a card or from a spoken request. Plans run by a single agent and with subagents |
| **The start** | The skills stay still until the developer starts megapowers, also when a message uses the same words. Without it, the agent still puts the design in the first PR and the code in stacked PRs |
| **Direct requests** | Small changes, bugs, reviews, comments on a PR, additions to a published PR, interrupted work |
| **Different repos** | Own branch types, a default branch that isn't `main`, no `gh stack`, a conflict with `main`, a design that spans two repos |
| **Agents** | The whole process on Claude Code. For the others, see [what has been checked](#other-agents) |

The sample repo is small: in a large codebase, start with a small card.

To try it without touching your own repos, use the same [test environment](test-env/README.md). The current version and what changed in each one are in the [changelog](CHANGELOG.md).

## Contributing

**Contributions are not accepted for now**: please don't open pull requests.

You can [open an issue](https://github.com/ngwes/megapowers/issues) to propose a new feature or a change. Say what happens today, what you would like instead and why. A proposal can be declined, even a good one, if it doesn't fit the direction of the project.

If you need something that won't be added here, make your own fork: the MIT license allows it, and the next section explains how to look after it.

## Maintaining your own fork

This section is for those who want to change megapowers for themselves and manage it on their own. This repo is maintained in the same way.

**Before you start**

- Replace `ngwes/megapowers` with your repo in `package.json` and `plugin/.claude-plugin/plugin.json`. Don't skip `package.json`: the automatic release uses that address to know where to publish.
- GitHub keeps Actions turned off in a new fork: turn them on in the **Actions** tab.
- Check that your fork has the tag of the current version, such as `v0.1.0`. Without any tag, the automatic numbering starts from 1.0.0.
- Keep the `LICENSE` file: the MIT license requires it.

**For each change**

1. Change the skill in `plugin/skills`. If you change a rule, change [this README](#the-rules-in-detail) too.
2. Rebuild the test container and [repeat the tests](test-env/README.md) that concern the change.
3. Commit with a message that says what kind of change it is (see below) and bring it to `main`. The rest is automatic.

### Versions

The version is raised by [semantic-release](https://semantic-release.gitbook.io) at every push to `main`, from the commit messages. Never change it by hand. The messages follow [Conventional Commits](https://www.conventionalcommits.org):

| The message starts with | Use it for | New version |
|---|---|---|
| `fix:` | A rule that wasn't followed or was unclear | 0.1.0 → 0.1.1 |
| `feat:` | A new rule, a new skill, a new behavior | 0.1.0 → 0.2.0 |
| `docs:`, `test:`, `ci:`, `chore:` | README, tests, tooling: whoever installed the plugin sees no difference | None |
| `feat!:` | Whoever uses it has to change something, such as a command with a new name | 0.1.0 → 1.0.0 |

For each new version, a GitHub Action updates `plugin/.claude-plugin/plugin.json` and the [changelog](CHANGELOG.md), and creates the tag and the release on GitHub. An update reaches whoever has installed the plugin only when the version changes, so a change to a skill must be a `fix:` or a `feat:`.

The action adds a commit to `main`: run `git pull` before you go on working.

Run `npm install` once after cloning: it turns on the check of the commit messages.

**Taking something from superpowers.** Nothing arrives on its own. Every two or three months, read its release notes from 7.1.0 onwards and copy only what is useful.

What changed from superpowers 7.1.0:

- removed the automatic start, the visual companion and the skills `using-superpowers`, `dispatching-parallel-agents`, `diagnosing-superpowers`, `writing-skills`;
- added `start-plan`;
- rewrote `requesting-code-review` and `finishing-a-development-branch`;
- adapted `brainstorming`, `writing-plans`, `executing-plans`, `subagent-driven-development`;
- added a stop before the fix to `systematic-debugging`, and how to handle the comments on a stacked PR to `receiving-code-review`;
- added to `test-driven-development` a check on the document and on the branch before the first test;
- removed the flowcharts, which repeated the text;
- in the others, almost only names and paths.

## Credits and license

Megapowers is a fork of [superpowers](https://github.com/obra/superpowers) 7.1.0, copyright (c) 2025 Jesse Vincent. Like the original, it is released under the MIT license: see [`LICENSE`](LICENSE).
