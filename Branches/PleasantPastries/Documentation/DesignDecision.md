# Design Decisions

## Decision 1 — Separate Models from Services

**Decision:** Keep data models in `Models` and persistence logic in `Services`.

**Reason:** This separates data representation from file handling and makes the code easier to maintain.

## Decision 2 — Use Decimal for Money

**Decision:** Use C# `decimal` for product prices, discounts, tax, and order totals.

**Reason:** Decimal arithmetic is appropriate for currency calculations and avoids common binary floating-point precision issues.

## Decision 3 — Store Data as JSON

**Decision:** Use JSON files for products, customers, orders, and application settings.

**Reason:** JSON is readable, easy to inspect, and suitable for this project's initial persistence requirements.

## Decision 4 — Preserve Saved Data

**Decision:** Create seed files only when the corresponding files do not already exist.

**Reason:** Re-running initialization should not overwrite existing saved records.

## Decision 5 — Use Unique Identifiers

**Decision:** Give products, customers, admins, orders, and order items GUID identifiers.

**Reason:** Identifiers allow records to reference one another without relying on display names.

## Decision 6 — Keep Hand-Calculated Tests

**Decision:** Document expected calculation results before implementing pricing logic.

**Reason:** Independent expected results provide a baseline for later verification.

## Decision 7 — Keep Business Rules Out of Form Events

**Decision:** Implement pricing, capacity, and scheduling rules in services rather than placing all logic in Windows Forms event handlers.

**Reason:** Business rules are easier to test and maintain when separated from the interface.

## Decision 8 — Avoid Plaintext Password Storage

**Decision:** Account authentication must use salted password hashes rather than plaintext passwords.

**Reason:** Passwords should not be stored in readable form.

## Decision 9 — Centralize Application Settings

**Decision:** Store tax and pickup constraints in `AppSettings`.

**Reason:** Centralized settings reduce duplicated constants and make rules easier to review.

## Decision 10 — Track Seasonal Availability Explicitly

**Decision:** Mark seasonal products and record their availability dates.

**Reason:** The menu needs enough information to distinguish seasonal products from regular products.

## Decision 11 — Record Order Details

**Decision:** Store order items, unit prices, quantities, and calculated totals with each order.

**Reason:** Orders need a record of what was purchased and the amounts calculated at checkout.

## Decision 12 — Document Student-Specific Rules

**Decision:** Record the P1 promotion, O1 pie capacity, seasonal product, and tax rate in the Variant Card.

**Reason:** The requirements must be visible during implementation and testing.
