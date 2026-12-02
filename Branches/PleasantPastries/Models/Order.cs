using System;
using System.Collections.Generic;
using System.Text;

namespace OliveBranchBakes.Models
{
    public class Order
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid? CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string CustomerEmail { get; set; } = string.Empty;

        public string CustomerPhone { get; set; } = string.Empty;

        public string AllergyInformation { get; set; } = string.Empty;

        public string FulfillmentMethod { get; set; } = "Pickup";

        public string DeliveryAddress { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime PickupDateTime { get; set; }

        public string Status { get; set; } = "Received";

        public List<OrderItem> Items { get; set; } = new();

        public decimal Subtotal { get; set; }

        public decimal DiscountTotal { get; set; }

        public decimal Fees { get; set; }

        public decimal Tax { get; set; }

        public decimal Total { get; set; }
    }
}
