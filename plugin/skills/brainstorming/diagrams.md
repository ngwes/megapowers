# Diagrams in the Design Document

The reader approves the approach from these diagrams, before any code exists.
They must show how things work today and what the stack will change.

## Which ones

| View | When | Shows |
|---|---|---|
| Repo | always | the parts of this repo the change touches, and what they talk to |
| Application | the feature changes more than one repo | the services involved and the contracts between them: calls, events, shared data |

For each view, the application one included, draw two diagrams, **Today** and **After the stack**, with the same
layout and the same names, so they can be compared at a glance. Add a sequence
diagram, today and after, only when the order of the steps changes and the
boxes don't show it. A small change needs only the repo view, with a few boxes.

With several repos, put the application view in the document of every repo, so
each approver sees the whole. Keep it identical everywhere, except for the
highlighted repo. Contracts are still defined only in the document of the
service that exposes them: here, name and link them.

## Rules

- Draw what you read in the code, not what you assume. For a service whose code
  you can't read, ask your human partner, and mark what nobody confirmed with
  `(not verified)`.
- Draw each service or class once per diagram. Work in another repo is not a PR of
  this stack: label it `CHANGED, <repo> PR <n>`, or `CHANGED, outside this stack`
  when its PRs aren't known.
- Only the parts involved, about 12 boxes at most. Split a bigger diagram.
- Use the real names of classes, services, endpoints and events.
- In "After the stack", start the label of everything that changes with `NEW`,
  `CHANGED` or `REMOVED` and the PR that does it: `NEW, PR 2`. Keep removed
  parts visible. Colours only repeat what the label says.
- Each PR of the stack that changes the structure appears in the diagram. One
  that doesn't is named in a line below it.
- Below each pair, two or three sentences: what changes and what stays the same.
- Mermaid in the Markdown file: GitHub draws it in the PR. Put every label in
  double quotes, `<br/>` for a new line, and don't use `end` as an identifier.

## Example

### Repo: today

```mermaid
flowchart LR
  client["Order caller"] --> service["OrderService"]
  service --> calculator["OrderCalculator"]
  service -- "OrderCreated" --> bus[["Event bus"]]
```

### Repo: after the stack

```mermaid
flowchart LR
  client["Order caller"] --> service["CHANGED, PR 3<br/>OrderService<br/>rejects expired codes"]
  service --> calculator["CHANGED, PR 2 and 3<br/>OrderCalculator<br/>applies the discount"]
  service --> store["NEW, PR 3<br/>DiscountCodeStore"]
  store --> db[("NEW, PR 4<br/>DiscountCodes table")]
  service -- "OrderCreated (unchanged)" --> bus[["Event bus"]]

  classDef added fill:#d4edda,stroke:#1e7e34,color:#000
  classDef changed fill:#fff3cd,stroke:#b8860b,color:#000
  classDef removed fill:#f8d7da,stroke:#b02a37,color:#000,stroke-dasharray:5 5
  class store,db added
  class service,calculator changed
```

### Application: today

```mermaid
flowchart LR
  subgraph orders["orders repo (this document)"]
    ordersApi["Orders service"]
  end
  subgraph billing["billing repo"]
    billingApi["Billing service"]
  end
  ordersApi -- "OrderCreated" --> billingApi
```

### Application: after the stack

```mermaid
flowchart LR
  subgraph orders["orders repo (this document)"]
    ordersApi["CHANGED, PR 3<br/>Orders service"]
  end
  subgraph billing["billing repo"]
    billingApi["CHANGED, billing PR 2<br/>Billing service"]
  end
  ordersApi -- "CHANGED, PR 3<br/>OrderCreated + discount" --> billingApi

  classDef changed fill:#fff3cd,stroke:#b8860b,color:#000
  class ordersApi,billingApi changed
```
