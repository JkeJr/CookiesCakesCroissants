# Developer Journal

## Session 1 — Core Models and Test Planning

I reviewed the core data needed for Olive Branch Bakes. I added properties to the product, customer, admin, order, and order-item models. I used decimal values for prices and totals to support accurate monetary calculations. I also documented hand-calculated pricing baselines before implementing the pricing rules.

## Session 2 — JSON Persistence and Seed Data

I added application settings for tax and pickup constraints. I implemented a JSON data store and created seed data for menu products, sample customers, and sample orders. I ran the application to verify that 17 products, 3 customers, 8 orders, and the tax setting could be saved and loaded. I also expanded the test table and started documenting the student-specific requirements.

## Reflection

The save-and-reload check helped me confirm that the application can preserve structured data between runs. Separating the data storage code from the Windows Forms interface gives the project a clearer structure for future development. My next priority is to implement and test the seasonal menu rules, cart calculations, and order restrictions.
