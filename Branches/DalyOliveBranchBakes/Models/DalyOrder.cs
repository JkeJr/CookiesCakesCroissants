namespace OliveBranchBakes.Models;

public enum OrderStatus { Received, Baking, Ready, PickedUp, Cancelled }

public sealed class DalyOrder
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string ConfirmationNumber { get; set; } = "";
    public string? CustomerId { get; set; }
    public string CustomerName { get; set; } = "";
    public string CustomerEmail { get; set; } = "";
    public string CustomerPhone { get; set; } = "";
    public DateTime OrderedAt { get; set; } = DateTime.Now;
    public DateTime PickupAt { get; set; }
    public string Notes { get; set; } = "";
    public OrderStatus Status { get; set; } = OrderStatus.Received;
    public List<DalyOrderItem> Items { get; set; } = new();
    public decimal Subtotal => Items.Sum(x => x.LineTotal);
    public decimal Discount { get; set; }
    public decimal Fees { get; set; }
    public decimal Tax { get; set; }
    public decimal Total { get; set; }
}
