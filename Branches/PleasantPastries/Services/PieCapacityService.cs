using System;
using System.Collections.Generic;
using System.Linq;
using OliveBranchBakes.Models;

namespace OliveBranchBakes.Services
{
    public class PieCapacityService
    {
        public int GetPiesOrderedForDate(
            IEnumerable<Order> orders,
            IEnumerable<Product> products,
            DateTime pickupDate)
        {
            // Find all pie products.
            List<Guid> pieProductIds = products
                .Where(p => p.Category.Equals(
                    "Pies",
                    StringComparison.OrdinalIgnoreCase))
                .Select(p => p.Id)
                .ToList();

            // Count pies from orders scheduled for this date.
            return orders
                .Where(o => o.PickupDateTime.Date == pickupDate.Date)
                .Where(o => !o.Status.Equals(
                    "Cancelled",
                    StringComparison.OrdinalIgnoreCase))
                .SelectMany(o => o.Items)
                .Where(item => pieProductIds.Contains(item.ProductId))
                .Sum(item => item.Quantity);
        }

        public int GetRemainingPieCapacity(
            IEnumerable<Order> orders,
            IEnumerable<Product> products,
            DateTime pickupDate,
            int maximumCapacity = 12)
        {
            int piesOrdered = GetPiesOrderedForDate(
                orders, products, pickupDate);

            return Math.Max(0, maximumCapacity - piesOrdered);
        }

        public bool CanAcceptPieOrder(
            IEnumerable<Order> orders,
            IEnumerable<Product> products,
            DateTime pickupDate,
            int requestedPies,
            int maximumCapacity = 12)
        {
            if (requestedPies <= 0)
            {
                return false;
            }

            int remainingCapacity = GetRemainingPieCapacity(
                orders, products, pickupDate, maximumCapacity);

            return requestedPies <= remainingCapacity;
        }
    }
}
