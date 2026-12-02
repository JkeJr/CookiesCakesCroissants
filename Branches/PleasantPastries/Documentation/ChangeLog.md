# Change Log

## Phase 3A — Models and Persistence

- Added core product, customer, admin, order, and order-item model properties.
- Added application settings for tax and pickup constraints.
- Added JSON persistence through `DataStore`.
- Added seed data for bakery products, sample customers, sample orders, and settings.
- Verified that seed records can be saved and reloaded.
- Added hand-calculated baseline pricing, promotion, capacity, and pickup-date test cases.

## Known Follow-Up Work

- Implement and test menu visibility for seasonal products.
- Implement cart calculations and the P1 promotion.
- Enforce O1 daily pie capacity.
- Implement pickup-date validation and checkout.
- Replace sample password placeholders before account authentication is implemented.
