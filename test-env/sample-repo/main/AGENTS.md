# Working rules

The developer's word comes before everything, these rules included. If a request skips a step of the process, say so in one line and then do it.

- **The developer starts each phase:** design, plan, execution. When a phase is finished, stop.
- **The developer makes the decisions.** If something is ambiguous or not agreed, ask: give the options and your preference, then wait. Don't ask about local details the repo's conventions already cover.
- **Change only the code the agreed task needs.** Report the rest without touching it.
- **Follow the development skills and the conventions of the repo**, when there are any.
- **The documents in `docs/design` and `docs/adr` record past decisions.** To know how the system works today, read the code.

## When a design is needed

The developer judges. But if a card treated as simple touches one of these, stop and say so before you change the code, even when it is urgent:

- a contract used by other services (API, event, message);
- a database schema or its data;
- authentication, permissions or sensitive data;
- a new dependency or a new piece of infrastructure.

For a trivial change a few lines of document are enough.

# This repo

- Order service in C#. Code in `src/Orders`, tests in `tests/Orders.Tests`.
- Build and test: `dotnet test`.
- Amounts are `decimal`.
- The cards are in `docs/card`.
