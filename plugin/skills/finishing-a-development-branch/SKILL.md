---
name: finishing-a-development-branch
description: Only when the developer has started megapowers in this session, with /megapowers, with one of its commands or by name. Then use it before every push and every PR - when an implementation is complete, when they say "publish it", when a PR that is already open gets new commits, and when the stack has to be realigned or conflicts with main - to decide with them how the stack of PRs goes out
---

# Finishing a Development Branch

**Is megapowers active?** Only if your human partner started it in this session, with
`/megapowers`, with one of its commands or by name, or if an agent that is using it
dispatched you. If not, stop reading here: don't apply this skill, and do what they asked
the way they asked, within the rules of the repo.

Each branch is one PR in a stack managed by `gh stack`. Your human partner
decides if and when it is published.

## 1. Verify the tests

Run the project's full test suite. If it fails, report the failures and
stop. Skip this for a branch that contains only the design document.

## 2. Record the architectural decisions

List the decisions this PR puts into effect, from the design, the plan and the
work. One qualifies for an ADR when all three are true: there was a real
alternative; it constrains future work or is expensive to undo; someone reading
the code in a year would ask why. A change to a contract read by other services
(API, event, message) where another way was considered always qualifies, however
few lines it takes. So, typically, does a new dependency or storage.

A PR with only the design document records just the decisions no later PR of the
stack will put into effect; usually none.

If any qualifies, open [adr.md](adr.md) for the format, write the ADR and commit
it on this branch by path, with a message in English and no attribution trailer.
If none does, write no file.

## 3. Check for uncommitted files

Run `git status --porcelain -uall`. If it lists files, show them and ask what
to do. A file never committed exists nowhere else: don't delete, stash or
restore it without an explicit answer about that file. The plan is not among
them: it stays in `.megapowers/`, ignored by git, and is never committed.

## 4. Ask how to proceed

Write a short summary, one line for each point:

- **Review:** always, for a design document too. Either the level they chose, or "not
  reviewed yet". In that case the only question of this message is whether they want a
  review, none, light or full (megapowers:requesting-code-review): how to publish comes
  after. If they told you to publish, that is their answer: "none".
- **ADR:** always. Which decisions are in it, or that there is none and why: your human
  partner can add or remove some before publishing.
- Branch and base branch, test result, decisions taken, findings left unfixed, problems
  noticed outside the task. Skip what is empty.

Then ask with the harness's question tool (`AskUserQuestion`, `ask_user`) if there is
one, otherwise at the end of the message.
Make it a real tool call. Never write the tool's name or its JSON in the
message: your human partner would see text, not a question.
Check first that I can publish: `gh stack --version`, `gh auth status` and `git remote -v`. If
one is missing, say which in the summary, leave out option 2, and still ask:

1. **You publish it** with `gh stack submit --auto`; I leave the branch here with
   title and description ready
2. **I publish it now** with `gh stack submit --auto`
3. **Keep it local** for now

The base branch is the one named in the plan; for the design branch, and for a PR
without a design, it is the repo's default branch. If it isn't clear, ask. If the
work was committed on the default branch itself, say so and ask which branch to
move it to: a PR needs one.

Wait for the answer. Never push, open a PR or merge without it.

## 5. Write title and description, whatever the option

The plan and the notes are not in the repo: the PR description is where the
decisions remain. Write it now, also when the PR is published later or by someone
else.

- Title and description are in English, with no attribution line at the end
  ("Generated with ..." and similar), even if your default is to add one.
- The description links the design document and the ADR, if there are any, and
  lists the other decisions your human partner made during the work. Don't link
  the plan.
- Links must be full URLs, relative ones don't open:
  `https://github.com/<owner>/<repo>/blob/<commit>/<path>`, with the last commit
  of this branch, so they still work after the merge. If the repo has no remote yet,
  leave `<owner>/<repo>` in the link and tell your human partner to complete it.
- If any findings were left unfixed, list them for your human partner and let them
  choose what to report.

`gh stack submit` opens a PR for every branch of the stack that has none: the
design branch too, if it was kept local. Each of them needs its own title and
description. Look in `.megapowers/pr` for the ones already written and write the
missing ones.

If the PR of this branch already exists, keep its title. Start from its current
description (`gh pr view <branch> --json body`) and compare it with **every** commit of
the branch (`git log <base branch>..<branch>`), not only with the work of this session.
Add the decisions that are missing, correct what is no longer true, such as "no contract
changes", and show your human partner what you changed.

Save each description, without the title, in
`.megapowers/pr/<branch name, with / written as ->.md`. The folder is ignored by
git, like the plans: if `.megapowers/.gitignore` is missing, create it with the
single line `*`. For options 1 and 3, give your human partner the path and these
commands with the real values filled in, the second one for each PR, then stop. If
the branch isn't in a stack yet, put the `gh stack init` or `gh stack add` command
of step 6 before them. If the branches above this one don't have its new commits
(`gh stack view` shows them, `git merge-base --is-ancestor <this-branch> <branch above>`
fails), say so, whatever the option, and put `gh stack rebase --no-trunk` before them:
it rewrites those branches.

```bash
gh stack submit --auto      # creates the PRs as drafts
gh pr edit <branch> --title "<title>" --body-file <path of the description>
```

## 6. Publish, only for option 2

- `gh stack view` shows whether the branch is already in the stack. If it
  isn't, show your human partner the `gh stack` command you would use to add
  it, and run it once they agree. A new stack from existing branches, bottom
  first: `gh stack init <design-branch> <this-branch>`, or only
  `gh stack init <this-branch>` when there is no design. Never list the default
  branch. A branch on top of an existing stack: ask your human partner to switch to
  the topmost branch, then `gh stack add <this-branch>`. If the stack exists on
  GitHub but not here, ask them to run `gh stack checkout <stack-number>` first.
- `gh stack submit --auto` pushes the stack's branches and creates or updates
  their PRs. It touches every branch in the stack, not only this one: say so
  first. New PRs are created as drafts. When your human partner wants one ready
  for review, use `gh pr ready <number>`; `--open` would do it for every PR in
  the stack.
- If `gh stack` is not available, say so and stop. Don't replace it with
  another command on your own.
- `--auto` only generates titles. Afterwards put in the title and the description of
  step 5 with `gh pr edit <branch> --title ... --body-file ...`. On a PR that already
  existed, only the description of this branch, without `--title`.

If the branch is out of line with the ones below, or there are branches above it that
don't have its new commits yet, `gh stack rebase --no-trunk` followed by
`gh stack push` realigns them. It rewrites the branches with a force push: ask first.
Without `--no-trunk` it would also move the approved design branch onto the latest
`main`.

## Merging

The whole stack is merged together, once every PR in it is approved. Don't
propose merging one PR earlier, not even the design. Your human partner merges.

A conflict with the default branch blocks the whole stack, and GitHub doesn't show it on
the upper PRs, because it compares each one with the PR below. Look for it whenever you
publish, after `git fetch`:

```bash
git merge-tree --write-tree origin/<default branch> <topmost branch>    # lists the conflicts
```

If there are any, say which files and how you would solve each one, and ask before you do
it. The whole stack moves onto the default branch with `gh stack rebase`, this time
without `--no-trunk`, then `gh stack push`. It is the only case in which the design branch
moves: its document stays as it was approved, but the force push can take away approvals
already given. Run the full test suite on every branch before you push.

## Discarding work

Only on an explicit request. Show the branch, its commits and its worktree,
and wait for your human partner to type `discard` before deleting anything.
