
using OliveBranchBakes.Models;
using OliveBranchBakes.Services;

namespace OliveBranchBakes.Forms;

public sealed class DalyAdministratorConsoleForm : DalyBakeryForm
{
    private readonly DataGridView _grid = new()
    {
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        Height = 250,
        Width = 700,
        RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false
    };

    private readonly ComboBox _status = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Width = 620
    };

    public DalyAdministratorConsoleForm()
        : base("Administrator console", "View customer orders and manage bakery pickups.")
    {
        Heading("Customer Orders", 18, Olive);

        _grid.Columns.Add("Confirmation", "Order Number");
        _grid.Columns.Add("Customer", "Customer");
        _grid.Columns.Add("Pickup", "Pickup Date");
        _grid.Columns.Add("Total", "Total");
        _grid.Columns.Add("Status", "Status");

        Body.Controls.Add(_grid);

        ActionButton("View selected order details", ViewOrder);

        Heading("Update Order Status", 18, Olive);

        _status.DataSource = Enum.GetValues(typeof(OrderStatus));
        Field("New order status", _status);

        ActionButton("Save Status", UpdateStatus);
        ActionButton("Refresh Orders", RefreshOrders, true);

        RefreshOrders();
        Back();
    }

    private void RefreshOrders()
    {
        _grid.Rows.Clear();

        var orders = DalyAppServices.Repository.LoadOrders()
            .OrderByDescending(o => o.OrderedAt)
            .ToList();

        foreach (var order in orders)
        {
            int row = _grid.Rows.Add(
                order.ConfirmationNumber,
                order.CustomerName,
                order.PickupAt.ToString("g"),
                order.Total.ToString("C"),
                order.Status
            );

            _grid.Rows[row].Tag = order;
        }
    }

    private DalyOrder? GetSelectedOrder()
    {
        return _grid.CurrentRow?.Tag as DalyOrder;
    }

    private void ViewOrder()
    {
        var order = GetSelectedOrder();

        if (order == null)
        {
            MessageBox.Show(this, "Please select an order first.");
            return;
        }

        string items = string.Join(
            Environment.NewLine,
            order.Items.Select(item =>
                $"{item.ProductName} x{item.Quantity} - {item.LineTotal:C}")
        );

        MessageBox.Show(
            this,
            $"Order: {order.ConfirmationNumber}\n" +
            $"Customer: {order.CustomerName}\n" +
            $"Email: {order.CustomerEmail}\n" +
            $"Phone: {order.CustomerPhone}\n" +
            $"Ordered: {order.OrderedAt:g}\n" +
            $"Pickup: {order.PickupAt:g}\n\n" +
            $"Items:\n{items}\n\n" +
            $"Notes / Allergies: {order.Notes}\n" +
            $"Subtotal: {order.Subtotal:C}\n" +
            $"Discount: {order.Discount:C}\n" +
            $"Fees: {order.Fees:C}\n" +
            $"Tax: {order.Tax:C}\n" +
            $"Total: {order.Total:C}\n" +
            $"Status: {order.Status}",
            "Order Details"
        );
    }

    private void UpdateStatus()
    {
        var selectedOrder = GetSelectedOrder();

        if (selectedOrder == null)
        {
            MessageBox.Show(this, "Please select an order first.");
            return;
        }

        var orders = DalyAppServices.Repository.LoadOrders();

        var order = orders.FirstOrDefault(o => o.Id == selectedOrder.Id);

        if (order == null)
        {
            MessageBox.Show(this, "Order could not be found.");
            return;
        }

        order.Status = (OrderStatus)_status.SelectedItem!;

        DalyAppServices.Repository.SaveOrders(orders);

        MessageBox.Show(this, "Order status updated successfully.");

        RefreshOrders();
    }
}
