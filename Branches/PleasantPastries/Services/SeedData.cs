
using OliveBranchBakes.Models;

namespace OliveBranchBakes.Services
{
    public static class SeedData
    {
        public static List<Product> CreateProducts()
        {
            DateTime now = DateTime.Today;

            return new List<Product>
            {
                new() { Name = "Sourdough Loaf", Category = "Bread", Description = "Classic artisan sourdough.", Price = 7.50m },
                new() { Name = "Whole Wheat Bread", Category = "Bread", Description = "Hearty whole wheat loaf.", Price = 6.50m },
                new() { Name = "French Baguette", Category = "Bread", Description = "Crisp crust and soft center.", Price = 4.50m },
                new() { Name = "Dinner Rolls", Category = "Bread", Description = "Soft rolls for the table.", Price = 5.00m },
                new() { Name = "Chocolate Chip Cookie", Category = "Cookies", Description = "Cookie with chocolate chips.", Price = 2.25m },
                new() { Name = "Oatmeal Raisin Cookie", Category = "Cookies", Description = "Oats, raisins, and warm spices.", Price = 2.00m },
                new() { Name = "Sugar Cookie", Category = "Cookies", Description = "Classic buttery sugar cookie.", Price = 1.75m },
                new() { Name = "Peanut Butter Cookie", Category = "Cookies", Description = "Rich peanut butter cookie.", Price = 2.00m },
                new() { Name = "Blueberry Muffin", Category = "Muffins", Description = "Muffin with blueberries.", Price = 3.00m },
                new() { Name = "Banana Nut Muffin", Category = "Muffins", Description = "Banana muffin with nuts.", Price = 3.25m },
                new() { Name = "Lemon Poppy Seed Muffin", Category = "Muffins", Description = "Bright lemon flavor.", Price = 3.00m },
                new() { Name = "Cinnamon Roll", Category = "Pastries", Description = "Cinnamon pastry with icing.", Price = 3.75m },
                new() { Name = "Butter Croissant", Category = "Pastries", Description = "Flaky, buttery croissant.", Price = 3.50m },
                new() { Name = "Apple Pie", Category = "Pies", Description = "Traditional apple pie.", Price = 22.00m },
                new()
                {
                  Name = "Sweet Potato Pie",
                  Category = "Pies",
                  Description = "Seasonal sweet potato pie.",
                  Price = 21.00m,
                  IsSeasonal = true,
                  AvailableFrom = new DateTime(now.Year, 11, 1),
                  AvailableUntil = new DateTime(now.Year, 12, 31)
                },
                new() { Name = "Custom Decorated Cake", Category = "Cakes", Description = "Cake with custom decoration.", Price = 45.00m },
                new() { Name = "Honey Butter Jar", Category = "Spreads", Description = "Sweet honey butter spread.", Price = 5.00m }
            };
        }

        public static List<Customer> CreateCustomers()
        {
            return new List<Customer>
            {
                new() { FirstName = "Taylor", LastName = "Sample", Email = "taylor.sample@example.com", PasswordHash = "DEMO_HASH_NOT_FOR_LOGIN", PasswordSalt = "DEMO_SALT_NOT_FOR_LOGIN" },
                new() { FirstName = "Morgan", LastName = "Sample", Email = "morgan.sample@example.com", PasswordHash = "DEMO_HASH_NOT_FOR_LOGIN", PasswordSalt = "DEMO_SALT_NOT_FOR_LOGIN" },
                new() { FirstName = "Jordan", LastName = "Sample", Email = "jordan.sample@example.com", PasswordHash = "DEMO_HASH_NOT_FOR_LOGIN", PasswordSalt = "DEMO_SALT_NOT_FOR_LOGIN" }
            };
        }

        public static List<Order> CreateOrders(List<Product> products, List<Customer> customers)
        {
            Product sourdough = products.First(p => p.Name == "Sourdough Loaf");
            Product cookie = products.First(p => p.Name == "Chocolate Chip Cookie");
            Product muffin = products.First(p => p.Name == "Blueberry Muffin");
            Product pie = products.First(p => p.Name == "Apple Pie");

            var orders = new List<Order>();

            for (int i = 0; i < 8; i++)
            {
                Customer customer = customers[i % customers.Count];
                DateTime pickup = DateTime.Today.AddDays(3 + (i % 3)).AddHours(12);

                var items = new List<OrderItem>
                {
                    new() { ProductId = sourdough.Id, ProductName = sourdough.Name, UnitPrice = sourdough.Price, Quantity = 1 + (i % 2) },
                    new() { ProductId = cookie.Id, ProductName = cookie.Name, UnitPrice = cookie.Price, Quantity = 2 + (i % 3) }
                };

                if (i % 2 == 0)
                {
                    items.Add(new OrderItem
                    {
                        ProductId = muffin.Id,
                        ProductName = muffin.Name,
                        UnitPrice = muffin.Price,
                        Quantity = 1
                    });
                }

                if (i % 3 == 0)
                {
                    items.Add(new OrderItem
                    {
                        ProductId = pie.Id,
                        ProductName = pie.Name,
                        UnitPrice = pie.Price,
                        Quantity = 1
                    });
                }

                decimal subtotal = items.Sum(item => item.UnitPrice * item.Quantity);
                decimal tax = Math.Round(subtotal * 0.085m, 2, MidpointRounding.AwayFromZero);

                orders.Add(new Order
                {
                    CustomerId = customer.Id,
                    CustomerName = $"{customer.FirstName} {customer.LastName}",
                    CustomerEmail = customer.Email,
                    CreatedAt = DateTime.UtcNow,
                    PickupDateTime = pickup,
                    Status = "Received",
                    Items = items,
                    Subtotal = subtotal,
                    DiscountTotal = 0m,
                    Fees = 0m,
                    Tax = tax,
                    Total = subtotal + tax
                });
            }

            return orders;
        }

        public static AppSettings CreateSettings()
        {
            return new AppSettings
            {
                TaxRate = 0.10m,
                MaxPiesPerPickupDate = 12,
                MaxPickupDaysAhead = 30,
                MinimumPickupHoursAhead = 24,
                StoreName = "Olive Branch Bakes"
            };
        }
    }
}
