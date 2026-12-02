namespace OliveBranchBakes.Models;

public sealed class DalyOrderItem
{
    public string ProductId { get; set; } = "";
    public string ProductName { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPriceAtOrder { get; set; }
    public bool IsCookieOrMuffin { get; set; }
    public decimal LineTotal => UnitPriceAtOrder * Quantity;
}
