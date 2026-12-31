# Instructions to add to your repos

Megapowers is a choice of each developer: whoever doesn't start it works in their own way, with another tool or by hand. What must be the same for everybody is the **result**: a PR with the design, then the code in stacked PRs. The block below says it to every agent that opens the repo, whether megapowers is active or not.

Copy it into the `AGENTS.md` of the repo. If your version of Claude Code reads only `CLAUDE.md`, create that file with one line: `@AGENTS.md`. Add your own section at the end: how to build and test, code conventions, where the cards are. If your repo uses other types of branch, change them in the block: the skills offer the types they find there. If its default branch isn't called `main`, change that name too.

Also add `.megapowers/` to the repo's `.gitignore`: it holds the agent's plans and working notes, which must not end up in a PR. The agent already hides the folder from git by itself, so this line is a safety net in case it forgets.

If you use superpowers too, read [Using it together with superpowers](../README.md#using-it-together-with-superpowers).

An agent follows these lines, a person can forget them. The last check is the reviewer's: no code without its design below.

```markdown
# Working rules

The developer's word comes before everything, these rules included. If a request skips one of them, say so in one line and then do it.

## How work reaches `main`

These rules hold for everybody, whatever tool or process they use, and also when the code is written by hand.

1. **The first PR contains only the design**, unless the change is trivial. It is one document, `docs/design/YYYY-MM-DD-<topic>-design.md`, and it can be short. It says at least:
   - what is asked, with the acceptance criteria the developer confirmed;
   - the approach chosen, the alternatives and why;
   - the contracts, data, permissions and dependencies that change, and who uses them;
   - the PRs that will follow.
2. **The code goes in the next PRs, stacked on the design:** the branch of each PR starts from the branch of the PR below it, and its base on GitHub is that branch. Use `gh stack`: `gh stack init <design branch>`, then `gh stack add <next branch>` for each PR, and `gh stack submit` to publish them. Each PR is small enough to read, and builds and passes its tests without the ones above.
3. **The developer says when to go on from the design to the code.** After that the design PR isn't touched: if the design changes, the document changes in the PR that needs it.
4. **A change goes in the PR of the stack that introduced what it changes.** New work starts from an up-to-date `main`.
5. **The developer merges the whole stack together**, when every PR is approved. Never merge on your own.

A change is **trivial**, and goes in a single PR without a design, when all of these are true. The developer can say that it is, or you judge.

- there is one sensible way to do it;
- it leaves open no choice about behavior that the developer would want to make (a detail with an obvious default isn't one: take the default and say it);
- it doesn't touch a contract used by other services (API, event, message), a database schema or its data, authentication, permissions or sensitive data, a new dependency or a new piece of infrastructure.

If you are asked for code that isn't trivial and there is no design yet, change nothing, even when it is urgent. Say why in a line or two and ask only one thing: whether you write the design now or the developer prepares it. If the developer says that the change is trivial but it touches something in the last point, say so once and wait for the answer.

The documents in `docs/design` and `docs/adr` record past decisions: don't update the ones of merged work. To know how the system works today, read the code.

## Names and language

- **Documents, branch names, commits, PR titles and descriptions are in English**, even if you talk with the developer in another language. Commits and PRs carry no automatic attribution.
- **Branches are named `<type>/<card>-<name>`**, for example `feature/CARD-1-discount-storage`. Without a card, `<type>/<name>`: don't invent a code. The developer chooses the type (`feature`, `bugfix` or `hotfix`): ask if they didn't say it. The name is yours. Never commit on `main`.

## Megapowers is a choice

The megapowers skills may be installed on this machine. Use them only if the developer started them in this session, with `/megapowers`, with one of its commands or by name, or if an agent that is using them dispatched you. Otherwise work the way the developer asks, and don't add its steps: no plan file, no choice of mode, no offer of a review.

If the developer asks to go on with the work of a branch and `.megapowers/plans` has a plan with the name of that branch, ask once whether to resume it with megapowers.
```
