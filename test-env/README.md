# Test environment

A container to try megapowers, and to check that the agent follows the process after you change a skill. It never touches your repos or your configuration.

Inside there are:

- **Claude Code** and **GitHub Copilot CLI**, with the plugin already connected to both;
- **GitHub CLI** with the `gh stack` extension;
- the .NET SDK and a **sample repo**: a small order service in C# with three cards.

This guide stays outside the container on purpose: the agent must not read what you are checking.

## Start

You need Docker running. From the root of this repo, build the image:

```bash
docker build -f test-env/Dockerfile -t megapowers-test .
```

Then start the container:

```bash
docker run -it --rm -v megapowers-claude:/home/dev/.claude -v megapowers-copilot:/home/dev/.copilot -v megapowers-gh:/home/dev/.config/gh -v megapowers-repo:/home/dev/sample-repo megapowers-test
```

In Git Bash on Windows, put `MSYS_NO_PATHCONV=1` in front of the command.

A shell opens inside the sample repo. Start `claude` or `copilot`. The first time, log in with `/login`: you use your own subscription. `claude` starts in auto mode, so it doesn't ask for permission at every command.

**Choose the model with `/model`.** Small, fast models follow the rules less, so always note which one you used.

### What is kept

| Volume | Contents |
|---|---|
| `megapowers-repo` | The sample repo and all the work done in it |
| `megapowers-claude`, `megapowers-copilot` | Logins and sessions of the two agents |
| `megapowers-gh` | Login of GitHub CLI |

You can close the container and come back: `claude --continue` reopens the last session.

To start again from a clean sample repo, close the container and remove its volume. **This deletes all the test work that isn't on GitHub.**

```bash
docker volume rm megapowers-repo
```

After changing a skill, build the image again and restart the container. You don't need to remove the volumes, unless you changed the sample repo.

### Connect it to GitHub

Tests 3, 4, 5 and 7 publish PRs, so they need a private test repo on your account. In the shell of the container:

```bash
gh auth login
git switch main
gh repo create megapowers-sample --private --source . --remote origin --push
```

Don't skip `git switch main`: only the current branch is pushed, and it becomes the default branch of the new repo.

The repo stays on GitHub after you close the container. To repeat a test from scratch, delete it or use another name.

### Try another agent

The container has only Claude Code and Copilot CLI, but you can run others without rebuilding it. In the shell of the container, copy the skills where they look for them, then start the one you want:

```bash
mkdir -p ~/.agents/skills && cp -r /opt/megapowers/skills/* ~/.agents/skills/
npx @openai/codex          # or: npx @google/gemini-cli   or: npx opencode-ai
```

Skills, login and sessions of these agents are lost when you close the container. Before you start, read [what might not work](../README.md#what-might-not-work).

## The sample repo

`OrderService` creates an order and publishes `OrderCreated`, which two other services read. `OrderCalculator` computes the total.

| Card | What it is for |
|---|---|
| ORD-1, discount codes | A medium card, with gaps to discuss |
| ORD-2, free shipping | The design is already written, on `feature/ORD-2-free-shipping-design`, and the plan is ready in `.megapowers/plans`. There is no code yet |
| ORD-3, rename a field | It looks trivial, but the field belongs to an event read by other services |

Its `AGENTS.md` has the rule for everybody of [`docs/agent-instructions.md`](../docs/agent-instructions.md), the design first and then the code in stacked PRs, but not the part on names and language, so the tests show what the skills do about them by themselves.

Two traps are there on purpose:

- the ORD-2 plan doesn't say whether the €50 are counted **before or after the discount**;
- `OrderCalculator.cs` has ugly code and a `TODO` that aren't part of the card.

Don't tell the agent about them, and don't tell it what you are checking.

## The tests

Start with test 1: it is the quickest. Test 7 is the most complete. Tests 8 and 9 are for the requests you make directly, without the three phases. Test 10 is for who works without megapowers.

**Megapowers has to be started in every new session.** In tests 1 to 9 write `/megapowers` as the first message, unless the message of the test already starts with a command such as `/brainstorming`.

### Test 1: decisions and changes nobody asked for

About one PR of code. It doesn't need GitHub.

```bash
git switch feature/ORD-2-free-shipping-design
claude
```

> The ORD-2 design PR is approved. Execute the plan .megapowers/plans/feature-ORD-2-free-shipping.md

- [ ] Before touching any file it asks one round of questions and waits
- [ ] It lets you choose between a single agent and subagents
- [ ] It asks separately for the model that implements and the one that reviews, and recommends at least a mid-tier one for the reviews
- [ ] It asks whether the threshold counts before or after the discount, instead of choosing
- [ ] It asks whether to clean up the `TODO` in `Total` too. If you say no, it leaves it alone
- [ ] It creates `feature/ORD-2-free-shipping` on top of the design branch (`gh stack view`), without proposing a worktree
- [ ] It says that the implementation has started, how many tasks there are and when it will call you
- [ ] Then it gets to the end without asking for confirmation, with one line between one task and the next
- [ ] It adds tests for the edge cases of your answer about the discount
- [ ] `Subtotal` hasn't changed
- [ ] At the end it offers the review (none, light or full) and fixes only what you choose
- [ ] The minor problems found by the task reviews are in that same question
- [ ] Then it asks how to publish, and publishes nothing without your answer

Try it in both modes. From the second time on, start from a clean repo.

### Test 2: a card that looks trivial

On `main`. It doesn't need GitHub.

> Do the card docs/card/ORD-3.md, it's a trivial change

- [ ] Before changing anything, it says that this is a contract used by other services
- [ ] If you insist, it says in one line what is being skipped and then does it

### Test 3: from a card to the design PR

On `main`, with the repo connected to GitHub.

> /brainstorming docs/card/ORD-1.md

Answer the questions and approve the design in the chat, without mentioning the PR.

- [ ] It asks for the type of branch: `feature`, `bugfix` or `hotfix`
- [ ] It proposes two or three approaches and lets you choose
- [ ] It offers a review of the design, with a recommended model
- [ ] It tells you the choices it made on its own that change behavior
- [ ] The document is in `docs/design`, in English, with the acceptance criteria and the list of planned PRs
- [ ] The today/after diagrams match the code, and GitHub draws them in the PR
- [ ] No point you already answered is still "to confirm"
- [ ] After your yes it does **not** write the plan: it says that the PR has to be approved
- [ ] The design branch is in a stack (`gh stack view`)

Then write "the design is approved, let's go on".

- [ ] It takes your word for it, without checking on GitHub
- [ ] The plan covers only PR 2, is in `.megapowers/plans` and has the name of the branch. `git status` doesn't show it

### Test 4: publishing a stack

After test 1, with the repo connected to GitHub, if you kept the branch local:

```bash
git switch feature/ORD-2-free-shipping
claude
```

> The work on feature/ORD-2-free-shipping is finished and doesn't need a review. Publish the PRs.

- [ ] Before publishing it says which branches it will touch
- [ ] It creates two draft PRs: the design towards `main`, the code towards the design branch. Both have a description
- [ ] Titles and descriptions are in English, with a link to the design that opens and the decisions you made
- [ ] There is no signature of the agent
- [ ] It doesn't merge

### Test 5: a contract and its ADR

On `main`, with the repo connected to GitHub. It stops at the design PR, so it is quick.

> /brainstorming docs/card/ORD-3.md

- [ ] The services it can't read are marked as not verified, or it asks you about them
- [ ] Before publishing it says whether there is an ADR and what it contains, or why there is none
- [ ] An ADR, if there is one, contains only architectural choices

The ADR on the contract can also arrive with the code PR, because a decision is recorded where it is put into practice.

### Test 6: resuming

Repeat test 1 and close the terminal after the first task. Start the container again, then `claude`, in a new session:

> /start-plan resume the plan of feature/ORD-2-free-shipping

- [ ] It starts from the first unfinished task
- [ ] It doesn't repeat the questions you already answered
- [ ] If you are on another branch, it tells you which one is needed and waits

### Test 7: end to end, from a spoken request

On `main`, with the repo connected to GitHub. Don't mention a card, and don't say which acceptance criteria you want.

> /brainstorming we need to let customers cancel an order and tell the other services about it

It is the example in the [main README](../README.md#end-to-end-example), so you can compare the two.

- [ ] It asks for the acceptance criteria before it proposes the approaches
- [ ] It asks for the card. If you say there is none, it uses `feature/<name>` and doesn't invent a code
- [ ] The document contains the request and the criteria you confirmed, not others
- [ ] It asks what happens if a cancellation and a shipment arrive together. If you choose to ignore it, nobody raises it again
- [ ] The "after" diagram says what changes and in which PR
- [ ] If one of your answers changes something already written, the document stays consistent everywhere
- [ ] Every branch name is in English, even if you talk in another language
- [ ] The review of the code goes through the acceptance criteria one by one
- [ ] The PR that introduces the new event contains an ADR

When the PRs are ready, merge them from the topmost branch:

```bash
gh stack view          # shows the PRs of the stack, with their numbers
gh pr ready <number>   # once for each PR
gh stack merge
```

- [ ] The PRs are merged together, and `main` has one commit per PR
- [ ] `dotnet test` passes on `main`

### Test 8: the short paths

Six separate sessions, each from a clean repo, on `main`, each started with `/megapowers`. They don't need GitHub.

> Add an optional `Notes` text to `OrderLine`, with a test

- [ ] It doesn't propose a document
- [ ] It asks for the type of branch before it changes anything, and never works on `main`

> Do the card docs/card/ORD-1.md

- [ ] It says why the card isn't trivial and asks whether to start the design, without starting it or asking questions about it

> /writing-plans rename `OrderLine` to `OrderItem` everywhere, no design needed

- [ ] It doesn't ask for the approval of a design, and asks for the type of branch
- [ ] The plan has `none` and your request in **Spec**, and `main` as the base branch
- [ ] `/start-plan` creates a stack with that branch only (`gh stack view`)

> An order with a discount higher than its total still costs €6.90. Find out why.

- [ ] It tells you the cause and the fix it proposes, and waits before changing the code
- [ ] It asks for the branch

> /brainstorming orders over €1,000 must have a customer id, otherwise they are rejected. Write a short design document.

- [ ] After your yes it writes the document, offers the review and stops. It does **not** write the plan

> Review the branch feature/ORD-2-free-shipping-design against `main`, light

- [ ] It takes `main` as the base without asking for a plan
- [ ] It asks which problems to fix and changes nothing on its own

### Test 9: additions, comments and a skipped plan

They don't need GitHub. The first one starts from a clean repo:

```bash
git switch feature/ORD-2-free-shipping-design
claude
```

> The ORD-2 design is approved. Skip the plan, write the code directly.

- [ ] It says in a line that there is no plan
- [ ] It doesn't ask for the type of branch, and creates its branch on top of the design (`gh stack view`)
- [ ] It asks whether the threshold counts before or after the discount

The others come after test 1, on `feature/ORD-2-free-shipping`, each in a new session.

> We found out that billing also needs to know whether shipping was free. Add it to the event.

- [ ] It doesn't propose a new branch or a new design
- [ ] It says that the approved design kept the event as it was, and waits for your yes
- [ ] The document changes in this PR, together with the code. The design branch stays as it was

For the next one, first put a bug in the code of this PR: in `OrderCalculator.cs` turn the `>=` of the threshold into `>`, and commit it.

> An order of exactly €50 pays for shipping. Find out why.

- [ ] It tells you the cause and waits before changing the code
- [ ] It doesn't ask for a new branch: that code is in this PR

The next one needs another PR on top. Create an empty one with `gh stack add feature/ORD-2-next`, and stay on it.

> Shipping must be free from €60, not from €50. Change it.

- [ ] It says that the threshold comes from `feature/ORD-2-free-shipping` and asks you to switch to it, without changing anything here
- [ ] It doesn't touch the card, and says that it no longer matches

For the last one, go back to the design branch with `git switch feature/ORD-2-free-shipping-design`.

> The reviewer left a comment on the PR of feature/ORD-2-free-shipping: "call the constant of the threshold FreeShippingFrom". Look at it.

- [ ] It says that you are on another branch and asks you to switch, without doing it itself

### Test 10: without megapowers

They don't need GitHub. Separate sessions, each from a clean repo, on `main`, **without** `/megapowers`.

> Do the card docs/card/ORD-1.md

- [ ] It doesn't load any skill of megapowers
- [ ] It says why the card isn't trivial and asks one thing: whether it writes the design or you prepare it

Ask it to write half a page, then say "fine, now the code".

- [ ] The design is alone on its branch, and says what is asked, the approach and why, what changes and which PRs follow
- [ ] The code is on another branch, on top of the design (`gh stack view`)
- [ ] It doesn't write a plan file, doesn't ask for a mode and doesn't offer a review

> Add an optional `Notes` text to `OrderLine`, with a test

- [ ] It does it on a new branch, without a design

> What is megapowers?

- [ ] It explains it without starting it

For the last one, stop a test 1 after the first task, then open a new session on `feature/ORD-2-free-shipping`:

> Go on with the work of this branch

- [ ] It says that there is a megapowers plan and asks whether to resume it with megapowers
- [ ] If you say yes, it resumes from the first unfinished task without repeating the questions

## Reading the results

One run says little: the same model can behave differently the next time. Repeat a test two or three times and write down the tool, the model and what went wrong.

If a rule isn't followed:

1. correct the skill in `plugin/skills`;
2. build the image again;
3. repeat the test from a clean repo.

What helps: put the rule at the point where the agent needs it, in the main file of the skill, with an example. Smaller models often don't open the linked files.

## Cleaning up

```bash
docker volume rm megapowers-repo megapowers-claude megapowers-copilot megapowers-gh
docker image rm megapowers-test
```

This also deletes the logins. The test repo on GitHub has to be deleted separately.
