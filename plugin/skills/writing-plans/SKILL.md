---
name: writing-plans
description: Only when the developer has started megapowers in this session, with /megapowers, with one of its commands or by name. Then use it when they ask for an implementation plan, with or without a design, or say that a design is approved and want to go on. Never start it on your own after a design is written
---

# Writing Plans

**Is megapowers active?** Only if your human partner started it in this session, with
`/megapowers`, with one of its commands or by name, or if an agent that is using it
dispatched you. If not, stop reading here: don't apply this skill, and do what they asked
the way they asked, within the rules of the repo.

## Overview

Write implementation plans for an engineer who has not seen this codebase or this spec. Assume they write idiomatic code in the project's language once they know the exact interface and the exact test, and that they will stop and ask wherever the plan leaves a choice open. What they cannot know is what you decided: which files, which names and signatures, which values from the spec, which tests prove each task. Document those. Give them the whole plan as bite-sized tasks. DRY. YAGNI. TDD. Frequent commits.

**Announce at start:** "I'm using the writing-plans skill to create the implementation plan."

**Context:** If working in an isolated worktree, it should have been created via the `megapowers:using-git-worktrees` skill at execution time.

**Save plans to:** `.megapowers/plans/<branch name, with / written as ->.md` in the repo
  root, such as `.megapowers/plans/feature-CARD-1-discount-storage.md`
- **If this branch already has a plan,** add the new tasks at its end and continue the
  numbering. The finished tasks stay: the ledger recognizes a task by its number.
- **Plans are working files: never commit them.** If `.megapowers/.gitignore` is
  missing, create it with the single line `*`, then check with
  `git check-ignore <plan path>`.
- The branch is `<type>/<card>-<name>`, or `<type>/<name>` when there is no card. Take type and card from the design branch.
  With no design branch, ask your human partner which type it is: the types
  listed in the repo's instructions (`AGENTS.md`, `CLAUDE.md`) if there is a list,
  otherwise `feature`, `bugfix` or `hotfix`. The name is yours: short, in English, saying what the PR does. Translate it even
  when the design branch or the code uses another language: a PR that adds
  a method to mark an order as shipped is `mark-order-shipped`, whatever the
  method is called. Never copy a word of another language into the name.
- User preferences for plan location override this default.

**Language:** the plan is in English, commit messages in its steps included. Names
already in the code stay as they are.

## Before You Write

- **Is there a design for this work?** Look in `docs/design`, on the other
  branches too (`git branch -a`): a design waiting for approval is only on its own
  branch. If there is none, or your human partner says none is needed, see
  [Without a design](#without-a-design): there is no approval to ask for and no
  list of PRs to follow. Everything else below applies to the request too, the
  open choices and the requests that arrive together included.
- **The design PR must be approved.** Your human partner's word is enough, also
  in the form "it's fine, let's go on": don't look for the approval on GitHub and
  don't ask again. If they haven't said so, ask. For work that spans services, that means the design PRs of all the
  repos involved.
- **Read the code this PR starts from.** The design document and the code of the
  PRs below are on the branches of the stack, not on the default branch. If you
  are on another branch, as in a new session, don't switch: find the topmost branch
  of the stack with `git branch -a` and read from it with
  `git ls-tree -r --name-only <branch>`, `git show <branch>:<path>` and
  `git grep <text> <branch>`.
- **One plan covers one PR of the stack** listed in the design. If they didn't
  say which, take the first one that has no code yet and say which you took. Ask
  only if you can't tell. Build and tests must pass with this PR alone, without the
  ones that come after it.
- **Name the base branch**: the branch of the PR below this one.
- **Your human partner decides.** When the design leaves open a choice about
  behavior, contracts, data, structure or dependencies, ask before you write
  the plan. Look for rules that interact with no stated order, and values that
  can be read two ways. Never settle one silently in the plan.
- **Requests that arrive together.** When the design says how they are handled,
  the plan names the steps that must not be separated and adds a test with two
  requests at once. When it says they are not handled, respect it: no test and no
  question. When it says nothing and this PR reads some data, decides on it and
  then writes or publishes, ask, with ignoring it among the options, and record
  the answer in the plan's Global Constraints.

### Without a design

Say in one line that there is no design. Don't ask for an approval and don't
write a design on your own.

- Every change needs a design document, unless it is trivial: there is one sensible
  way to do it, it leaves open no choice about behavior that your human partner would
  want to make, and it doesn't touch a contract used by other services (API, event,
  message), a database schema or its data, authentication, permissions or sensitive
  data, a new dependency or a new piece of infrastructure. Many files can still be
  trivial, as in a rename.
- If it isn't trivial, say why, recommend a design first, even a short one, and
  wait: your human partner decides.
- They said that no design is needed: name the risk in one line and go on.
- They said that it is trivial, but it touches a contract or something else in the
  list: say which, once, and wait for their answer.
- In the header, **Spec** is `none`, followed by the request in a line or two and
  by what your human partner confirmed about it. Wherever this skill says "the
  spec", read that.
- The plan covers one PR. Its base branch is the repo's default branch.

## Scope Check

If the spec covers multiple independent subsystems, it should have been broken into sub-project specs during brainstorming. If it wasn't, suggest breaking this into separate plans — one per subsystem. Each plan should produce working, testable software on its own.

## File Structure

Before defining tasks, map out which files will be created or modified and what each one is responsible for. This is where decomposition decisions get locked in.

- Design units with clear boundaries and well-defined interfaces. Each file should have one clear responsibility.
- You reason best about code you can hold in context at once, and your edits are more reliable when files are focused. Prefer smaller, focused files over large ones that do too much.
- Files that change together should live together. Split by responsibility, not by technical layer.
- In existing codebases, follow established patterns. If the codebase uses large files, don't unilaterally restructure - but if a file you're modifying has grown unwieldy, including a split in the plan is reasonable.

This structure informs the task decomposition. Each task should produce self-contained changes that make sense independently.

## Task Right-Sizing

A task is the smallest unit that carries its own test cycle and is worth a
fresh reviewer's gate. When drawing task boundaries: fold setup,
configuration, scaffolding, and documentation steps into the task whose
deliverable needs them; split only where a reviewer could meaningfully
reject one task while approving its neighbor. Each task ends with an
independently testable deliverable.

## Step Granularity

**Each step is one action with a checkable result:**
- "Write the failing test" - step
- "Run it to make sure it fails" - step
- "Implement the minimal code to make the test pass" - step
- "Run the tests and make sure they pass" - step
- "Commit" - step

## Plan Document Header

**Every plan MUST start with this header:**

```markdown
# [Feature Name] Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Start with megapowers:start-plan. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** [One sentence describing what this builds]

**Architecture:** [2-3 sentences about approach]

**Tech Stack:** [Key technologies/libraries]

**Spec:** [path to the spec/design doc this plan implements — the plan
argues from the spec, so the spec travels with it; executors read both.
Without a design: `none`, then the request and what was confirmed about it]

**Design approved:** [yes, once your human partner has said so; leave this line out
without a design]

**Branch:** [branch of this PR]

**Base branch:** [branch of the PR below this one in the stack; without a
design, the repo's default branch]

## Global Constraints

- Commit messages in English, without attribution trailers.

[The spec's project-wide requirements — version floors, dependency limits,
naming and copy rules, platform requirements — one line each, with exact
values copied verbatim from the spec. Every task's requirements implicitly
include this section.]

## Review Focus

[The five input classes or failure modes the spec implies but no task's
tests exercise that are most likely to bite a person using this software
— one line each, naming the input or condition and the behavior a
reasonable person would expect, most likely first. The spec is a vision
document: it says what the software must do, not everything it will
meet, and its silence on an input is not permission for that input to
break the program. Write the list here, once, with the spec in front of
you. Then, for each line, add the test that pins it to the task that
owns the code, in that task's own step style.]

---
```

## Task Structure

````markdown
### Task N: [Component Name]

**Files:**
- Create: `exact/path/to/file.py`
- Modify: `exact/path/to/existing.py`
- Test: `tests/exact/path/to/test.py`

**Interfaces:**
- Consumes: [what this task uses from earlier tasks — exact signatures]
- Produces: [what later tasks rely on — exact function names, parameter
  and return types. A task's implementer sees only their own task; this
  block is how they learn the names and types neighboring tasks use.]

- [ ] **Step 1: Write the failing test**

```python
def test_specific_behavior():
    result = function(input)
    assert result == expected
```

- [ ] **Step 2: Run test to verify it fails**

Run: `pytest tests/path/test.py::test_name -v`
Expected: FAIL with "function not defined"

- [ ] **Step 3: Implement `function(input: InputType) -> ResultType` in `exact/path/to/file.py`**

One line on the approach when the signature and the test leave a choice
(which library call, which data structure); a code block only for an
algorithm they do not determine.

- [ ] **Step 4: Run test to verify it passes**

Run: `pytest tests/path/test.py::test_name -v`
Expected: PASS

- [ ] **Step 5: Commit**

```bash
git add tests/path/test.py src/path/file.py
git commit -m "add specific feature"
```
````

## What a Step Contains

A step is done when the implementer can write exactly one reasonable thing
from it. That is the whole requirement: unambiguous, not complete. Each kind
of step carries what makes it unambiguous and nothing more:

- **A test step:** the test's name and its assertions, as code, with the
  spec's exact values in them. Each test must fail when the behavior it names is
  missing or wrong. A test that only calls a method and asserts nothing proves
  nothing: assert the result, the new state or the published event. If the state
  seems unreadable, look for a public property or an effect before giving up, and
  if there is none, say so to your human partner.
- **A code step:** the exact signature (name, parameters, return type), the
  file it lives in, and the specific values the spec pins. The implementer
  writes the body. A body appears only for an algorithm the signature and
  tests do not determine, or for exact copy the spec fixes.
- **A verification step:** the command to run and the output that means it
  passed.
- **A reference to another task:** that task's Interfaces block says what
  to use; the plan does not repeat that task's code.

A plan is the set of decisions the implementer cannot make alone. A plan
longer than the code it describes has written the code instead. Lines that
decide nothing ("TBD", "handle edge cases", "add appropriate validation",
"write tests for the above", a type or function no task defines) are the
opposite failure, and the self-review catches both.

## Self-Review

After writing the complete plan, look at the spec with fresh eyes and check the plan against it. This is a checklist you run yourself — not a subagent dispatch.

**1. Spec coverage:** Skim each section/requirement in the spec. Can you point to a task that implements it? List any gaps.

**2. Test scan:** For each behavior, imagine the laziest wrong implementation: a method that does nothing, a state that never changes, an event never sent. At least one test must fail against it; if none does, add the missing assertion. Then compare every "Expected: FAIL" with today's code: a test that already passes today is fine as a guard, but the plan must say so.

**3. Step scan:** Every step must let the implementer write exactly one reasonable thing, and no step may carry more than that: a line that decides nothing is a gap, a function body the signature and tests already determine is a transcript. Fix both.

**4. Type consistency:** Do the types, method signatures, and property names you used in later tasks match what you defined in earlier tasks? A function called `clearLayers()` in Task 3 but `clearFullLayers()` in Task 7 is a bug.

**5. Review Focus:** For each input class or failure mode the spec implies, is there a task whose tests exercise it? The five uncovered ones most likely to bite a person go in the Review Focus section, and each line there gets its test added to the owning task. An empty section means you checked and found none, not that you skipped the check.

**6. Proportion:** Compare the plan's length to the spec's. A plan several times longer than the spec it implements is a transcript of the program, not a plan. If code blocks are most of the document, replace bodies with signatures, test names and assertions, and check that each step is still unambiguous.

If you find issues, fix them inline. No need to re-review — just fix and move on. If you find a spec requirement with no task, add the task.

## Handoff

After the self-review, give the plan's path and ask your human partner to read it.
Tell them the execution starts with `/start-plan <plan path>`, which asks them
for the mode and the open decisions.

Then stop. Your human partner starts the execution when they are ready.
