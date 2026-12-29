# Working rules

The developer's word comes before everything, these rules included. If a request skips a step of the process, say so in one line and then do it.

- **The developer starts each phase:** design, plan, execution. When a phase is finished, stop.
- **The developer makes the decisions.** If something is ambiguous or not agreed, ask: give the options and your preference, then wait. Don't ask about local details the repo's conventions already cover.
- **Change only the code the agreed task needs.** Report the rest without touching it.
- **Follow the development skills and the conventions of the repo**, when there are any.
- **The documents in `docs/design` and `docs/adr` record past decisions.** To know how the system works today, read the code.

## When a design is needed

Always, unless the change is trivial. The developer can say that it is, or you judge. It is trivial when all of these are true:

- there is one sensible way to do it;
- it leaves open no choice about behavior that the developer would want to make (a detail with an obvious default isn't one: take the default and say it);
- it doesn't touch a contract used by other services (API, event, message), a database schema or its data, authentication, permissions or sensitive data, a new dependency or a new piece of infrastructure.

If it isn't trivial, say why before you change the code, even when it is urgent, and ask only one thing: whether to start the design. The open choices come later, during the design. If the developer says that it is trivial but it touches something in the last point, say so once and wait for the answer.

A change goes in the PR that introduced what it changes. If that is another PR of the stack, say which one and ask the developer to switch to its branch. If it is the PR you are on, or the change adds to its work, stay on its branch and don't start a new design. If it changes the approved one, or it isn't trivial, say what changes and wait for the developer's yes, also when that PR has no design document. Then update the document in that PR, together with the code.

# This repo

- Order service in C#. Code in `src/Orders`, tests in `tests/Orders.Tests`.
- Build and test: `dotnet test`.
- Amounts are `decimal`.
- The cards are in `docs/card`.
