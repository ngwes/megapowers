# Final Review and Finish

Part of megapowers:subagent-driven-development. Every task in the plan is
complete.

Before building the review package, finish the plan's own closing sections.
The last task's brief ends at the first plan-level heading after that task
(`task-brief` names it on stderr when it stops), so nothing from that heading
to the end of the plan was in any task brief. Read those sections in the plan
and run every check they name, comparing each `Expected:` line (dispatching a
fix subagent if a check fails) before starting the final review. Notes the
author wrote about writing or handing off the plan (self-review, execution
handoff) are not steps.

Then use megapowers:requesting-code-review to offer the review of the
implementation: none, light or full, with the models you recommend. Your
human partner chooses. Give the reviewers the plan and spec paths, the plan's
Review Focus section if it has one, and the ledger's `Decision:`, accepted
and deferred lines. The base is the base branch named in the plan:
`bash scripts/review-package PLAN_FILE "$(git merge-base <base-branch> HEAD)" HEAD`,
run by its absolute path, writes the diff to one file for them to read.

Your human partner picks which findings to fix, among those of this review and the
deferred ones in the ledger, all in one question. Dispatch ONE fix subagent
with all of them, not one per finding, then run the full suite.

### Finish

Use megapowers:finishing-a-development-branch. Its summary takes from the ledger
the `Decision:` lines, the findings left unfixed, and the problems noticed
outside the task. It also writes the ADR, when there is something to record.

Leave this plan's workspace where it is: it is ignored by git and holds the
decisions and the review reports. Never delete it on your own.
