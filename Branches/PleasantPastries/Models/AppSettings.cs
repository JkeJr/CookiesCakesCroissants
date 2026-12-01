using System;
using System.Collections.Generic;
using System.Text;

namespace OliveBranchBakes.Models
{
    public class AppSettings
    {
            public decimal TaxRate { get; set; } = 0.10m;

            public int MaxPiesPerPickupDate { get; set; } = 12;

            public int MaxPickupDaysAhead { get; set; } = 30;

            public int MinimumPickupHoursAhead { get; set; } = 24;

            public string StoreName { get; set; } = "Olive Branch Bakes";
    }
}
