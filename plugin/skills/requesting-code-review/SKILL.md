---
name: requesting-code-review
description: Only when the developer has started megapowers in this session, with /megapowers, with one of its commands or by name. Then use it when a design document or a finished implementation is ready and they should choose whether to have it reviewed (none, light or full), or when they ask for a review
---

# Requesting a Review

**Is megapowers active?** Only if your human partner started it in this session, with
`/megapowers`, with one of its commands or by name, or if an agent that is using it
dispatched you. If not, stop reading here: don't apply this skill, and do what they asked
the way they asked, within the rules of the repo.

There are two review points: the design document, before its PR is opened,
and the finished implementation, before its PR is published. Both are
optional. Your human partner chooses; you recommend.

## 1. Offer the review

First write at most five lines: what is ready, the test result if it is code,
and anything left open that matters for the choice. Then ask with
the harness's question tool (`AskUserQuestion`,
`ask_user`) if there is one, otherwise at the end of the message.
Make it a real tool call. Never write the tool's name or its JSON in the
message: your human partner would see text, not a question.

- **Level**: the three below, the one you recommend first, with a one-line
  reason.
- **Reviewer model**: picked from the models available in this harness, the one
  you recommend first. It is ignored if the level is none.

Ask only about the review here: publishing comes afterwards, with its own
question. Then wait for the answer.

- **None.** Always a valid choice. Accept it without arguing.
- **Light.** One fresh-context reviewer.
- **Full.** Several fresh-context reviewers, each on one aspect only. Name
  the aspects you propose; your human partner can change them.

Recommend **full** when the change touches a contract used by other
services, data or schema, permissions or sensitive data, or several
services. Recommend **light** otherwise. Recommend a mid-tier model for a
contained change and a more capable one when judgment or risk is high.

If your human partner already chose level and models, don't ask again.

## 2. Dispatch the reviewers

| Reviewing | Template | Default aspects for full |
|---|---|---|
| Design document | [design-reviewer.md](design-reviewer.md) | completeness against the card or the acceptance criteria; soundness of the approach; impact on other services |
| Implementation | [code-reviewer.md](code-reviewer.md) | adherence to design and plan; edge cases; security; simplicity and repo conventions |

- Always pass the chosen model explicitly: an omitted model inherits the
  session's.
- Give each reviewer only what it needs, never your session history.
- For an implementation, use the template as it is, its acceptance criteria part
  included, and give the path of the document that lists them. In a full review
  they belong to the reviewer of adherence to design and plan.
- For full, dispatch the reviewers in parallel. Add to each prompt:
  "Review only this aspect: <aspect>. Other reviewers cover the rest."
- For an implementation, the base is the **base branch named in the plan**,
  not `main`: `git merge-base <base-branch> <head>`. Otherwise the reviewer
  also sees the PRs below this one in the stack. The head is the branch your human
  partner named, otherwise the current one. You don't have to be on it.
- **No plan or no design**, as for a simple change or a branch written by hand:
  the base is the one your human partner names, otherwise the branch below in the
  stack (`gh stack view`), otherwise the repo's default branch. Ask for the
  acceptance criteria in the same question about level and model; if there are
  none, write "none given" in the prompt. Never work them out from the code.
- Reviewers are read-only.
- No subagent tool? Say so, and offer to do the review yourself as a
  separate pass, noting that it is weaker.

## 3. Report the findings

Merge duplicates and present one list, most severe first: where, what is
wrong, why it matters, and the fix you suggest. Say which ones you think are
wrong and why.

If a finding contains more than one problem, split it: each problem is its own
entry, with its own fix or its own question.

For an implementation, add the findings the task reviews left as "deferred" in the
ledger, unless your human partner already accepted them or they are fixed by now.
They go in the same list and in the same question, marked as coming from a task
review. If the level chosen is none and there are deferred findings, still ask
this one question about them. None of them reaches the PR description as "left
open" without your human partner having chosen to leave it.

Then ask which ones to fix, with the question tool if there is one (multiple
choice; group them if they don't fit). Fix only those. A chosen finding that needs
a decision gets its own question, with the options and the one you recommend.
Before going on, go through the chosen entries one by one: each is either fixed or
answered. Say which are not; never report one as fixed when part of it is open.
If the reviewed branch isn't the current one, stop before you fix anything and ask your
human partner to switch to it: don't switch yourself. For code, write the failing test first where there is
behavior to test, and run the full suite at the end.
Don't start another review unless your human partner asks for one.
