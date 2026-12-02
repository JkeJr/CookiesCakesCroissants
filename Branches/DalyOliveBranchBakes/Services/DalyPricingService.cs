using OliveBranchBakes.Models;

namespace OliveBranchBakes.Services;

/// <summary>Variant 390: P1 Baker's dozen. Every 13th cookie or muffin unit is free.</summary>
public sealed class DalyPricingService
{
    public const decimal TaxRate = 0.085m;
    public decimal CalculateDiscount(IEnumerable<DalyOrderItem> items)
    {
        decimal discount = 0m;
        foreach (var item in items)
        {
            if (item.IsCookieOrMuffin || IsCookieOrMuffin(item.ProductName))
                discount += (item.Quantity / 13) * item.UnitPriceAtOrder;
        }
        return discount;
    }
    private static bool IsCookieOrMuffin(string name) =>
        name.Contains("cookie", StringComparison.OrdinalIgnoreCase) || name.Contains("muffin", StringComparison.OrdinalIgnoreCase);

    public void ApplyTotals(DalyOrder order)
    {
        order.Discount = CalculateDiscount(order.Items);
        var exactTax = (order.Subtotal - order.Discount + order.Fees) * TaxRate;
        var exactTotal = order.Subtotal - order.Discount + order.Fees + exactTax;
        order.Tax = decimal.Round(exactTax, 2, MidpointRounding.AwayFromZero);
        order.Total = decimal.Round(exactTotal, 2, MidpointRounding.AwayFromZero);
    }
}
