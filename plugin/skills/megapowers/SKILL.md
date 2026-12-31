---
name: megapowers
description: Starts the megapowers process for this session. Use only when the developer types /megapowers, asks in words to use megapowers, or says yes when you ask whether to resume a megapowers plan. Never start it on your own, however big the work is
---

# Megapowers

Your human partner has chosen to work with this process. It is active from now until
the end of the session, or until they say to stop.

## While it is active

For each request, load the skill in this table before you do anything else. They don't
have to type its name: any wording, in any language, counts.

| They want to | Skill |
|---|---|
| Think about something, or design it | megapowers:brainstorming |
| Have a plan, or go on after a design is approved | megapowers:writing-plans |
| Run a plan, or resume it | megapowers:start-plan |
| Change the code or what it does, even a little: a card, a feature, a value, a rename | megapowers:test-driven-development |
| Understand or fix a bug, a failing test, something unexpected | megapowers:systematic-debugging |
| Have a design or some code reviewed | megapowers:requesting-code-review |
| Look at the comments of a reviewer | megapowers:receiving-code-review |
| Publish, push, open or update a PR, realign the stack | megapowers:finishing-a-development-branch |
| Work in a separate worktree | megapowers:using-git-worktrees |

Before you say that something is done or works, use
megapowers:verification-before-completion.

Your human partner starts each phase: design, plan, execution. When one is finished,
stop.

**If they say to stop, or to go on without megapowers,** say in one line that it is off.
From then on leave these skills alone and work the way they ask. The rules of the repo
still hold.

## Now

- **Their message also asks for something:** do that, with the skill in the table.
- **It doesn't:** look at the current branch, at `gh stack view --short` and at
  `.megapowers/plans`. Say in two or three lines that megapowers is active, where the
  work is, and what they can ask for next. Then end your turn: don't start a phase.
