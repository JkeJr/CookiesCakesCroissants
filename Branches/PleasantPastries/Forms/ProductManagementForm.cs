using System;
using System.Collections.Generic;
using System.Windows.Forms;
using OliveBranchBakes.Models;
using OliveBranchBakes.Services;

namespace OliveBranchBakes.Forms
{
    public partial class ProductManagementForm : Form
    {
        private List<Product> _products = new List<Product>();
        private readonly DataGridView _productsGrid = new DataGridView();
        private readonly Button _refreshProductsButton = new Button();
        private readonly Button _addProductButton = new Button();
        private readonly Button _deleteProductButton = new Button();
        private readonly Button _backButton = new Button();
        private readonly TextBox _nameTextBox = new TextBox();
        private readonly TextBox _categoryTextBox = new TextBox();
        private readonly TextBox _descriptionTextBox = new TextBox();
        private readonly TextBox _priceTextBox = new TextBox();
        private readonly CheckBox _activeCheckBox = new CheckBox();
        private readonly CheckBox _seasonalCheckBox = new CheckBox();
        public ProductManagementForm()
        {
            InitializeComponent();

            Text = "Product Management";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new System.Drawing.Size(900, 600);

            LoadProducts();
            InitializeProductsGrid();
            DisplayProducts();
        }

        private void LoadProducts()
        {
            DataStore dataStore = new DataStore();

            _products = dataStore.Load<List<Product>>("products.json")
                        ?? new List<Product>();
        }
        private void InitializeProductsGrid()
        {
            _productsGrid.Location = new System.Drawing.Point(20, 20);
            _productsGrid.Size = new System.Drawing.Size(840, 420);
            _productsGrid.ReadOnly = true;
            _productsGrid.AllowUserToAddRows = false;
            _productsGrid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            _productsGrid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            _productsGrid.MultiSelect = false;

            Controls.Add(_productsGrid);
            _refreshProductsButton.Text = "Refresh Products";
            _refreshProductsButton.Location = new System.Drawing.Point(20, 460);
            _refreshProductsButton.Size = new System.Drawing.Size(160, 35);

            Controls.Add(_refreshProductsButton);

            _refreshProductsButton.Click += RefreshProductsButton_Click;
            _addProductButton.Text = "Add Product";
            _addProductButton.Location = new System.Drawing.Point(200, 460);
            _addProductButton.Size = new System.Drawing.Size(160, 35);

            Controls.Add(_addProductButton);
            _deleteProductButton.Text = "Delete Product";
            _deleteProductButton.Location = new System.Drawing.Point(380, 460);
            _deleteProductButton.Size = new System.Drawing.Size(160, 35);

            Controls.Add(_deleteProductButton);

            _deleteProductButton.Click += DeleteProductButton_Click;

            _addProductButton.Click += AddProductButton_Click;
            _backButton.Text = "Back to Admin Console";
            _backButton.Location = new System.Drawing.Point(650, 460);
            _backButton.Size = new System.Drawing.Size(210, 35);

            Controls.Add(_backButton);

            _backButton.Click += (sender, e) => Close();
        }
        private void AddProductButton_Click(object sender, EventArgs e)
        {
            using var form = new AddProductForm();

            if (form.ShowDialog() == DialogResult.OK)
            {
                _products.Add(form.NewProduct);

                DataStore dataStore = new DataStore();
                dataStore.Save("products.json", _products);

                DisplayProducts();

                MessageBox.Show("Product added successfully!");
            }
        }

        private void DisplayProducts()
        {
            _productsGrid.DataSource = null;

            _productsGrid.DataSource = _products.ConvertAll(product => new
            {
                Name = product.Name,
                Category = product.Category,
                Description = product.Description,
                Price = product.Price.ToString("C"),
                Active = product.IsActive,
                Seasonal = product.IsSeasonal
            });
        }
        private void RefreshProductsButton_Click(object sender, EventArgs e)
        {
            LoadProducts();
            DisplayProducts();

            MessageBox.Show("Products refreshed successfully!");
        }
        private void DeleteProductButton_Click(object sender, EventArgs e)
        {
            if (_productsGrid.CurrentRow == null)
            {
                MessageBox.Show("Please select a product first.");
                return;
            }

            int selectedIndex = _productsGrid.CurrentRow.Index;

            Product selectedProduct = _products[selectedIndex];

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete " + selectedProduct.Name + "?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                _products.Remove(selectedProduct);

                DataStore dataStore = new DataStore();
                dataStore.Save("products.json", _products);

                DisplayProducts();

                MessageBox.Show("Product deleted successfully!");
            }
        }
    }
}
