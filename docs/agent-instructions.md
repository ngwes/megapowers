# Instructions to add to your repos

Megapowers works without this file. These lines cover what happens **outside** the skills, for example when a developer asks for a change directly without starting a design.

Copy the block below into the `AGENTS.md` of the repo. If your version of Claude Code reads only `CLAUDE.md`, create that file with one line: `@AGENTS.md`. Add your own section at the end: how to build and test, code conventions, where the cards are. If your repo uses other types of branch, change them in the block: the skills offer the types they find there.

Also add `.megapowers/` to the repo's `.gitignore`: it holds the agent's plans and working notes, which must not end up in a PR. The agent already hides the folder from git by itself, so this line is a safety net in case it forgets.

If somebody in the team uses superpowers, turn it off in this repo with a `.claude/settings.json` file: see [Using it together with superpowers](../README.md#using-it-together-with-superpowers).

```markdown
# Working rules

The developer's word comes before everything, these rules included. If a request skips a step of the process, say so in one line and then do it.

- **The developer starts each phase:** design, plan, execution. When a phase is finished, stop.
- **The developer makes the decisions.** If something is ambiguous or not agreed, ask: give the options and your preference, then wait. Don't ask about local details the repo's conventions already cover.
- **Change only the code the agreed task needs.** Report the rest without touching it.
- **Follow the development skills and the conventions of the repo**, when there are any.
- **Documents, branch names, commits, PR titles and descriptions are in English**, even if you talk with the developer in another language. Commits and PRs carry no automatic attribution.
- **Branches are named `<type>/<card>-<name>`**, for example `feature/CARD-1-discount-storage`. Without a card, `<type>/<name>`: don't invent a code. The developer chooses the type (`feature`, `bugfix` or `hotfix`): ask before you start. The name is yours. Never commit on `main`: create the branch before the first change.
- **If the acceptance criteria are missing, ask for them** before you write the design. Only the ones the developer confirms count.
- **Plans are not committed.** They live in `.megapowers/plans`, ignored by git.
- **The documents in `docs/design` and `docs/adr` record past decisions.** After approval the design branch is not touched: if the design changes, the document changes in the PR in progress. To know how the system works today, read the code.

## When a design is needed

The developer judges. But if a card treated as simple touches one of these, stop and say so before you change the code, even when it is urgent:

- a contract used by other services (API, event, message);
- a database schema or its data;
- authentication, permissions or sensitive data;
- a new dependency or a new piece of infrastructure.

For a trivial change a few lines of document are enough.
```
