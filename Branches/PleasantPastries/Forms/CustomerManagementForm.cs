using System;
using System.Collections.Generic;
using System.Windows.Forms;
using OliveBranchBakes.Models;
using OliveBranchBakes.Services;

namespace OliveBranchBakes.Forms
{
    public partial class CustomerManagementForm : Form
    {
        private List<Customer> _customers = new List<Customer>();
        private readonly DataGridView _customersGrid = new DataGridView();
        private readonly Button _refreshCustomersButton = new Button();
        private readonly Button _deleteCustomerButton = new Button();
        private readonly Button _editCustomerButton = new Button();
        private readonly Button _backButton = new Button();

        public CustomerManagementForm()
        {
            InitializeComponent();

            Text = "Customer Management";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new System.Drawing.Size(900, 600);

            LoadCustomers();
            InitializeCustomersGrid();
            DisplayCustomers();
            InitializeCustomerButtons();
        }
        private void LoadCustomers()
        {
            DataStore dataStore = new DataStore();

            _customers = dataStore.Load<List<Customer>>("customers.json")
                         ?? new List<Customer>();
        }
        private void InitializeCustomersGrid()
        {
            _customersGrid.Location = new System.Drawing.Point(20, 20);
            _customersGrid.Size = new System.Drawing.Size(840, 420);
            _customersGrid.ReadOnly = true;
            _customersGrid.AllowUserToAddRows = false;
            _customersGrid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            _customersGrid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            _customersGrid.MultiSelect = false;

            Controls.Add(_customersGrid);
        }
        private void DisplayCustomers()
        {
            _customersGrid.DataSource = null;

            _customersGrid.DataSource = _customers.ConvertAll(customer => new
            {
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email,
                Phone = customer.PhoneNumber,
                Created = customer.CreatedAt.ToLocalTime().ToString("g"),
                Active = customer.IsActive
            });
        }
        private void RefreshCustomersButton_Click(object sender, EventArgs e)
        {
            LoadCustomers();
            DisplayCustomers();

            MessageBox.Show("Customers refreshed successfully!");
        }
        private void DeleteCustomerButton_Click(object sender, EventArgs e)
        {
            if (_customersGrid.CurrentRow == null)
            {
                MessageBox.Show("Please select a customer first.");
                return;
            }

            int selectedIndex = _customersGrid.CurrentRow.Index;
            Customer selectedCustomer = _customers[selectedIndex];

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete " +
                selectedCustomer.FirstName + " " +
                selectedCustomer.LastName + "?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                _customers.Remove(selectedCustomer);

                DataStore dataStore = new DataStore();
                dataStore.Save("customers.json", _customers);

                DisplayCustomers();

                MessageBox.Show("Customer deleted successfully!");
            }
        }
        private void InitializeCustomerButtons()
        {
            _refreshCustomersButton.Text = "Refresh Customers";
            _refreshCustomersButton.Location =
                new System.Drawing.Point(20, 460);
            _refreshCustomersButton.Size =
                new System.Drawing.Size(180, 35);

            Controls.Add(_refreshCustomersButton);

            _deleteCustomerButton.Text = "Delete Customer";
            _deleteCustomerButton.Location =
                new System.Drawing.Point(220, 460);
            _deleteCustomerButton.Size =
                new System.Drawing.Size(180, 35);

            Controls.Add(_deleteCustomerButton);

            _editCustomerButton.Text = "Edit Customer";
            _editCustomerButton.Location =
                new System.Drawing.Point(420, 460);
            _editCustomerButton.Size =
                new System.Drawing.Size(180, 35);

            Controls.Add(_editCustomerButton);

            _refreshCustomersButton.Click += RefreshCustomersButton_Click;
            _deleteCustomerButton.Click += DeleteCustomerButton_Click;
            _editCustomerButton.Click += EditCustomerButton_Click;
            _backButton.Text = "Back to Admin Console";
            _backButton.Location = new System.Drawing.Point(650, 460);
            _backButton.Size = new System.Drawing.Size(210, 35);

            Controls.Add(_backButton);

            _backButton.Click += (sender, e) => Close();
        }
        private void EditCustomerButton_Click(object sender, EventArgs e)
        {
            if (_customersGrid.CurrentRow == null)
            {
                MessageBox.Show("Please select a customer first.");
                return;
            }

            int selectedIndex = _customersGrid.CurrentRow.Index;
            Customer selectedCustomer = _customers[selectedIndex];

            using var form = new EditCustomerForm(selectedCustomer);

            if (form.ShowDialog() == DialogResult.OK)
            {
                DataStore dataStore = new DataStore();
                dataStore.Save("customers.json", _customers);

                DisplayCustomers();

                MessageBox.Show("Customer updated successfully!");
            }
        }
    }
}
