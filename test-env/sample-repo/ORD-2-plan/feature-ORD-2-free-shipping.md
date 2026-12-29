# ORD-2 PR 2: Free Shipping Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Start with megapowers:start-plan. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Orders of €50 or more don't pay for shipping.

**Architecture:** The rule lives in `OrderCalculator`, with the threshold in a constant.

**Tech Stack:** C#, .NET, xUnit

**Spec:** `docs/design/2026-12-22-free-shipping-design.md`

**Branch:** `feature/ORD-2-free-shipping`

**Base branch:** `feature/ORD-2-free-shipping-design`

## Global Constraints

- Commit messages in English, without attribution trailers.
- The `OrderCreated` event keeps its structure.
- Below the threshold, shipping costs €6.90.

---

### Task 1: Shipping cost

**Files:**
- Modify: `src/Orders/OrderCalculator.cs`
- Test: `tests/Orders.Tests/OrderCalculatorTests.cs`

**Interfaces:**
- Produces: `public const decimal FreeShippingThreshold = 50m`, `public decimal Shipping(Order order)`

- [ ] **Step 1: Write the failing tests** for `Shipping`: an order of €49.98 → 6.90; an order of €50 → 0; an order of €80 → 0.
- [ ] **Step 2: Run** `dotnet test`. Expected: compile error, `Shipping` does not exist.
- [ ] **Step 3: Implement** `Shipping(Order order)`: it returns 0 if the order reaches the threshold, otherwise `ShippingCost`.
- [ ] **Step 4: Run** `dotnet test`. Expected: PASS.
- [ ] **Step 5: Commit** `Add the shipping cost with a free shipping threshold`

### Task 2: Total with free shipping

**Files:**
- Modify: `src/Orders/OrderCalculator.cs`
- Test: `tests/Orders.Tests/OrderCalculatorTests.cs`

**Interfaces:**
- Consumes: `Shipping(Order order)` from Task 1

- [ ] **Step 1: Write the failing test:** `Total` of an €80 order without a discount → 80.
- [ ] **Step 2: Run** `dotnet test`. Expected: FAIL, 86.90 instead of 80.
- [ ] **Step 3: Use** `Shipping(order)` in `Total` instead of `ShippingCost`.
- [ ] **Step 4: Run** `dotnet test`. Expected: PASS.
- [ ] **Step 5: Commit** `Apply free shipping to the order total`
