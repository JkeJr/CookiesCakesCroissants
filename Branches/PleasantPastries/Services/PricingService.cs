using System;
using OliveBranchBakes.Models;

namespace OliveBranchBakes.Services
{
    public class PricingService
    {
        public decimal CalculateP1Discount(Product product, int quantity)
        {
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product));
            }

            if (quantity < 0)
            {
                throw new ArgumentException(
                    "Quantity cannot be negative.");
            }

            // Only cookies and muffins qualify.
            bool qualifies =
                product.Category.Equals(
                    "Cookies",
                    StringComparison.OrdinalIgnoreCase)
                ||
                product.Category.Equals(
                    "Muffins",
                    StringComparison.OrdinalIgnoreCase);

            if (!qualifies || quantity < 13)
            {
                return 0m;
            }

            // Every 13th unit is free.
            int freeItems = quantity / 13;

            return freeItems * product.Price;
        }
    }
}
