using OliveBranchBakes.Models;

namespace OliveBranchBakes.Services;

public sealed class OrderService
{
    private readonly OrderRepository _repository;
    private readonly PricingService _pricing;
    private readonly SchedulingService _scheduling;
    public OrderService(OrderRepository repository, PricingService? pricing = null, SchedulingService? scheduling = null)
    { _repository = repository; _pricing = pricing ?? new PricingService(); _scheduling = scheduling ?? new SchedulingService(); }

    public Order PlaceOrder(string? customerId, string customerName, string customerEmail, string customerPhone,
        DateTime pickupAt, string notes, IEnumerable<(BakeryProduct Product, int Quantity)> cart, bool signedIn, DateTime? now = null)
    {
        var orderedAt = now ?? DateTime.Now;
        var selections = cart.ToList();
        if (selections.Count == 0) throw new ArgumentException("Your cart is empty. Add at least one item before placing an order.");
        var lines = new List<OrderItem>();
        foreach (var (product, quantity) in selections)
        {
            if (!product.IsActive || !product.IsInSeason(DateOnly.FromDateTime(pickupAt))) throw new ArgumentException($"{product.Name} is not available for that pickup date.");
            if (quantity < 1) throw new ArgumentException("Each item quantity must be at least one.");
            lines.Add(new OrderItem { ProductId = product.Id, ProductName = product.Name, Quantity = quantity, UnitPriceAtOrder = product.Price, IsCookieOrMuffin = product.IsCookieOrMuffin || product.Category.Equals("Cookies", StringComparison.OrdinalIgnoreCase) || product.Category.Equals("Muffins", StringComparison.OrdinalIgnoreCase) });
        }
        var quantityCheck = _scheduling.ValidateQuantities(lines, signedIn);
        if (!quantityCheck.IsValid) throw new ArgumentException(quantityCheck.Message);
        var pickupCheck = _scheduling.ValidatePickup(orderedAt, pickupAt);
        if (!pickupCheck.IsValid) throw new ArgumentException(pickupCheck.Message);
        var order = new Order { CustomerId = customerId, CustomerName = customerName.Trim(), CustomerEmail = customerEmail.Trim(), CustomerPhone = customerPhone.Trim(), OrderedAt = orderedAt, PickupAt = pickupAt, Notes = notes.Trim(), Items = lines, Status = OrderStatus.Received };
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
    public List<Order> GetCustomerHistory(string customerId) => _repository.LoadOrders().Where(o => o.CustomerId == customerId).OrderByDescending(o => o.OrderedAt).ToList();
}
