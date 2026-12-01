using System;
using System.Collections.Generic;
using System.Text;

namespace OliveBranchBakes.Models
{
    public class Product
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsSeasonal { get; set; } = false;

        public DateTime? AvailableFrom { get; set; }

        public DateTime? AvailableUntil { get; set; }
    }
}
