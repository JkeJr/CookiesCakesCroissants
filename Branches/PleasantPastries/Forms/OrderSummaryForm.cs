
using System;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using OliveBranchBakes.Models;
using OliveBranchBakes.Services;

namespace OliveBranchBakes.Forms
{
    public partial class OrderSummaryForm : Form
    {
        private readonly ShoppingCartService _cartService =
            new ShoppingCartService();

        private readonly PieCapacityService _pieCapacityService =
            new PieCapacityService();

        private List<Product> _products = new List<Product>();
        private List<Order> _orders = new List<Order>();
        private AppSettings _settings = new AppSettings();

        private readonly DateTimePicker _pickupDatePicker =
            new DateTimePicker();

        private readonly Label _pickupDateLabel = new Label();
        private readonly Label _pieCapacityLabel = new Label();
        private readonly Label _pieOrderStatusLabel = new Label();
        private readonly FlowLayoutPanel _cartItemsPanel = new FlowLayoutPanel();

        private readonly Label _checkoutHeading = new Label();
        private readonly Label _firstNameLabel = new Label();
        private readonly Label _lastNameLabel = new Label();
        private readonly Label _emailLabel = new Label();
        private readonly Label _phoneLabel = new Label();
        private readonly Label _allergyLabel = new Label();
        private readonly Label _fulfillmentLabel = new Label();
        private readonly ComboBox _fulfillmentComboBox = new ComboBox();
        private readonly Label _addressLabel = new Label();
        private readonly TextBox _addressTextBox = new TextBox();

        private readonly TextBox _firstNameTextBox = new TextBox();
        private readonly TextBox _lastNameTextBox = new TextBox();
        private readonly TextBox _emailTextBox = new TextBox();
        private readonly TextBox _phoneTextBox = new TextBox();
        private readonly TextBox _allergyTextBox = new TextBox();
        private readonly Button _placeOrderButton = new Button();


        public OrderSummaryForm()
        {
            InitializeComponent();

            LoadCapacityData();
            InitializePickupControls();
            InitializeCheckoutControls();
            LoadCart();
        }

        private void LoadCapacityData()
        {
            DataStore dataStore = new DataStore();

            SeedDataService seedService =
                new SeedDataService(dataStore);

            seedService.SaveSeedData();

            _products = seedService.LoadProducts();
            _orders = seedService.LoadOrders();
            _settings = seedService.LoadSettings();
        }

        private void InitializePickupControls()
        {
            DateTime minimumPickup = DateTime.Now.AddHours(
                _settings.MinimumPickupHoursAhead);

            DateTime maximumPickup = DateTime.Now.AddDays(
                _settings.MaxPickupDaysAhead);

            _pickupDateLabel.Text = "Select Pickup Date and Time:";
            _pickupDateLabel.AutoSize = true;
            _pickupDateLabel.Font = new Font(
                "Segoe UI", 11F, FontStyle.Bold);

            _pickupDatePicker.Format = DateTimePickerFormat.Custom;
            _pickupDatePicker.CustomFormat = "MMM d, yyyy h:mm tt";
            _pickupDatePicker.ShowUpDown = false;
            _pickupDatePicker.MinDate = minimumPickup;
            _pickupDatePicker.MaxDate = maximumPickup;
            _pickupDatePicker.Value = minimumPickup;
            _pickupDatePicker.Width = 220;

            _pieCapacityLabel.AutoSize = true;
            _pieCapacityLabel.Font = new Font(
                "Segoe UI", 10F, FontStyle.Bold);

            _pieOrderStatusLabel.AutoSize = true;
            _pieOrderStatusLabel.Font = new Font(
                "Segoe UI", 10F, FontStyle.Bold);


            _pickupDatePicker.ValueChanged += (sender, e) =>
            {
                if (IsBlockedPickupDate(_pickupDatePicker.Value))
                {
                    MessageBox.Show(
                        "Pickup is not available on Thanksgiving or Christmas. Please select another date.",
                        "Unavailable Pickup Date",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    _pickupDatePicker.Value = minimumPickup;
                    return;
                }

                UpdatePieCapacity();
            };


            Controls.Add(_pickupDateLabel);
            Controls.Add(_pickupDatePicker);
            Controls.Add(_pieCapacityLabel);
            Controls.Add(_pieOrderStatusLabel);

            UpdatePieCapacity();
        }
        private void InitializeCheckoutControls()
        {
            _checkoutHeading.Text = "Customer Information";
            _checkoutHeading.AutoSize = true;
            _checkoutHeading.Font = new Font("Segoe UI", 14F, FontStyle.Bold);

            _firstNameLabel.Text = "First Name:";
            _lastNameLabel.Text = "Last Name:";
            _emailLabel.Text = "Email:";
            _phoneLabel.Text = "Phone:";
            _allergyLabel.Text = "Allergy Information:";
            _fulfillmentLabel.Text = "Fulfillment Method:";
            _fulfillmentLabel.AutoSize = true;
            _fulfillmentLabel.Font = new Font("Segoe UI", 10F);

            _fulfillmentComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            _fulfillmentComboBox.Items.Add("Pickup");
            _fulfillmentComboBox.Items.Add("Delivery");
            _fulfillmentComboBox.SelectedIndex = 0;
            _fulfillmentComboBox.Width = 250;

            _addressLabel.Text = "Delivery Address:";
            _addressLabel.AutoSize = true;
            _addressLabel.Font = new Font("Segoe UI", 10F);

            _addressTextBox.Width = 250;
            _addressTextBox.Font = new Font("Segoe UI", 10F);

            Label[] labels =
            {
              _firstNameLabel,
              _lastNameLabel,
              _emailLabel,
              _phoneLabel,
              _allergyLabel
            };

            foreach (Label label in labels)
            {
                label.AutoSize = true;
                label.Font = new Font("Segoe UI", 10F);
            }

            TextBox[] textBoxes =
            {
              _firstNameTextBox,
              _lastNameTextBox,
              _emailTextBox,
              _phoneTextBox,
              _allergyTextBox
            };   

            foreach (TextBox textBox in textBoxes)
            {
                textBox.Width = 250;
                textBox.Font = new Font("Segoe UI", 10F);
            }

            _allergyTextBox.Multiline = true;
            _allergyTextBox.Height = 55;

            Controls.Add(_checkoutHeading);
            Controls.Add(_fulfillmentLabel);
            Controls.Add(_fulfillmentComboBox);
            Controls.Add(_addressLabel);
            Controls.Add(_addressTextBox);

            foreach (Label label in labels)
                Controls.Add(label);

            foreach (TextBox textBox in textBoxes)
                Controls.Add(textBox);

            _checkoutHeading.Location = new Point(40, 0);

            _firstNameLabel.Location = new Point(40, 0);
            _firstNameTextBox.Location = new Point(190, 0);

            _lastNameLabel.Location = new Point(40, 0);
            _lastNameTextBox.Location = new Point(190, 0);

            _emailLabel.Location = new Point(40, 0);
            _emailTextBox.Location = new Point(190, 0);

            _phoneLabel.Location = new Point(40, 0);
            _phoneTextBox.Location = new Point(190, 0);

            _allergyLabel.Location = new Point(40, 0);
            _allergyTextBox.Location = new Point(190, 0);
            _addressLabel.Visible = false;
            _addressTextBox.Visible = false;

            _fulfillmentComboBox.SelectedIndexChanged += (sender, e) =>
            {
                bool isDelivery = _fulfillmentComboBox.SelectedItem?.ToString() == "Delivery";

                _addressLabel.Visible = isDelivery;
                _addressTextBox.Visible = isDelivery;
            };
            _cartItemsPanel.Location = new Point(40, 100);
            _cartItemsPanel.Size = new Size(640, 150);
            _cartItemsPanel.FlowDirection = FlowDirection.TopDown;
            _cartItemsPanel.WrapContents = false;
            _cartItemsPanel.AutoScroll = true;
            _cartItemsPanel.BorderStyle = BorderStyle.None;

            Controls.Add(_cartItemsPanel);
            _placeOrderButton.Text = "Place Order";
            _placeOrderButton.Width = 180;
            _placeOrderButton.Height = 45;
            _placeOrderButton.BackColor = Color.FromArgb(82, 101, 72);
            _placeOrderButton.ForeColor = Color.White;
            _placeOrderButton.FlatStyle = FlatStyle.Flat;
            _placeOrderButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            Controls.Add(_placeOrderButton);
            _placeOrderButton.Click += btnPlaceOrder_Click;
        }
        private bool IsBlockedPickupDate(DateTime date)
        {
            DateTime thanksgiving = GetThanksgiving(date.Year);

            return date.Date == thanksgiving.Date ||
                   (date.Month == 12 && date.Day == 25);
        }

        private DateTime GetThanksgiving(int year)
        {
            DateTime novemberFirst = new DateTime(year, 11, 1);

            int daysUntilThursday =
                ((int)DayOfWeek.Thursday -
                 (int)novemberFirst.DayOfWeek + 7) % 7;

            DateTime firstThursday =
                novemberFirst.AddDays(daysUntilThursday);

            return firstThursday.AddDays(21);
        }

        private void UpdatePieCapacity()
        {
            DateTime pickupDate = _pickupDatePicker.Value.Date;

            int remaining = _pieCapacityService
                .GetRemainingPieCapacity(
                    _orders,
                    _products,
                    pickupDate,
                    _settings.MaxPiesPerPickupDate);

            var pieProductIds = _products
                .Where(p => p.Category.Equals(
                    "Pies",
                    StringComparison.OrdinalIgnoreCase))
                .Select(p => p.Id)
                .ToList();

            int piesInCart = _cartService.GetItems()
                .Where(item => pieProductIds.Contains(item.ProductId))
                .Sum(item => item.Quantity);

            int piesAlreadyOrdered =
                _settings.MaxPiesPerPickupDate - remaining;

            _pieCapacityLabel.Text =
                $"Pies already reserved: {piesAlreadyOrdered}   " +
                $"Remaining capacity: {remaining} / " +
                $"{_settings.MaxPiesPerPickupDate}";

            if (piesInCart <= remaining)
            {
                _pieOrderStatusLabel.Text =
                    $"Your cart has {piesInCart} pie(s). Capacity available.";

                _pieOrderStatusLabel.ForeColor =
                    Color.FromArgb(82, 101, 72);
            }
            else
            {
                _pieOrderStatusLabel.Text =
                    $"Warning: Your cart has {piesInCart} pie(s), " +
                    $"but only {remaining} available.";

                _pieOrderStatusLabel.ForeColor = Color.DarkRed;
            }
        }

        private void LoadCart()
        {
            var items = _cartService.GetItems();
            _cartItemsPanel.Controls.Clear();

            int buttonSpacing = 55;

            foreach (Control control in Controls.OfType<Button>()
                .Where(button =>
                    button.Tag?.ToString() == "RemoveButton")
                .ToList())
            {
                Controls.Remove(control);
                control.Dispose();
            }

            lblOrderItem.Visible = false;

            if (items.Count == 0)
            {
                Label emptyLabel = new Label
                {
                    Text = "Your shopping cart is empty.",
                    AutoSize = true,
                    Font = new Font("Segoe UI", 11F),
                    Location = new Point(5, 5)
                };

                _cartItemsPanel.Controls.Add(emptyLabel);
            }
            else
            {
                foreach (var item in items.ToList())
                {
                    Panel itemRow = new Panel
                    {
                        Width = 610,
                        Height = 65,
                        Margin = new Padding(0, 0, 0, 5)
                    };

                    Label itemLabel = new Label
                    {
                        AutoSize = false,
                        Location = new Point(5, 5),
                        Size = new Size(420, 55),
                        Font = new Font("Segoe UI", 10F),
                        TextAlign = ContentAlignment.MiddleLeft,
                        Text = item.DiscountAmount > 0
                            ? $"{item.ProductName} x {item.Quantity} - {item.UnitPrice * item.Quantity:C}\r\nBaker's Dozen discount: {-item.DiscountAmount:C}"
                            : $"{item.ProductName} x {item.Quantity} - {item.UnitPrice * item.Quantity:C}"
                    };

                    Button removeButton = new Button
                    {
                        Text = "Remove",
                        Location = new Point(455, 15),
                        Width = 120,
                        Height = 35
                    };

                    removeButton.Click += (sender, e) =>
                    {
                        _cartService.RemoveProduct(item.ProductId);
                        LoadCart();
                    };

                    itemRow.Controls.Add(itemLabel);
                    itemRow.Controls.Add(removeButton);

                    _cartItemsPanel.Controls.Add(itemRow);
                }
            }
            int visibleCartHeight = Math.Min(
            Math.Max(150, items.Count * 70),
            350);

            _cartItemsPanel.Height = visibleCartHeight;

            decimal subtotal = _cartService.CalculateSubtotal();

            lblOrderTotal.Text = $"Subtotal: {subtotal:C}";

            int cartBottom = _cartItemsPanel.Bottom;

            lblOrderTotal.Location =
                new Point(40, cartBottom + 15);

            int controlsY = lblOrderTotal.Bottom + 30;

            _pickupDateLabel.Location =
                new Point(40, controlsY);

            _pickupDatePicker.Location =
                new Point(260, controlsY - 3);

            _pieCapacityLabel.Location = new Point(40, controlsY + 45);
            _pieOrderStatusLabel.Location = new Point(40, controlsY + 75);

            int checkoutY = controlsY + 120;

            _checkoutHeading.Location = new Point(40, checkoutY);

            _firstNameLabel.Location = new Point(40, checkoutY + 40);
            _firstNameTextBox.Location = new Point(190, checkoutY + 37);

            _lastNameLabel.Location = new Point(40, checkoutY + 80);
            _lastNameTextBox.Location = new Point(190, checkoutY + 77);

            _emailLabel.Location = new Point(40, checkoutY + 120);
            _emailTextBox.Location = new Point(190, checkoutY + 117);

            _phoneLabel.Location = new Point(40, checkoutY + 160);
            _phoneTextBox.Location = new Point(190, checkoutY + 157);

            _allergyLabel.Location = new Point(40, checkoutY + 200);
            _allergyTextBox.Location = new Point(190, checkoutY + 197);

            _fulfillmentLabel.Location = new Point(40, checkoutY + 270);
            _fulfillmentComboBox.Location = new Point(190, checkoutY + 267);

            _addressLabel.Location = new Point(40, checkoutY + 315);
            _addressTextBox.Location = new Point(190, checkoutY + 312);

            btnBack.Location = new Point(40, checkoutY + 375);
            ClientSize = new Size(760, checkoutY + 450);

            _placeOrderButton.Location = new Point(250, checkoutY + 375);

            UpdatePieCapacity();
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            var items = _cartService.GetItems();

            if (items.Count == 0)
            {
                MessageBox.Show("Your shopping cart is empty. Please add items before placing an order.");
                return;
            }

            if (string.IsNullOrWhiteSpace(_firstNameTextBox.Text) ||
            string.IsNullOrWhiteSpace(_lastNameTextBox.Text))
            {
                MessageBox.Show("Please enter your first and last name.");
                return;
            }

            if (string.IsNullOrWhiteSpace(_emailTextBox.Text) ||
            !_emailTextBox.Text.Contains("@") ||
            !_emailTextBox.Text.Contains("."))
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            }

            if (string.IsNullOrWhiteSpace(_phoneTextBox.Text))
            {
                MessageBox.Show("Please enter your phone number.");
                return;
            }

            if (_fulfillmentComboBox.SelectedItem?.ToString() == "Delivery" &&
            string.IsNullOrWhiteSpace(_addressTextBox.Text))
            {
                MessageBox.Show("Please enter a delivery address.");
                return;
            }

            if (_fulfillmentComboBox.SelectedItem?.ToString() == "Pickup" &&
            IsBlockedPickupDate(_pickupDatePicker.Value))
            {
                MessageBox.Show("Pickup is unavailable on Thanksgiving and Christmas. Please select another date.");
                return;
            }

            if (_fulfillmentComboBox.SelectedItem?.ToString() == "Pickup")
            {
                int requestedPies = items
                    .Where(item => _products.Any(product =>
                        product.Id == item.ProductId &&
                        product.Category.Equals("Pies", StringComparison.OrdinalIgnoreCase)))
                    .Sum(item => item.Quantity);

                if (requestedPies > 0 &&
                    !_pieCapacityService.CanAcceptPieOrder(
                        _orders,
                        _products,
                        _pickupDatePicker.Value.Date,
                        requestedPies,
                        _settings.MaxPiesPerPickupDate))
                {
                    MessageBox.Show("This order exceeds the remaining pie capacity for the selected pickup date.");
                    return;
                }
            }

            // Create a new guest order.
            Order newOrder = new Order
            {
                CustomerId = null,
                CustomerName = _firstNameTextBox.Text.Trim() + " " +
                               _lastNameTextBox.Text.Trim(),
                CustomerEmail = _emailTextBox.Text.Trim(),
                CustomerPhone = _phoneTextBox.Text.Trim(),
                AllergyInformation = _allergyTextBox.Text.Trim(),
                FulfillmentMethod = _fulfillmentComboBox.SelectedItem?.ToString() ?? "Pickup",
                DeliveryAddress =
                    _fulfillmentComboBox.SelectedItem?.ToString() == "Delivery"
                        ? _addressTextBox.Text.Trim()
                        : string.Empty,

                PickupDateTime =
                    _fulfillmentComboBox.SelectedItem?.ToString() == "Pickup"
                        ? _pickupDatePicker.Value
                        : default,

                Status = "Received",

                Items = items.Select(item => new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                    DiscountAmount = item.DiscountAmount
                }).ToList(),

                Subtotal = _cartService.CalculateSubtotal(),
                DiscountTotal = items.Sum(item => item.DiscountAmount),
                Fees = 0m
            };

            newOrder.Tax = decimal.Round(
                newOrder.Subtotal * _settings.TaxRate,
                2,
                MidpointRounding.AwayFromZero);

            newOrder.Total = newOrder.Subtotal + newOrder.Fees + newOrder.Tax;

            DataStore dataStore = new DataStore();

            _orders.Add(newOrder);

            dataStore.Save("orders.json", _orders);

            _cartService.ClearCart();
            LoadCart();

            using (OrderConfirmationForm confirmationForm =
                   new OrderConfirmationForm(newOrder))
            {
                confirmationForm.ShowDialog();
            }
        }
    }
}
