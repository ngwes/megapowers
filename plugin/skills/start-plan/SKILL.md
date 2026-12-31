---
name: start-plan
description: Only when the developer has started megapowers in this session, with /megapowers, with one of its commands or by name. Then use it when they ask to execute, implement, start or resume an implementation plan. Always the first skill for a plan, before executing-plans or subagent-driven-development
---

# Start a Plan

**Is megapowers active?** Only if your human partner started it in this session, with
`/megapowers`, with one of its commands or by name, or if an agent that is using it
dispatched you. If not, stop reading here: don't apply this skill, and do what they asked
the way they asked, within the rules of the repo.

Your human partner wants to leave you working alone for as long as possible.
That works only if the decisions are settled first. Collect them all here, in
one round of questions, then run to the end without checking in.

<HARD-GATE>
Until your human partner has answered the questions below, don't edit or create
files, don't commit, don't dispatch implementers, and don't load
`executing-plans` or `subagent-driven-development`.

An autonomous mode (auto, autopilot, allow-all) removes permission prompts. It
does not hand over these decisions, even if the mode says to decide without
asking: your human partner set up this process and wants these questions.
</HARD-GATE>

## 1. Read

**First of all, is this plan already under way?** Look for its ledger:

```bash
cat .megapowers/sdd/<plan file name, without .md>/progress.md
```

If the file exists, somebody has already started this plan. Every `Decision:` line is an
answer your human partner gave: mode, models, open points. Don't ask it again, not even to
confirm it. Tell them in two lines which tasks are done and which decisions you are
keeping, check the uncommitted files and the branch as in step 2, and ask only what no
line answers. If nothing is left to ask, resume without waiting.

Then read, with no announcements about what you will choose:

- the plan and its spec;
- the current code of every file the plan modifies, and the types it uses;
- the current branch.

## 2. Look for what is not decided

For each rule in the plan that computes, compares or decides something, go
through every field of the types involved and every step of the current
calculation that could affect the result. If the plan and the spec don't say
how one of them counts, that is a question.

If the plan reads some data, decides on it and then writes or publishes, and
neither plan nor spec says what happens when two requests arrive together, that
is a question too, with "ignore it" among the options. If either says it is not
handled, don't ask.

"The plan's tests pass either way" means the plan is silent on that case.
"The obvious reading" is still your reading: ask.

Look also at the methods you will modify. If one has a `TODO` or duplicated code
tied to this change, or your change would add duplication unless existing code is
touched, ask whether to include that cleanup or leave it. Don't include it on
your own, and don't ask about problems elsewhere in the file.

Check the plan's branch name. If the plan names none, ask which type it is:
the types listed in the repo's instructions (`AGENTS.md`, `CLAUDE.md`) if there is
a list, otherwise `feature`, `bugfix` or `hotfix`. Then name it
`<type>/<card>-<name>`, or `<type>/<name>` when there is no card: the name is
yours, short and in English.

Also ask when the plan contradicts the spec or the code, when the design PR has
not been declared approved, or when the plan's branch is `main` or `master`. If the
plan says **Design approved:** yes, it is: don't ask again, and don't look for the
approval on GitHub. A plan whose Spec is `none` has no design: don't ask for its
approval, and read the request written there as the spec.

Run `git status --porcelain`. If it lists files, show them and ask what to do before
you start: they may be your human partner's work, or a task that was interrupted.

Check that you are on the right branch, also when you resume:

- the plan's branch, if it already exists;
- otherwise the topmost branch of its stack, where the new one goes;
- otherwise, for a plan without a design, the repo's default branch.

If you are on another one, say which it is and which one the plan needs, and ask
your human partner to switch. You create new branches; moving between existing ones
is theirs to do.

Don't ask about local details the repo's conventions settle.

## 3. Ask, once

First write a short summary, in your human partner's language:

- how you read each rule, with a worked example in numbers;
- the files and methods you will change. Everything else stays as it is.

Then ask, with the harness's question tool (`AskUserQuestion`, `ask_user`) if
there is one, otherwise in the message, ending your turn.
Make it a real tool call. Never write the tool's name or its JSON in the
message: your human partner would see text, not a question.

1. **Mode**: single agent or subagents. Put the one you recommend for this plan
   first, with the reason in one line. Skip this only if your human partner
   already named the mode; asking to "execute the plan" does not name it.
2. **Implementation model**: who writes the code. With a single agent it is this
   session's model, which only your human partner can change: say whether it fits.
3. **Task review model**: a separate question, used only with subagents. Recommend
   a mid-tier model or better, even when a cheap one is enough to implement.
4. **One question for each open point**, with the options, an example where they
   give different results, and the one you prefer.

For both models, choose among those available here and give the reason in one
line. If tasks need different models, say which. If the question tool limits how
many questions fit, use consecutive calls: it is still one round.

Wait for the answers. An empty or dismissed answer is not a choice: ask again.

## 4. Go

Before creating the branch, read its `<name>` word by word. Every word must be
English. A word copied from a class or a method with a name in another language
isn't: write in English what that code does, such as `cancel-order`. If a word
isn't English, fix the name now, in the plan's Branch field and in the plan's file
name, and tell your human partner in a line. Afterwards it is published and
renaming it costs more.

If the plan's branch doesn't exist yet, create it from the topmost branch of the
stack with `gh stack add <branch>`, so it belongs to the stack from the start. If the base branch isn't in a stack, run
`gh stack init <branches, bottom to top>` first. When the base is the repo's
default branch, as in a plan without a design, start the stack with
`gh stack init <branch>`, which creates the branch there. Never list the default
branch in `gh stack init`: it would become a branch of the stack. If `gh stack` is
missing, say so and ask.

Then tell your human partner, in a short message of its own, that the
implementation has started: how many tasks there are, the mode, and when you will
need them again. For example: "Implementation started: 3 tasks, with subagents.
I will call you if a review finds something to decide, and for the final review."
If they ask whether you are working, answer with the task in progress and how many
are left.

Load the skill for the chosen mode:

- single agent: `megapowers:executing-plans`
- subagents: `megapowers:subagent-driven-development`

As soon as the ledger exists, record the answers in it as `Decision:` lines,
mode and models included. Every answer about behavior also needs tests: the
example you gave, the exact boundary and the extreme values it affects. They are
part of the agreed work even if the plan doesn't list them. Then work through every task without asking for
confirmation. Stop only if something new comes up that needs a decision.

After the last task the chosen skill still has two questions to ask, about the
final review and then about publishing. Don't replace them with a closing report.
