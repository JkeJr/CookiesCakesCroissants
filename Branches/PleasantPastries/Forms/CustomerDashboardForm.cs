using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using OliveBranchBakes.Models;
using OliveBranchBakes.Services;

namespace OliveBranchBakes.Forms
{
    public partial class CustomerDashboardForm : Form
    {
        private readonly Label lblWelcome = new Label();
        private readonly Label lblCustomerInfo = new Label();
        private readonly Label lblAllergyInfo = new Label();

        private readonly Button btnBack = new Button();
        private readonly Button btnViewOrder = new Button();
        private readonly Button btnEditAllergies = new Button();
        private readonly Button btnEditProfile = new Button();
        private readonly Button btnDeactivateAccount = new Button();

        private readonly Label lblOrderHistory = new Label();
        private readonly DataGridView dgvOrderHistory = new DataGridView();

        private readonly DataStore _dataStore = new DataStore();
        private Customer? _currentCustomer;

        public CustomerDashboardForm()
        {
            InitializeComponent();

            Text = "Customer Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = System.Drawing.Color.FromArgb(255, 248, 233);
            Size = new System.Drawing.Size(800, 750);

            lblWelcome.Text = "Welcome to Olive Branch Bakes!";
            lblWelcome.Font = new System.Drawing.Font(
                "Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new System.Drawing.Point(100, 30);
            Controls.Add(lblWelcome);

            lblCustomerInfo.Font = new System.Drawing.Font("Segoe UI", 12F);
            lblCustomerInfo.AutoSize = true;
            lblCustomerInfo.Location = new System.Drawing.Point(100, 95);
            Controls.Add(lblCustomerInfo);

            btnEditProfile.Text = "Edit Profile";
            btnEditProfile.Size = new System.Drawing.Size(150, 35);
            btnEditProfile.Location = new System.Drawing.Point(100, 155);
            btnEditProfile.Click += btnEditProfile_Click;
            Controls.Add(btnEditProfile);

            lblAllergyInfo.Font = new System.Drawing.Font("Segoe UI", 11F);
            lblAllergyInfo.AutoSize = true;
            lblAllergyInfo.MaximumSize = new System.Drawing.Size(600, 0);
            lblAllergyInfo.Location = new System.Drawing.Point(100, 200);
            Controls.Add(lblAllergyInfo);

            btnEditAllergies.Text = "Edit Allergy Information";
            btnEditAllergies.Size = new System.Drawing.Size(200, 35);
            btnEditAllergies.Location = new System.Drawing.Point(100, 230);
            btnEditAllergies.Click += btnEditAllergies_Click;
            Controls.Add(btnEditAllergies);

            lblOrderHistory.Text = "My Order History";
            lblOrderHistory.Font = new System.Drawing.Font(
                "Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblOrderHistory.AutoSize = true;
            lblOrderHistory.Location = new System.Drawing.Point(100, 285);
            Controls.Add(lblOrderHistory);

            dgvOrderHistory.Location = new System.Drawing.Point(100, 325);
            dgvOrderHistory.Size = new System.Drawing.Size(500, 190);
            dgvOrderHistory.ReadOnly = true;
            dgvOrderHistory.AllowUserToAddRows = false;
            dgvOrderHistory.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderHistory.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvOrderHistory.MultiSelect = false;
            Controls.Add(dgvOrderHistory);

            btnViewOrder.Text = "View Selected Order";
            btnViewOrder.Size = new System.Drawing.Size(160, 45);
            btnViewOrder.Location = new System.Drawing.Point(100, 540);
            btnViewOrder.Click += btnViewOrder_Click;
            Controls.Add(btnViewOrder);

            btnBack.Text = "Back to Bakery";
            btnBack.Size = new System.Drawing.Size(160, 45);
            btnBack.Location = new System.Drawing.Point(400, 540);
            btnBack.Click += (sender, e) => this.Close();
            Controls.Add(btnBack);

            btnDeactivateAccount.Text = "Deactivate Account";
            btnDeactivateAccount.Size = new System.Drawing.Size(200, 40);
            btnDeactivateAccount.Location = new System.Drawing.Point(100, 610);
            btnDeactivateAccount.Click += btnDeactivateAccount_Click;
            Controls.Add(btnDeactivateAccount);
        }

        public void LoadCustomer(Customer customer)
        {
            _currentCustomer = customer;

            UpdateCustomerDisplay();
            UpdateAllergyDisplay();
            LoadOrderHistory();
        }

        private void UpdateCustomerDisplay()
        {
            if (_currentCustomer == null)
                return;

            lblCustomerInfo.Text =
                $"Name: {_currentCustomer.FirstName} {_currentCustomer.LastName}\n" +
                $"Email: {_currentCustomer.Email}\n" +
                $"Phone: {(_currentCustomer.PhoneNumber == string.Empty ? "Not provided" : _currentCustomer.PhoneNumber)}";
        }

        private void UpdateAllergyDisplay()
        {
            string allergyText =
                string.IsNullOrWhiteSpace(_currentCustomer?.AllergyInformation)
                ? "None provided"
                : _currentCustomer.AllergyInformation;

            lblAllergyInfo.Text = $"Allergy Information: {allergyText}";
        }

        private void LoadOrderHistory()
        {
            if (_currentCustomer == null)
                return;

            List<Order> orders =
                _dataStore.Load<List<Order>>("orders.json")
                ?? new List<Order>();

            var customerOrders = orders
                .Where(o => string.Equals(
                    o.CustomerEmail,
                    _currentCustomer.Email,
                    StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new
                {
                    OrderId = o.Id,
                    Date = o.CreatedAt.ToLocalTime().ToString("g"),
                    o.Status,
                    o.FulfillmentMethod,
                    Total = o.Total.ToString("C")
                })
                .ToList();

            dgvOrderHistory.DataSource = customerOrders;

            if (dgvOrderHistory.Columns["OrderId"] != null)
            {
                dgvOrderHistory.Columns["OrderId"].Visible = false;
            }
        }

        private void btnEditProfile_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null)
            {
                MessageBox.Show("Customer information could not be found.");
                return;
            }

            using Form profileForm = new Form();

            profileForm.Text = "Edit Customer Profile";
            profileForm.Size = new System.Drawing.Size(420, 380);
            profileForm.StartPosition = FormStartPosition.CenterParent;
            profileForm.BackColor =
                System.Drawing.Color.FromArgb(255, 248, 233);

            Label lblFirstName = new Label
            {
                Text = "First Name:",
                Location = new System.Drawing.Point(20, 20),
                AutoSize = true
            };

            TextBox txtFirstName = new TextBox
            {
                Location = new System.Drawing.Point(140, 20),
                Size = new System.Drawing.Size(230, 25),
                Text = _currentCustomer.FirstName
            };

            Label lblLastName = new Label
            {
                Text = "Last Name:",
                Location = new System.Drawing.Point(20, 65),
                AutoSize = true
            };

            TextBox txtLastName = new TextBox
            {
                Location = new System.Drawing.Point(140, 65),
                Size = new System.Drawing.Size(230, 25),
                Text = _currentCustomer.LastName
            };

            Label lblEmail = new Label
            {
                Text = "Email:",
                Location = new System.Drawing.Point(20, 110),
                AutoSize = true
            };

            TextBox txtEmail = new TextBox
            {
                Location = new System.Drawing.Point(140, 110),
                Size = new System.Drawing.Size(230, 25),
                Text = _currentCustomer.Email
            };

            Label lblPhone = new Label
            {
                Text = "Phone Number:",
                Location = new System.Drawing.Point(20, 155),
                AutoSize = true
            };

            TextBox txtPhone = new TextBox
            {
                Location = new System.Drawing.Point(140, 155),
                Size = new System.Drawing.Size(230, 25),
                Text = _currentCustomer.PhoneNumber
            };

            Button btnSave = new Button
            {
                Text = "Save Changes",
                Location = new System.Drawing.Point(140, 220),
                Size = new System.Drawing.Size(130, 40)
            };

            profileForm.Controls.Add(lblFirstName);
            profileForm.Controls.Add(txtFirstName);
            profileForm.Controls.Add(lblLastName);
            profileForm.Controls.Add(txtLastName);
            profileForm.Controls.Add(lblEmail);
            profileForm.Controls.Add(txtEmail);
            profileForm.Controls.Add(lblPhone);
            profileForm.Controls.Add(txtPhone);
            profileForm.Controls.Add(btnSave);

            profileForm.AcceptButton = btnSave;

            btnSave.Click += (s, args) =>
            {
                string firstName = txtFirstName.Text.Trim();
                string lastName = txtLastName.Text.Trim();
                string email = txtEmail.Text.Trim();
                string phone = txtPhone.Text.Trim();

                if (string.IsNullOrWhiteSpace(firstName) ||
                    string.IsNullOrWhiteSpace(lastName) ||
                    string.IsNullOrWhiteSpace(email))
                {
                    MessageBox.Show(
                        "First name, last name, and email are required.");
                    return;
                }

                List<Customer> customers =
                    _dataStore.Load<List<Customer>>("customers.json")
                    ?? new List<Customer>();

                Customer? savedCustomer = customers.FirstOrDefault(
                    c => c.Id == _currentCustomer.Id);

                if (savedCustomer == null)
                {
                    MessageBox.Show("Customer account could not be found.");
                    return;
                }

                bool emailAlreadyExists = customers.Any(c =>
                    c.Id != _currentCustomer.Id &&
                    c.Email.Equals(
                        email,
                        StringComparison.OrdinalIgnoreCase));

                if (emailAlreadyExists)
                {
                    MessageBox.Show(
                        "Another account already uses this email address.");
                    return;
                }

                savedCustomer.FirstName = firstName;
                savedCustomer.LastName = lastName;
                savedCustomer.Email = email;
                savedCustomer.PhoneNumber = phone;

                _currentCustomer.FirstName = firstName;
                _currentCustomer.LastName = lastName;
                _currentCustomer.Email = email;
                _currentCustomer.PhoneNumber = phone;

                _dataStore.Save("customers.json", customers);

                UpdateCustomerDisplay();
                LoadOrderHistory();

                MessageBox.Show(
                    "Your profile has been updated successfully!",
                    "Profile Updated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                profileForm.Close();
            };

            profileForm.ShowDialog(this);
        }

        private void btnEditAllergies_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null)
            {
                MessageBox.Show("Customer information could not be found.");
                return;
            }

            using Form allergyForm = new Form();

            allergyForm.Text = "Edit Allergy Information";
            allergyForm.Size = new System.Drawing.Size(400, 250);
            allergyForm.StartPosition = FormStartPosition.CenterParent;
            allergyForm.BackColor =
                System.Drawing.Color.FromArgb(255, 248, 233);

            Label lblPrompt = new Label
            {
                Text = "Enter your allergies:",
                Location = new System.Drawing.Point(20, 20),
                AutoSize = true
            };

            TextBox txtAllergies = new TextBox
            {
                Location = new System.Drawing.Point(20, 50),
                Size = new System.Drawing.Size(330, 60),
                Multiline = true,
                Text = _currentCustomer.AllergyInformation
            };

            Button btnSave = new Button
            {
                Text = "Save",
                Location = new System.Drawing.Point(20, 130),
                Size = new System.Drawing.Size(100, 35)
            };

            allergyForm.Controls.Add(lblPrompt);
            allergyForm.Controls.Add(txtAllergies);
            allergyForm.Controls.Add(btnSave);

            allergyForm.AcceptButton = btnSave;

            btnSave.Click += (s, args) =>
            {
                List<Customer> customers =
                    _dataStore.Load<List<Customer>>("customers.json")
                    ?? new List<Customer>();

                Customer? savedCustomer = customers.FirstOrDefault(
                    c => c.Id == _currentCustomer.Id);

                if (savedCustomer == null)
                {
                    MessageBox.Show("Customer account could not be found.");
                    return;
                }

                savedCustomer.AllergyInformation =
                    txtAllergies.Text.Trim();

                _currentCustomer.AllergyInformation =
                    savedCustomer.AllergyInformation;

                _dataStore.Save("customers.json", customers);

                UpdateAllergyDisplay();

                MessageBox.Show("Allergy information saved successfully!");

                allergyForm.Close();
            };

            allergyForm.ShowDialog(this);
        }

        private void btnDeactivateAccount_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null)
            {
                MessageBox.Show("Customer information could not be found.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to deactivate your account?\n\n" +
                "You will no longer be able to log in. Your order history " +
                "will remain saved.\n\nThis action cannot be undone from this screen.",
                "Confirm Account Deactivation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            List<Customer> customers =
                _dataStore.Load<List<Customer>>("customers.json")
                ?? new List<Customer>();

            Customer? savedCustomer = customers.FirstOrDefault(
                c => c.Id == _currentCustomer.Id);

            if (savedCustomer == null)
            {
                MessageBox.Show("Customer account could not be found.");
                return;
            }

            savedCustomer.IsActive = false;

            _dataStore.Save("customers.json", customers);

            MessageBox.Show(
                "Your account has been deactivated successfully.",
                "Account Deactivated",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            Close();
        }

        private void btnViewOrder_Click(object sender, EventArgs e)
        {
            if (dgvOrderHistory.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an order first.");
                return;
            }

            Guid orderId = (Guid)dgvOrderHistory.SelectedRows[0]
                .Cells["OrderId"].Value;

            List<Order> orders =
                _dataStore.Load<List<Order>>("orders.json")
                ?? new List<Order>();

            Order? selectedOrder =
                orders.FirstOrDefault(o => o.Id == orderId);

            if (selectedOrder == null)
            {
                MessageBox.Show("Order could not be found.");
                return;
            }

            string orderDetails =
                $"Order Date: {selectedOrder.CreatedAt.ToLocalTime():g}\n";

            orderDetails += $"Status: {selectedOrder.Status}\n\n";
            orderDetails += "Products Purchased:\n";

            foreach (OrderItem item in selectedOrder.Items)
            {
                orderDetails +=
                    $"{item.ProductName} x {item.Quantity} - {item.LineTotal:C}\n";
            }

            orderDetails += $"\nSubtotal: {selectedOrder.Subtotal:C}";
            orderDetails += $"\nDiscount: {selectedOrder.DiscountTotal:C}";
            orderDetails += $"\nTax: {selectedOrder.Tax:C}";
            orderDetails += $"\nTotal: {selectedOrder.Total:C}";

            MessageBox.Show(
                orderDetails,
                "Order Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
