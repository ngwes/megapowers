# ORD-2: Free shipping

**Card:** `docs/card/ORD-2.md`

**Why:** raise the average value of the orders.

**Acceptance criteria**

- From €50 up, shipping is free.
- Below €50, shipping costs €6.90, as it does today.

**Goal:** orders of €50 or more don't pay for shipping.

**Non-goals:** different thresholds per customer or country, express shipping.

**Constraints:** the `OrderCreated` event keeps its structure.

## Approaches

1. **A rule inside `OrderCalculator`.** Simple, with one threshold in a constant. *Chosen.*
2. **A separate class for the shipping rules.** More flexible, but today there is only one rule.

## Diagrams

Today:

```mermaid
flowchart LR
  S[OrderService] --> C["OrderCalculator<br/>shipping is always 6.90"]
  S -- OrderCreated --> O[billing, warehouse]
```

After the stack:

```mermaid
flowchart LR
  S[OrderService] --> C["CHANGED, PR 2: OrderCalculator<br/>shipping is free from 50"]
  S -- OrderCreated --> O[billing, warehouse]
```

## Stack of PRs

Planned when this design was written. It is not updated if the split changes.

1. This document.
2. Free shipping threshold in `OrderCalculator`, with its tests.
