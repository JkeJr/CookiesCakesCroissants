using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using OliveBranchBakes.Models;
using OliveBranchBakes.Services;

namespace OliveBranchBakes.Forms
{
    public partial class AccountForm : Form
    {
        private readonly DataStore _dataStore = new DataStore();
        public AccountForm()
        {
            InitializeComponent();

            btnRegister.Click += btnRegister_Click;
            btnLogin.Click += btnLogin_Click;
        }

        private void btnBackHome_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnRegister_Click(object sender, EventArgs e)
        {
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            if (password.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters long.");
                return;
            }

             List<Customer> customers =
             _dataStore.Load<List<Customer>>("customers.json")
             ?? new List<Customer>();

            if (customers.Any(c =>
                c.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("An account with this email already exists.");
                return;
            }

            PasswordService.CreatePasswordHash(
            password,
            out string passwordHash,
            out string passwordSalt);

            Customer newCustomer = new Customer
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
            customers.Add(newCustomer);

            _dataStore.Save("customers.json", customers);

            MessageBox.Show(
                "Your account has been created successfully!",
                "Registration Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            txtFirstName.Focus();
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your email and password.");
                return;
            }

            List<Customer> customers =
            _dataStore.Load<List<Customer>>("customers.json")
            ?? new List<Customer>();

            Customer? customer = customers.FirstOrDefault(c =>
                c.Email.Equals(email, StringComparison.OrdinalIgnoreCase)
                && c.IsActive);

            if (customer == null ||
            string.IsNullOrWhiteSpace(customer.PasswordHash) ||
            string.IsNullOrWhiteSpace(customer.PasswordSalt) ||
            !PasswordService.VerifyPassword(
            password,
            customer.PasswordHash,
            customer.PasswordSalt))
            {
                MessageBox.Show(
                    "Incorrect email or password.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            using var dashboard = new CustomerDashboardForm();

            dashboard.LoadCustomer(customer);

            this.Hide();

            try
            {
                dashboard.ShowDialog();
            }
            finally
            {
                this.Show();

                txtFirstName.Clear();
                txtLastName.Clear();
                txtEmail.Clear();
                txtPassword.Clear();
                txtFirstName.Focus();
            }
        }
    }
}
