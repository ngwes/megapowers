# Architecture Decision Record

One file per PR, only when the PR contains decisions that qualify:
`docs/adr/YYYY-MM-DD-<card>-<n>-<topic>.md`, in English. `<n>` is the number of the
PR in the stack. Without a card, leave out `<card>` here and the Card line below.

## What qualifies

A decision your human partner made or approved for this PR, in the design, in the
plan or during the work, that shapes the architecture or the design of the
system. All three must be true:

- there was a real alternative;
- it constrains future work, or undoing it later is expensive;
- someone reading the code in a year would ask why.

Typical: a new dependency or storage, a contract and how it evolves, a boundary
between services or modules, who owns some data, how failures are handled
across a boundary, a pattern the rest of the code should follow.

Not an ADR: names, rounding and boundary values, business rules taken from the
card, tests, fixes from a review, tidying up, execution mode and models. These
go in the PR description, if anywhere.

When in doubt, leave it out. Most small PRs have none: then write no file. Never
record a choice you made on your own as if it had been decided: ask about it.

Each decision is recorded once, in the PR that puts it into effect. For the PR of
the design document, that means only decisions no later PR of the stack implements.
Check the ADRs already in the branches below this one before writing.

## Format

Check every statement about behavior against the code of this branch, above all
the consequences: a wrong ADR is worse than none.

Keep it under a page. The design document holds the full reasoning: link it.

```markdown
# <Topic>

- Date: YYYY-MM-DD
- Card: <card>
- Design: [<title>](../design/<file>.md)

## <The decision, as a statement: "Discount codes live in SQLite">

**Context:** the problem and the constraints, in two or three sentences.

**Decision:** what was chosen.

**Alternatives:** each one, and why it was not chosen.

**Consequences:** what becomes easier, what becomes harder, what to watch.
```

Repeat the second-level section for each decision of the PR.

ADRs are history. Never edit one from an earlier PR: when a decision changes,
write a new one that says which it replaces and links it. If the review of this
PR changes the decision, correct the ADR in this same PR.
