using OliveBranchBakes.Models;

namespace OliveBranchBakes.Services;

public sealed class DalyOrderService
{
    private readonly DalyOrderRepository _repository;
    private readonly DalyPricingService _pricing;
    private readonly DalySchedulingService _scheduling;
    public DalyOrderService(DalyOrderRepository repository, DalyPricingService? pricing = null, DalySchedulingService? scheduling = null)
    { _repository = repository; _pricing = pricing ?? new DalyPricingService(); _scheduling = scheduling ?? new DalySchedulingService(); }

    public DalyOrder PlaceOrder(string? customerId, string customerName, string customerEmail, string customerPhone,
        DateTime pickupAt, string notes, IEnumerable<(DalyBakeryProduct Product, int Quantity)> cart, bool signedIn, DateTime? now = null)
    {
        var orderedAt = now ?? DateTime.Now;
        var selections = cart.ToList();
        if (selections.Count == 0) throw new ArgumentException("Your cart is empty. Add at least one item before placing an order.");
        var lines = new List<DalyOrderItem>();
        foreach (var (product, quantity) in selections)
        {
            if (!product.IsActive || !product.IsInSeason(DateOnly.FromDateTime(pickupAt))) throw new ArgumentException($"{product.Name} is not available for that pickup date.");
            if (quantity < 1) throw new ArgumentException("Each item quantity must be at least one.");
            lines.Add(new DalyOrderItem { ProductId = product.Id, ProductName = product.Name, Quantity = quantity, UnitPriceAtOrder = product.Price, IsCookieOrMuffin = product.IsCookieOrMuffin || product.Category.Equals("Cookies", StringComparison.OrdinalIgnoreCase) || product.Category.Equals("Muffins", StringComparison.OrdinalIgnoreCase) });
        }
        var quantityCheck = _scheduling.ValidateQuantities(lines, signedIn);
        if (!quantityCheck.IsValid) throw new ArgumentException(quantityCheck.Message);
        var pickupCheck = _scheduling.ValidatePickup(orderedAt, pickupAt);
        if (!pickupCheck.IsValid) throw new ArgumentException(pickupCheck.Message);
        var order = new DalyOrder { CustomerId = customerId, CustomerName = customerName.Trim(), CustomerEmail = customerEmail.Trim(), CustomerPhone = customerPhone.Trim(), OrderedAt = orderedAt, PickupAt = pickupAt, Notes = notes.Trim(), Items = lines, Status = OrderStatus.Received };
        _pricing.ApplyTotals(order);

        var orders = _repository.LoadOrders();

        var confirmationPrefix = $"OBB-{orderedAt:yyMMdd}-";

        var nextSequence = orders
            .Where(o => o.ConfirmationNumber.StartsWith(
                confirmationPrefix, StringComparison.OrdinalIgnoreCase))
            .Select(o => o.ConfirmationNumber[confirmationPrefix.Length..])
            .Select(s => int.TryParse(s, out var number) ? number : 0)
            .DefaultIfEmpty(0)
            .Max() + 1;

        order.ConfirmationNumber = $"{confirmationPrefix}{nextSequence:000}";

        orders.Add(order);
        _repository.SaveOrders(orders);

        return order;
    }
    public List<DalyOrder> GetCustomerHistory(string customerId) => _repository.LoadOrders().Where(o => o.CustomerId == customerId).OrderByDescending(o => o.OrderedAt).ToList();
}
