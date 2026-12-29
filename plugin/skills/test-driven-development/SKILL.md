---
name: test-driven-development
description: Use when the developer asks to do a card, or to implement, add, change or fix something in the code, before anything else, and for each task while a plan is running. To run a plan use start-plan first, for a bug use systematic-debugging first
---

# Test-Driven Development (TDD)

## Overview

Write the test first. Watch it fail. Write minimal code to pass.

**Core principle:** If you didn't watch the test fail, you don't know if it tests the right thing.

**Violating the letter of the rules is violating the spirit of the rules.**

## When to Use

**Always:**
- New features
- Bug fixes
- Refactoring
- Behavior changes

**Exceptions (ask your human partner):**
- Throwaway prototypes
- Generated code
- Configuration files

Thinking "skip TDD just this once"? Stop. That's rationalization.

## Before the First Test

Do this when your human partner asks for a change directly. Skip it while you carry
out an agreed plan or a change they already agreed to.

First run `git status --porcelain`. If it lists changes that aren't yours, show them
and ask what to do before you touch anything.

Then find the case. If you can't tell which one it is, ask.

| What they ask for | Case |
|---|---|
| Something that adds to the work of the current branch, or corrects it. Not on the default branch, and not on a PR already merged (`gh pr view`) | A |
| The next PR of a design already approved | B |
| Anything else | C |

### Case A: the PR you are on

- Stay on this branch: no new branch, and no question about it.
- The design document already covers it, or it is trivial: write it, test first.
- It changes the approved design, or it isn't trivial: say what changes, ask what is
  still open, and wait for their yes. Then update the design document in this PR,
  together with the code. If this PR has no document, ask whether they want one: it
  goes in this PR too.
- The branch holds only a design document: no code goes here. Before the design is
  approved, change the document. After, it is case B.

### Case B: the next PR of an approved design

- There is no plan. If they said to skip it, say so in a line and go on. Otherwise ask
  whether to write it first.
- Take the type and the card from the design branch, without asking. Create the branch
  on top of the stack with `gh stack add <branch>`. If you aren't on the topmost branch
  (`gh stack view`), ask them to switch to it first.
- The design document is the spec. Before the first test, compare it with the code and
  look for behavior that it leaves open, such as who may cancel an order or what happens
  to the ones already shipped. If you find any, ask in one message, with the option you
  prefer, and end your turn. Don't choose and ask afterwards.

### Case C: new work

- **Every change needs a design document, unless it is trivial.** If it isn't, write
  no code: say why in a line or two, ask whether to start the design, and end your
  turn. Never start it on your own: don't load megapowers:brainstorming and don't ask
  design questions until they say yes.
- **Never work on `main`.** If they named a branch that doesn't exist, create it without
  asking. If they named none, ask which type it is: the types listed in the repo's
  instructions (`AGENTS.md`, `CLAUDE.md`) if there is a list, otherwise `feature`,
  `bugfix` or `hotfix`. The name is yours, short and in English.
- Create the branch from the default one with `gh stack init <branch>`. If you are on
  the branch of other work, or they named a branch that exists, ask them to switch
  first.

If `gh stack` is missing, say so and ask.

### What counts as trivial

All of these are true:

- there is one sensible way to do it;
- it leaves open no choice about behavior that your human partner would want to
  make. A detail with an obvious default isn't one: take the default and say it;
- it doesn't touch a contract used by other services (API, event, message), a
  database schema or its data, authentication, permissions or sensitive data, a new
  dependency or a new piece of infrastructure.

An optional text field on an internal class is trivial. So is renaming a class
everywhere. Renaming a field of an event isn't. Don't look for reasons to ask: a
doubt the request doesn't raise, such as a maximum length nobody mentioned, doesn't
make a change less trivial.

Your human partner can also say that it is trivial, or that they don't want a
document: then go on. If it touches something in the last point, tell them which,
once, and wait for their answer.

## The Iron Law

```
NO PRODUCTION CODE WITHOUT A FAILING TEST FIRST
```

Write code before the test? Delete it. Start over.

**No exceptions:**
- Don't keep it as "reference"
- Don't "adapt" it while writing tests
- Don't look at it
- Delete means delete

Implement fresh from tests. Period.

## Red-Green-Refactor

The cycle: write a failing test, check that it fails for the right reason, write the minimal code, check that everything passes, clean up while it stays green. Then the next test.

### RED - Write Failing Test

Write one minimal test showing what should happen.

<Good>
```typescript
test('retries failed operations 3 times', async () => {
  let attempts = 0;
  const operation = () => {
    attempts++;
    if (attempts < 3) throw new Error('fail');
    return 'success';
  };

  const result = await retryOperation(operation);

  expect(result).toBe('success');
  expect(attempts).toBe(3);
});
```
Clear name, tests real behavior, one thing
</Good>

<Bad>
```typescript
test('retry works', async () => {
  const mock = jest.fn()
    .mockRejectedValueOnce(new Error())
    .mockRejectedValueOnce(new Error())
    .mockResolvedValueOnce('success');
  await retryOperation(mock);
  expect(mock).toHaveBeenCalledTimes(3);
});
```
Vague name, tests mock not code
</Bad>

**Requirements:**
- One behavior
- Clear name
- Real code (no mocks unless unavoidable)

### Verify RED - Watch It Fail

**MANDATORY. Never skip.**

```bash
npm test path/to/test.test.ts
```

Confirm:
- Test fails (not errors)
- Failure message is expected
- Fails because feature missing (not typos)

**Test passes?** You're testing existing behavior. Fix test.

**Test errors?** Fix error, re-run until it fails correctly.

### GREEN - Minimal Code

Write simplest code to pass the test.

<Good>
```typescript
async function retryOperation<T>(fn: () => Promise<T>): Promise<T> {
  for (let i = 0; i < 3; i++) {
    try {
      return await fn();
    } catch (e) {
      if (i === 2) throw e;
    }
  }
  throw new Error('unreachable');
}
```
Just enough to pass
</Good>

<Bad>
```typescript
async function retryOperation<T>(
  fn: () => Promise<T>,
  options?: {
    maxRetries?: number;
    backoff?: 'linear' | 'exponential';
    onRetry?: (attempt: number) => void;
  }
): Promise<T> {
  // YAGNI
}
```
Over-engineered
</Bad>

Don't add features, refactor other code, or "improve" beyond the test.

### Verify GREEN - Watch It Pass

**MANDATORY.**

```bash
npm test path/to/test.test.ts
```

Confirm:
- Test passes
- Other tests still pass
- Output pristine (no errors, warnings)

**Test fails?** Fix code, not test.

**Other tests fail?** Fix now.

**"Other tests" means the project's suite, not just your file.** A
green run of the test you wrote is not a green suite. Before you call
the change done, run the project's test command (bare `pytest`,
`npm test`, `cargo test` — whatever the repo uses) even when your task
named only one test file. A scope statement in your task bounds the
deliverable, not your verification. Any failure that run shows —
including one you didn't cause — goes in your report by name; a red
test you watched scroll past and didn't mention is a report falsified
by omission.

### REFACTOR - Clean Up

After green only:
- Remove duplication
- Improve names
- Extract helpers

Keep tests green. Don't add behavior.

### Repeat

Next failing test for next feature.

## Good Tests

| Quality | Good | Bad |
|---------|------|-----|
| **Minimal** | One thing. "and" in name? Split it. | `test('validates email and domain and whitespace')` |
| **Clear** | Name describes behavior | `test('test1')` |
| **Shows intent** | Demonstrates desired API | Obscures what code should do |

When writing or changing any test, read [writing-good-tests.md](writing-good-tests.md) for the rules that keep tests honest:
- Name the production change that would make the test fail — before writing it
- Assert on real behavior, never on mock behavior
- Keep test-only code in test utilities, out of production classes
- Understand a dependency's side effects before mocking it

## Common Rationalizations

| Excuse | Reality |
|--------|---------|
| "Too simple to test" | Simple code breaks. Test takes 30 seconds. |
| "I'll test after" | Tests written after pass immediately — which proves nothing. They may test the wrong thing, test the implementation instead of the behavior, or miss the edge case you forgot. You never watched it fail, so you never proved it can catch the bug. Test-first forces that failure. |
| "Tests after achieve same goals (spirit not ritual)" | Tests-after answer "what does this do?"; tests-first answer "what should this do?" Tests written after are biased by the code you already wrote — you verify the cases you remembered, not the ones you'd have discovered. Coverage without proof the tests work. |
| "Already manually tested" | Manual testing is ad-hoc: no record of what you covered, no way to re-run it when the code changes, easy to forget cases under pressure. "Worked when I tried it" ≠ comprehensive. Automated tests run the same way every time. |
| "Deleting X hours is wasteful" | Sunk cost fallacy — that time is already spent either way. The real choice: rewrite with TDD (high confidence) vs. keep it and bolt tests on after (low confidence, likely bugs). Keeping code you can't trust is the waste. |
| "Keep as reference, write tests first" | You'll adapt it. That's testing after. Delete means delete. |
| "Need to explore first" | Fine. Throw away exploration, start with TDD. |
| "Test hard = design unclear" | Listen to test. Hard to test = hard to use. |
| "TDD will slow me down" | TDD IS the pragmatic path: catches bugs before commit, prevents regressions, lets you refactor without fear. "Pragmatic" shortcuts mean debugging in production — slower, not faster. |
| "Manual test faster" | Manual doesn't prove edge cases. You'll re-test every change. |
| "Existing code has no tests" | You're improving it. Add tests for existing code. |

## Red Flags - STOP and Start Over

- Code before test
- Test after implementation
- Test passes immediately
- Can't explain why test failed
- Tests added "later"
- Rationalizing "just this once"
- "I already manually tested it"
- "Tests after achieve the same purpose"
- "It's about spirit not ritual"
- "Keep as reference" or "adapt existing code"
- "Already spent X hours, deleting is wasteful"
- "TDD is dogmatic, I'm being pragmatic"
- "This is different because..."

**All of these mean: Delete code. Start over with TDD.**

## Example: Bug Fix

**Bug:** Empty email accepted

**RED**
```typescript
test('rejects empty email', async () => {
  const result = await submitForm({ email: '' });
  expect(result.error).toBe('Email required');
});
```

**Verify RED**
```bash
$ npm test
FAIL: expected 'Email required', got undefined
```

**GREEN**
```typescript
function submitForm(data: FormData) {
  if (!data.email?.trim()) {
    return { error: 'Email required' };
  }
  // ...
}
```

**Verify GREEN**
```bash
$ npm test
PASS
```

**REFACTOR**
Extract validation for multiple fields if needed.

## Verification Checklist

Before marking work complete:

- [ ] Every new function/method has a test
- [ ] Watched each test fail before implementing
- [ ] Each test failed for expected reason (feature missing, not typo)
- [ ] Wrote minimal code to pass each test
- [ ] All tests pass
- [ ] Output pristine (no errors, warnings)
- [ ] Tests use real code (mocks only if unavoidable)
- [ ] Edge cases and errors covered

Can't check all boxes? You skipped TDD. Start over.

## After the Last Test

For a change asked for directly, the work isn't finished when the tests pass:

1. Commit on its branch, with a message in English and no attribution trailer.
2. Use megapowers:requesting-code-review to offer a review.
3. Use megapowers:finishing-a-development-branch to ask how to publish it.

## When Stuck

| Problem | Solution |
|---------|----------|
| Don't know how to test | Write wished-for API. Write assertion first. Ask your human partner. |
| Test too complicated | Design too complicated. Simplify interface. |
| Must mock everything | Code too coupled. Use dependency injection. |
| Test setup huge | Extract helpers. Still complex? Simplify design. |

## Debugging Integration

Bug found? Write failing test reproducing it. Follow TDD cycle. Test proves fix and prevents regression.

Never fix bugs without a test.

## Final Rule

```
Production code → test exists and failed first
Otherwise → not TDD
```

No exceptions without your human partner's permission.
