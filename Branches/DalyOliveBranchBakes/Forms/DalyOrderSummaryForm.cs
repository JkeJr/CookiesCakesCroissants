using OliveBranchBakes.Models;
using OliveBranchBakes.Services;
namespace OliveBranchBakes.Forms;
public sealed class DalyOrderSummaryForm : DalyBakeryForm
{
    private readonly List<(DalyBakeryProduct Product,int Quantity)> _cart; private readonly string _name,_email,_phone,_notes; private readonly DateTime _pickup;
    public DalyOrderSummaryForm(List<(DalyBakeryProduct Product, int Quantity)> cart, string name, string email, string phone, DateTime pickup, string notes) : base("Order summary", "Review your order before placing it.")
    {
        _cart = cart; _name = name; _email = email; _phone = phone; _pickup = pickup; _notes = notes;
        var items = cart.Select(x => new DalyOrderItem { ProductId = x.Product.Id, ProductName = x.Product.Name, Quantity = x.Quantity, UnitPriceAtOrder = x.Product.Price, IsCookieOrMuffin = x.Product.IsCookieOrMuffin || x.Product.Category is "Cookies" or "Muffins" }).ToList();
        var subtotal = items.Sum(x => x.LineTotal); var discount = DalyAppServices.Pricing.CalculateDiscount(items); var taxable = subtotal - discount; var tax = decimal.Round(taxable * .085m, 2, MidpointRounding.AwayFromZero);
        Heading("Order details", 18, Olive); Note($"Customer: {name}\nEmail: {email}\nPickup: {pickup:dddd, MMMM d, yyyy h:mm tt}\nNotes / allergies: {(string.IsNullOrWhiteSpace(notes) ? "None supplied" : notes)}");
        foreach (var x in items) Note($"{x.Quantity} × {x.ProductName} at {x.UnitPriceAtOrder:C} = {x.LineTotal:C}");
        Note($"Subtotal: {subtotal:C}\nBaker's dozen discount: -{discount:C}\nFees: $0.00\nTax (8.5%): {tax:C}\nTOTAL: {taxable + tax:C}", Olive);
        ActionButton("Place order", PlaceOrder); Back();
    }
    private void PlaceOrder()
    {
        try { var order=DalyAppServices.Orders.PlaceOrder(DalyAppServices.SignedInCustomer?.Id,_name,_email,_phone,_pickup,_notes,_cart,DalyAppServices.SignedInCustomer is not null);MessageBox.Show(this,$"Thank you! Your order has been saved.\nConfirmation: {order.ConfirmationNumber}\nStatus: {order.Status}\nTotal: {order.Total:C}","Order confirmed",MessageBoxButtons.OK,MessageBoxIcon.Information);Close(); }
        catch(ArgumentException ex){MessageBox.Show(this,ex.Message,"Please check your order",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
        catch(Exception ex){MessageBox.Show(this,"The order could not be saved. Please try again. Details: "+ex.Message,"Save error",MessageBoxButtons.OK,MessageBoxIcon.Error);}
    }
}
