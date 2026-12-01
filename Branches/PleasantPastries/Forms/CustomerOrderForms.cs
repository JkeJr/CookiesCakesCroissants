using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using OliveBranchBakes.Models;
using OliveBranchBakes.Services;

namespace OliveBranchBakes.Forms
{
    public partial class CustomerOrderForm : Form
    {
        private readonly ShoppingCartService _cartService =
            new ShoppingCartService();

        public CustomerOrderForm()
        {
            InitializeComponent();
            LoadMenu();
        }

        private void LoadMenu()
        {
            try
            {
                DataStore dataStore = new DataStore();
                SeedDataService seedService =
                    new SeedDataService(dataStore);

                // Create seed files only if they do not exist.
                seedService.SaveSeedData();

                List<Product> products =
                    seedService.LoadProducts();

                // Only display active products that are currently available.
                DateTime today = DateTime.Today;

                List<Product> availableProducts = products
                    .Where(p => p.IsActive)
                    .Where(p => !p.IsSeasonal ||
                        ((!p.AvailableFrom.HasValue ||
                          today >= p.AvailableFrom.Value.Date) &&
                         (!p.AvailableUntil.HasValue ||
                          today <= p.AvailableUntil.Value.Date)))
                    .ToList();

                flpProducts.Controls.Clear();

                // Organize products by category.
                var categories = availableProducts
                    .GroupBy(p => p.Category)
                    .OrderBy(g => g.Key);

                foreach (var category in categories)
                {
                    Label categoryLabel = new Label
                    {
                        Text = category.Key,
                        Width = 850,
                        Height = 35,
                        Font = new Font(
                            "Segoe UI", 15F, FontStyle.Bold),
                        ForeColor = Color.FromArgb(82, 101, 72),
                        TextAlign = ContentAlignment.MiddleLeft
                    };

                    flpProducts.Controls.Add(categoryLabel);

                    foreach (Product product in category.OrderBy(p => p.Name))
                    {
                        // Create a panel for each product.
                        Panel productPanel = new Panel
                        {
                            Width = 850,
                            Height = 90,
                            BorderStyle = BorderStyle.FixedSingle,
                            BackColor = Color.White
                        };

                        Label productLabel = new Label
                        {
                            Text = $"{product.Name}     {product.Price:C}\n{product.Description}",
                            Location = new Point(10, 10),
                            Width = 600,
                            Height = 70,
                            Font = new Font(
                                "Segoe UI", 10F, FontStyle.Regular),
                            ForeColor = Color.FromArgb(85, 60, 40),
                            TextAlign = ContentAlignment.MiddleLeft
                        };

                        NumericUpDown quantitySelector =
                            new NumericUpDown
                            {
                                Location = new Point(625, 28),
                                Width = 65,
                                Minimum = 1,
                                Maximum = 99,
                                Value = 1
                            };

                        Button addButton = new Button
                        {
                            Text = "Add to Cart",
                            Location = new Point(710, 25),
                            Width = 120,
                            Height = 35,
                            BackColor = Color.FromArgb(82, 101, 72),
                            ForeColor = Color.White,
                            FlatStyle = FlatStyle.Flat
                        };

                        // Add the selected product to the shopping cart.
                        addButton.Click += (sender, e) =>
                        {
                            int quantity = (int)quantitySelector.Value;

                            _cartService.AddProduct(product, quantity);

                            MessageBox.Show(
                                $"{quantity} x {product.Name} added to your cart.",
                                "Product Added",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            quantitySelector.Value = 1;
                        };

                        productPanel.Controls.Add(productLabel);
                        productPanel.Controls.Add(quantitySelector);
                        productPanel.Controls.Add(addButton);

                        flpProducts.Controls.Add(productPanel);
                    }
                }

                if (availableProducts.Count == 0)
                {
                    flpProducts.Controls.Add(new Label
                    {
                        Text = "No products are currently available.",
                        AutoSize = true
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load the bakery menu.\n\n" + ex.Message,
                    "Menu Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnBackHome_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnViewOrder_Click(object sender, EventArgs e)
        {
            using var form = new OrderSummaryForm();
            this.Hide();

            try
            {
                form.ShowDialog();
            }
            finally
            {
                this.Show();
            }
        }
    }
}

