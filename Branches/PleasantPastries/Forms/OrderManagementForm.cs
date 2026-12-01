using System;
using System.Collections.Generic;
using System.Windows.Forms;
using OliveBranchBakes.Models;
using OliveBranchBakes.Services;

namespace OliveBranchBakes.Forms
{
    public partial class OrderManagementForm : Form
    {
        private List<Order> _orders = new List<Order>();
        private readonly DataGridView _ordersGrid = new DataGridView();
        private readonly ComboBox _statusComboBox = new ComboBox();
        private readonly Button _updateStatusButton = new Button();
        private readonly Button _viewDetailsButton = new Button();
        private readonly Button _refreshOrdersButton = new Button();
        private readonly Button _backButton = new Button();

        public OrderManagementForm()
        {
            InitializeComponent();

            Text = "Order Management";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new System.Drawing.Size(900, 600);

            LoadOrders();
            InitializeOrdersGrid();
            DisplayOrders();
        }

        private void LoadOrders()
        {
            DataStore dataStore = new DataStore();
            _orders = dataStore.Load<List<Order>>("orders.json")
                      ?? new List<Order>();
        }
        private void InitializeOrdersGrid()
        {
            _ordersGrid.Location = new System.Drawing.Point(20, 20);
            _ordersGrid.Size = new System.Drawing.Size(840, 420);
            _ordersGrid.ReadOnly = true;
            _ordersGrid.AllowUserToAddRows = false;
            _ordersGrid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            _ordersGrid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            _ordersGrid.MultiSelect = false;

            Controls.Add(_ordersGrid);
            _statusComboBox.Location = new System.Drawing.Point(20, 460);
            _statusComboBox.Size = new System.Drawing.Size(200, 30);
            _statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;

            _statusComboBox.Items.AddRange(new object[]
            {
              "Received",
              "Preparing",
              "Ready",
              "Completed",
              "Canceled"
            });

            _updateStatusButton.Text = "Update Order Status";
            _updateStatusButton.Location = new System.Drawing.Point(240, 460);
            _updateStatusButton.Size = new System.Drawing.Size(180, 30);

            Controls.Add(_statusComboBox);
            Controls.Add(_updateStatusButton);
            _updateStatusButton.Click += UpdateStatusButton_Click;
            _viewDetailsButton.Text = "View Order Details";
            _viewDetailsButton.Location = new System.Drawing.Point(450, 460);
            _viewDetailsButton.Size = new System.Drawing.Size(180, 30);

            Controls.Add(_viewDetailsButton);

            _viewDetailsButton.Click += ViewDetailsButton_Click;
            _refreshOrdersButton.Text = "Refresh Orders";
            _refreshOrdersButton.Location = new System.Drawing.Point(650, 460);
            _refreshOrdersButton.Size = new System.Drawing.Size(180, 30);

            Controls.Add(_refreshOrdersButton);

            _refreshOrdersButton.Click += RefreshOrdersButton_Click;

            _backButton.Text = "Back to Admin Console";
            _backButton.Location = new System.Drawing.Point(650, 510);
            _backButton.Size = new System.Drawing.Size(210, 35);

            Controls.Add(_backButton);

            _backButton.Click += (sender, e) => Close();
        }

        private void DisplayOrders()
        {
            _ordersGrid.DataSource = null;

            _ordersGrid.DataSource = _orders.ConvertAll(order => new
            {
                OrderNumber = order.Id,
                Customer = order.CustomerName,
                OrderDate = order.CreatedAt.ToLocalTime().ToString("g"),
                Fulfillment = order.FulfillmentMethod,
                Status = order.Status,
                Total = order.Total.ToString("C")
            });
        }
        private void UpdateStatusButton_Click(object sender, EventArgs e)
        {
            if (_ordersGrid.CurrentRow == null)
            {
                MessageBox.Show("Please select an order first.");
                return;
            }

            if (_statusComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a new order status.");
                return;
            }

            int selectedIndex = _ordersGrid.CurrentRow.Index;

            Order selectedOrder = _orders[selectedIndex];

            selectedOrder.Status = _statusComboBox.SelectedItem.ToString();

            DataStore dataStore = new DataStore();
            dataStore.Save("orders.json", _orders);

            DisplayOrders();

            MessageBox.Show("Order status updated successfully!");
        }
        private void ViewDetailsButton_Click(object sender, EventArgs e)
        {
            if (_ordersGrid.CurrentRow == null)
            {
                MessageBox.Show("Please select an order first.");
                return;
            }

            int selectedIndex = _ordersGrid.CurrentRow.Index;
            Order selectedOrder = _orders[selectedIndex];

            string details =
                "ORDER DETAILS\n\n" +
                "Order Number: " + selectedOrder.Id + "\n" +
                "Customer: " + selectedOrder.CustomerName + "\n" +
                "Email: " + selectedOrder.CustomerEmail + "\n" +
                "Phone: " + selectedOrder.CustomerPhone + "\n" +
                "Allergies: " + selectedOrder.AllergyInformation + "\n\n" +
                "Fulfillment: " + selectedOrder.FulfillmentMethod + "\n";

            if (selectedOrder.FulfillmentMethod == "Delivery")
            {
                details += "Delivery Address: " +
                           selectedOrder.DeliveryAddress + "\n";
            }
            else
            {
                details += "Pickup Date: " +
                           selectedOrder.PickupDateTime.ToString("g") + "\n";
            }

            details += "\nITEMS ORDERED\n";

            foreach (var item in selectedOrder.Items)
            {
                details += item.ProductName + " x " +
                           item.Quantity + " - " +
                           item.LineTotal.ToString("C") + "\n";
            }

            details +=
                "\nDiscount: " + selectedOrder.DiscountTotal.ToString("C") +
                "\nSubtotal: " + selectedOrder.Subtotal.ToString("C") +
                "\nTax: " + selectedOrder.Tax.ToString("C") +
                "\nTotal: " + selectedOrder.Total.ToString("C");

            MessageBox.Show(
                details,
                "Order Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        private void RefreshOrdersButton_Click(object sender, EventArgs e)
        {
            LoadOrders();
            DisplayOrders();

            MessageBox.Show("Orders refreshed successfully!");
        }
    }
}
