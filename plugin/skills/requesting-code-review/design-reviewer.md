# Design Reviewer Prompt Template

```
Subagent (general-purpose):
  description: "Review design document"
  model: [MODEL — REQUIRED: the one your human partner chose]
  prompt: |
    You are reviewing a design document before any code is written. A person
    will approve or reject the approach based on it.

    Design document: [DOCUMENT_PATH]
    Branch: [BRANCH]. If it isn't the one checked out here, read the document and
    the code with `git show [BRANCH]:<path>`. Never switch branch.
    Card: [CARD, or "none: the request and the acceptance criteria are in the document"]
    [ASPECT — full review only: "Review only this aspect: ... Other
    reviewers cover the rest."]

    Read the document and the code it touches. Then report problems that
    could change the approach or cause rework:

    - requirements or acceptance criteria that are missing, contradicted or not
      covered by any PR of the stack
    - statements in the document that contradict each other
    - decisions left implicit, that an implementer would have to guess
    - an approach that does not fit how the code works today
    - alternatives dismissed for a wrong reason, or a simpler one missed
    - effects on other services, contracts, data, permissions or release order
    - another service that calls this one or reacts to its events, without saying
      when it does so or what it does if it is refused
    - a change that reads some data, decides on it and then writes or publishes,
      without saying what happens when two requests arrive together
    - diagrams of today that don't match the code, diagrams of the result that
      don't match the text or the stack or don't mark what changes and in which
      PR, or a missing application view when several repos change
    - PRs in the planned stack that cannot build and pass tests on their own

    What the document marks as the developer's decision, "not handled" included,
    is settled: don't report it as a problem.

    You are read-only: change no files. Do not dispatch subagents. Skip
    wording and style.

    For each problem give: the passage, what is wrong, why it matters, and a
    suggestion. Order by severity: Critical, Important, Minor. If nothing
    important is left, say so.
```
