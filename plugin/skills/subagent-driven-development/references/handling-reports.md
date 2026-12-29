# Handling a Report That Isn't DONE

Part of megapowers:subagent-driven-development.

**DONE_WITH_CONCERNS:** The implementer completed the work but flagged doubts. Read the concerns before proceeding. If the concerns are about correctness or scope, settle them before review: with your human partner when they need a decision. If they're observations (e.g., "this file is getting large"), note them and proceed to review.

**NEEDS_CONTEXT:** The implementer needs information that wasn't provided. If the design, the plan or the ledger has it, provide it and re-dispatch. Otherwise ask your human partner.

**BLOCKED:** The implementer cannot complete the task. Assess the blocker:
1. If it's a context problem, provide more context and re-dispatch with the same model
2. If the task requires more reasoning, propose a more capable model to your human partner, then re-dispatch
3. If the task is too large, propose a split to your human partner
4. If the plan itself is wrong, propose a correction to your human partner, ledger the answer, and re-dispatch with it

**Never** ignore an escalation or force the same model to retry without changes. If the implementer said it's stuck, something needs to change.
