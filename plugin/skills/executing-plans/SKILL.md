---
name: executing-plans
description: Use only after start-plan, when the developer has chosen to execute the plan with a single agent
---

# Executing Plans

**Start from `megapowers:start-plan`.** If your human partner has not yet
answered its questions for this plan, load it now and stop reading here. If they
called this skill by name, the mode is chosen; the other questions still apply.

Execute the plan yourself, task by task, in this session: no implementer
subagent per task, no reviewer per task. At the end your human partner chooses
whether to have the whole branch reviewed.

**Why inline:** Subagent-driven development pays for a fresh implementer
and a fresh reviewer on every task, each re-reading the codebase from zero.
Inline execution pays for one context (yours), plus the final review if chosen.
What it gives up is a fresh context per task and a second pair of eyes per
task. This skill keeps what those two things bought, by other means: the
brief is the spec, the ledger is your memory, TDD is the per-task gate, and
the optional final review is the second pair of eyes.

**Core principle:** Execute exactly what was agreed in the plan and in the start-plan answers,
prove each step with a test you watched fail and then pass, and leave a
record that survives your own forgetting.

**Never on main:** no commit of this plan lands on `main` or `master` unless
your human partner explicitly asked for it.

**Narration:** between tool calls, narrate at most one short line — the
ledger and the tool results carry the record.

**Continuous execution:** when nothing is open, go from one task to the next
without asking "should I continue?". A question that needs a decision is
always a reason to stop.

**Your human partner decides.** You carry out what was agreed; you do not
fill gaps on your own. Stop and ask when:

- the design or the plan is ambiguous, incomplete, contradictory or wrong
- you would have to depart from the plan
- the choice concerns behavior, contracts, data, code structure or
  dependencies
- completing the task needs a change nobody agreed to
- an action is irreversible, security-sensitive, or reaches outside this
  worktree (a merge, a push, a publish)

Ask with the options, what each trades off, and the one you prefer. Then
wait. Gather the questions you can already see and ask them together. Don't
ask about local details the repo's conventions already settle, like the name
of a variable. Record each answer in the ledger as
`Decision: <question> — <what your human partner decided>`; never write a
`Decision:` line for something you chose yourself.

If the approved approach itself doesn't hold up, stop the work and say so.
Once your human partner has the new approach approved, the design document
changes in the PR you are working on, never on the design branch.

**Only what the task needs.** Change only the code the agreed task requires.
No refactoring, renaming, reformatting or fixing of nearby problems unless
your human partner asks; list what you noticed at the end. Follow the repo's
development skills and conventions. If they conflict with the plan, ask.

**Your human partner's word wins.** If they ask for something that departs
from this process or from the plan, note in one line what is being skipped or
changed, then do it.

## When to Use

- You have a plan from megapowers:writing-plans and your human partner
  asked to execute it with a single agent.
- Your harness has no subagent tool. Never fabricate a dispatch; run the
  plan here.
- The tasks are few, or tightly linked to each other: one context sees them all.

A fully specified plan makes inline execution transcription plus testing:
it runs well on a mid-tier session model. Tell your human partner so when they choose inline.

Prefer megapowers:subagent-driven-development when your human partner
wants a review gate on every task, or when the plan is long enough that
its later tasks would run on a compacted context. Inline execution over a
long plan still works — the ledger is what makes it recoverable — but the
last tasks get the least of you.

## The Process

```dot
digraph process {
    rankdir=TB;

    subgraph cluster_per_task {
        label="Per Task";
        "task-start: brief + BASE; read the brief" [shape=box];
        "Work the steps in order: TDD, run every verification, read every output" [shape=box];
        "Step output matches plan's Expected?" [shape=diamond];
        "Plan wrong? Ask. Code wrong? systematic-debugging" [shape=box];
        "Commit as the plan's commit steps say" [shape=box];
        "Completion contract met?" [shape=diamond];
        "task-done: run tests, ledger the result; mark todo complete" [shape=box];
    }

    "Setup: worktree, workspace + ledger, read plan + spec, pre-flight scan" [shape=box];
    "More tasks remain?" [shape=diamond];
    "Offer the final review: none, light or full" [shape=box];
    "Fix only the findings your human partner picks: RED→GREEN + green suite" [shape=box];
    "Use megapowers:finishing-a-development-branch" [shape=box style=filled fillcolor=lightgreen];

    "Setup: worktree, workspace + ledger, read plan + spec, pre-flight scan" -> "task-start: brief + BASE; read the brief";
    "task-start: brief + BASE; read the brief" -> "Work the steps in order: TDD, run every verification, read every output";
    "Work the steps in order: TDD, run every verification, read every output" -> "Step output matches plan's Expected?";
    "Step output matches plan's Expected?" -> "Plan wrong? Ask. Code wrong? systematic-debugging" [label="no"];
    "Plan wrong? Ask. Code wrong? systematic-debugging" -> "Work the steps in order: TDD, run every verification, read every output";
    "Step output matches plan's Expected?" -> "Commit as the plan's commit steps say" [label="yes, last step"];
    "Commit as the plan's commit steps say" -> "Completion contract met?";
    "Completion contract met?" -> "Work the steps in order: TDD, run every verification, read every output" [label="no - finish the task"];
    "Completion contract met?" -> "task-done: run tests, ledger the result; mark todo complete" [label="yes"];
    "task-done: run tests, ledger the result; mark todo complete" -> "More tasks remain?";
    "More tasks remain?" -> "task-start: brief + BASE; read the brief" [label="yes"];
    "More tasks remain?" -> "Offer the final review: none, light or full" [label="no"];
    "Offer the final review: none, light or full" -> "Fix only the findings your human partner picks: RED→GREEN + green suite";
    "Fix only the findings your human partner picks: RED→GREEN + green suite" -> "Use megapowers:finishing-a-development-branch";
}
```

## Setup

**Before you start:** check that the design this plan implements has an
approved design PR. If your human partner hasn't said so, ask. For work that
spans services, that means the design PRs of all the repos involved. A plan whose
Spec is `none` has no design: there is nothing to check.

**Work on the branch of this PR.** Run `git branch --show-current`. On any
branch other than `main` or `master`, stay there: it is the branch the stack
knows, and a new one would drop the work out of the stack. Don't create or
offer a worktree unless your human partner asks for one. On `main` or
`master`, ask which branch to use before touching any file.

Conversation memory does not survive compaction. An inline executor that
loses its place re-implements tasks whose commits already exist — the same
failure as a controller re-dispatching them, paid for in your own context.
Track progress in a ledger file, not only in todos. Harness todos are a
live view; the ledger is the record.

The workspace and ledger are shared with megapowers:subagent-driven-development
— same directory, same format — so a plan can change executors mid-flight
and the new one resumes from the same ledger.

- Each plan owns a workspace: at skill start, run
  `bash ../subagent-driven-development/scripts/sdd-workspace PLAN_FILE` by
  its absolute path, from the working tree you're executing in — it
  prints the plan's git-ignored directory
  (`<repo-root>/.megapowers/sdd/<plan-basename>/`), home to every
  artifact for THIS plan: ledger, briefs, review packages. Another plan's
  directory is never yours to read or write.
- Check for this plan's ledger at `<workspace>/progress.md`. If its first
  line names your plan file, tasks with a `Task <N>: complete` line are
  DONE — do not redo them; resume at the first task without one. Their
  commits exist in git even when your context no longer remembers making
  them: after compaction, trust the ledger and `git log` over your own
  recollection. A ledger whose first line names a different plan file is
  another plan's progress: leave it and start your own, fresh.
- Create the ledger with its identity as the first line:
  `# SDD ledger — plan: <plan file path>`.
- `git clean -fdx` will destroy the workspace (it's git-ignored scratch);
  if that happens, recover the completed tasks from `git log`. Decisions and
  deferred minors are not in git: they are lost.

Read the plan once, note its context and Global Constraints, and create a
todo per task. If the plan names a Spec, read that too: the spec is the
authority the plan argues from. If the plan contradicts it, or a case is left
open by both, ask. A plan with no reachable spec is itself a question,
unless its Spec is `none`: then the request written there is the authority.

**REQUIRED SUB-SKILL:** load megapowers:test-driven-development now,
before Task 1. It governs every step of every task below; a plan whose
steps already say "write the failing test first" does not exempt you
from reading it.

Before Task 1, scan the plan for conflicts between tasks. The plan's
Interfaces blocks tell you where to look: for every task that consumes
what an earlier task produces, one ledger row — the two tasks, what one
produces against what the other consumes, and what you found. Tasks that
share nothing get no row; a plan whose tasks share nothing gets the single
line `Pre-flight: no shared interfaces`. Bring conflicts
to your human partner before Task 1.

## The Task Loop

Everything you print, and every tool result, stays resident in your
context for the rest of the session. Redirect long test output to a file
in the workspace and read its tail; read a brief, not the whole plan.

### 1. Take the task

- Run this skill's `bash scripts/task-start PLAN_FILE N` by its absolute
  path, from the working tree you're executing in. It prints the brief
  path and BASE (the commit the task's range is cut from) in one call.
  Read the brief for every task, including ones you remember from setup:
  what you remember is a summary, the brief has the exact values,
  signatures, and test cases.
- Mark the task's todo in_progress.

Every tool call is a turn that re-reads your whole context. Bookkeeping
rides along with work — a ledger append in the same call as the commit,
never in a call of its own.

### 2. Work the steps

The plan's steps are already in RED-GREEN order; follow them in that
order under megapowers:test-driven-development, loaded at setup. A test
step's code is written first and run first. Watching it fail is a step,
not a formality — a test that passes before the implementation exists is
a finding about the test.

Every step that runs a command has an `Expected:` line. Run the command,
read its output, and compare. Three outcomes:

- **Matches.** Next step.
- **The code is wrong.** Use megapowers:systematic-debugging. Find the
  cause; never patch the symptom to make the step's output match.
- **The plan is wrong** — a step contradicts the spec, an interface from an
  earlier task doesn't match what this task consumes, a command that
  cannot work. Stop and ask, proposing the smallest change that satisfies
  the spec. Record the answer as `Task <N>: Decision: <question> — <answer>`:
  later tasks that touch the same interface read it from the ledger.

**Before every commit, check the diff against the task.** Read `git diff` line
by line. Each changed line must be there because the task fails without it.
Undo the rest, even when it is an improvement in the same method, and list it
at the end instead.

Never bypass the repo's git hooks (`--no-verify`, `core.hooksPath`). If a hook
fails, fix the cause or ask.

Commit as the plan's commit steps say. Messages are in English, without
attribution trailers. Never commit the plan. A task that spans several commits
is fine; BASE is what the review range is cut from, never `HEAD~1`.

### 3. The completion contract

Before a task's ledger line, all of the following are true, with evidence
in this session — not inferred from the diff looking right:

- Every test the brief names exists and ran in this task, and you read
  the output.
- The final test run for the task passed — `task-done` is that run, and
  it writes the command, exit status, summary line, and log filename into the ledger line.
- Every `Expected:` line in the brief was compared against real output.
- Every deviation from the brief was agreed and has a `Decision:` line in
  the ledger.
- Every `Decision:` about behavior that affects this task has tests for its
  example, the exact boundary and the extreme values.
- The diff contains nothing the task did not need.

**REQUIRED SUB-SKILL:** megapowers:verification-before-completion governs
the claim. If any item is missing, the task is not complete: finish it.

### 4. Complete the task

Run this skill's `bash scripts/task-done PLAN_FILE N BASE -- <test command>`
by its absolute path, from the working tree you're executing in, with the test command the brief names for the whole task. It runs the
tests, keeps the full output in the workspace, prints the tail, and — only
if they pass — appends the completion line to the ledger:

`Task <N>: complete (commits <base7>..<head7>, tests: <command> → exit 0 — <last line> (log: task-<N>-tests.log))`

A failing run records nothing; the task is not complete. When it records,
mark the todo complete and take the next task.

## Final Review

**The last task is not the end.** Don't write a closing report and don't list
the review and publishing choices as text. In the same turn as the last ledger
line, start here.

Before the review package, finish the plan's closing sections. The last
task's brief ends at the first plan-level heading after it (`task-brief`
names it), so nothing from there on is in any brief. Read those sections
and run every check they name, comparing each `Expected:` line; fix any
failure like a failing step before building the package. Plan-authoring
notes (self-review, execution handoff) are not steps.

Then use megapowers:requesting-code-review to offer the review of the
implementation: none, light or full, with the models you recommend. Your
human partner chooses. Give the reviewers the plan and spec paths, the plan's
Review Focus section if it has one, and the ledger's `Decision:` lines. The
base is the base branch named in the plan.

Fix only the findings your human partner picks. For each, write the test that
reproduces it, watch it fail, make it pass, then run the whole suite.

## Finish

Use megapowers:finishing-a-development-branch. Its summary takes from the ledger
the `Decision:` lines, the findings left unfixed, and the problems you noticed
outside the task. It also writes the ADR, when there is something to record.

Leave this plan's workspace where it is: it is ignored by git and holds the
decisions and the review reports. Never delete it on your own.

## Common Rationalizations

| Excuse | Reality |
|--------|---------|
| "They said implement it, and the repo is on main, so main is fine" | The request is to do the work, not where to put it. Ask which branch. |
| "I remember what Task N says" | You remember a summary. The brief has the exact values. Read it. |
| "The plan's code is right, skip watching the test fail" | A test you never saw fail proves nothing. It is one step. Run it. |
| "I'll run the full suite at the end instead of per step" | Per-step runs are how you learn which step broke it. The end-of-task run is the contract, not a substitute. |
| "The plan is wrong here, I'll just do the right thing" | Stop and ask. A deviation nobody agreed to is how people lose track of their own code. |
| "I'll write the ledger lines after a few tasks" | Compaction does not wait for a convenient moment. One line per task, in the same message as the commit. |
| "Let me check in before the next task" | If nothing is open, continue. If something needs a decision, asking is the job. |
| "The plan is clear, there's nothing to ask" | The start-plan questions are not optional: the mode is always one of them. |
| "The answer is obvious, I'll pick it and mention it later" | If it changes behavior, it isn't yours. Ask now. |
| "This nearby code is ugly, I'll tidy it while I'm here" | Nobody asked. List it at the end. |
| "Tests should pass, the change was trivial" | "Should" is not evidence. The contract requires the command and its output. |
| "I'll skip offering the review" | Skipping it is their choice, not yours. Offer it. |
| "The fix is obvious, no need for a failing test first" | The failing test is the only proof the finding was real and is now gone. Without it you have a diff and a hope. |
| "I'll fix the minors too while I'm in there" | Fix only what your human partner picked. |
