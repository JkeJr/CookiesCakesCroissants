using System;
using System.Collections.Generic;
using System.Text;

namespace OliveBranchBakes.Models
{
    public class OrderItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public decimal UnitPrice { get; set; }

        public int Quantity { get; set; }

        public decimal DiscountAmount { get; set; }

        public decimal LineTotal => (UnitPrice * Quantity) - DiscountAmount;
    }
}
