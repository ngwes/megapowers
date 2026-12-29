# The Pre-flight Scan

Part of megapowers:subagent-driven-development. Run it once, before
dispatching Task 1.

Before dispatching Task 1, scan the plan once for conflicts, writing down
what you checked as you check it:

- tasks that contradict each other or the plan's Global Constraints
- cases the spec and the plan both leave open: two rules that interact with no
  stated order, a value whose meaning can be read two ways
- anything the plan explicitly mandates that the review rubric treats as a
  defect (a test that asserts nothing, verbatim duplication of a logic block)

The scan's output is a table, not a verdict. One row for every pair of tasks
that share a file or an interface: the two tasks, what one produces against
what the other consumes, and what you found. One row for every task: whether
its own text agrees with itself — the tests it specifies against the code it
specifies, the files it creates against the files it later touches. "The scan
is clean" without those rows is not a scan you ran.

Write the table to the ledger. Bring every conflict and open case to your
human partner before Task 1, with the options and the one you prefer, and
record the answers. Leave out what the start-plan answers already settle. If
nothing is left, dispatch Task 1 without asking. The review loop remains the net for conflicts that only emerge from
implementation.
