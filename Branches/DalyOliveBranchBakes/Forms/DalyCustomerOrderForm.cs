using OliveBranchBakes.Models;
using OliveBranchBakes.Services;

namespace OliveBranchBakes.Forms;
public sealed class DalyCustomerOrderForm : DalyBakeryForm
{
    private readonly List<(DalyBakeryProduct Product, int Quantity)> _cart = new();
    private readonly ComboBox _product = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _category = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Button _addToCartButton = new()
    {
        Text = "Add to cart",
        Width = 620,
        Height = 50,
        BackColor = Color.FromArgb(85, 107, 65),
        ForeColor = Color.White,
        FlatStyle = FlatStyle.Flat
    };
    private readonly NumericUpDown _quantity = new() { Minimum = 1, Maximum = 24, Value = 1 };
    private readonly DataGridView _grid = new() { ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, Height = 190, Width = 650, RowHeadersVisible = false };
    private readonly Label _subtotal = new() { AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold) };
    private readonly Label _cartCount = new() { AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
    private readonly DateTimePicker _pickup = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "dddd, MMMM d, yyyy h:mm tt", Value = DateTime.Now.AddDays(2), MinDate = DateTime.Today.AddDays(1) };
    private readonly TextBox _name = new(), _email = new(), _phone = new(), _notes = new() { Multiline = true, Height = 65 };
    public DalyCustomerOrderForm() : base("Create your bakery order", "Browse our menu, build your cart, and choose a pickup date.")
    {
        if (DalyAppServices.SignedInCustomer is { } customer) { _name.Text = customer.Name; _email.Text = customer.Email; _phone.Text = customer.Phone; }
        Field("Full name", _name); Field("Email", _email); Field("Phone", _phone);
        Heading("Choose your treats", 18, Olive);

        _category.Width = 620;
        _category.MinimumSize = new Size(0, 44);
        _category.Items.Add("All Categories");

        var categories = DalyAppServices.Repository.LoadProducts()
            .Select(p => p.Category)
            .Distinct()
            .OrderBy(c => c);

        foreach (var category in categories)
        {
            _category.Items.Add(category);
        }

        _category.SelectedIndex = 0;
        _category.SelectedIndexChanged += (_, _) => RefreshAvailableProducts();

        Field("Choose a category", _category);

        _product.DisplayMember = nameof(DalyBakeryProduct.Name);
        _product.Width = 620; _product.MinimumSize = new Size(0, 44);
        RefreshAvailableProducts();
        _pickup.ValueChanged += (_, _) => RefreshAvailableProducts();
        Field("Available bakery item", _product); Field("Quantity", _quantity);
        _addToCartButton.Click += (_, _) => AddToCart();
        Body.Controls.Add(_addToCartButton); 
        Heading("Your cart", 18, Olive);
        Body.Controls.Add(_cartCount);
        _grid.Columns.Add("Item", "Item"); _grid.Columns.Add("Qty", "Qty"); _grid.Columns.Add("Unit", "Unit price"); _grid.Columns.Add("Total", "Line total"); Body.Controls.Add(_grid); Body.Controls.Add(_subtotal);
        ActionButton("Remove selected cart line", RemoveSelected, true);
        ActionButton("Clear cart", ClearCart, true);
        Note("Pickup must be scheduled at least 24 hours ahead and within the next 30 days. The bakery is closed on Thanksgiving and Christmas Day.");
        Field("Pickup date and time", _pickup);
        Field("Order notes / allergies (enter None if none)", _notes);
        ActionButton("Review order and checkout", Checkout);
        ActionButton("Customer login / account", () => Visit(() => new DalyCustomerAccountForm()), true); Back(); RefreshCart();
    }
    private void RefreshAvailableProducts()
    {
        var selectedName = (_product.SelectedItem as DalyBakeryProduct)?.Name;

        var available = DalyAppServices.Menu
            .GetAvailableProducts(DateOnly.FromDateTime(_pickup.Value))
            .ToList();

        if (_category.SelectedItem is string selectedCategory &&
            selectedCategory != "All Categories")
        {
            available = available
                .Where(p => p.Category == selectedCategory)
                .ToList();
        }

        _product.DataSource = null;
        _product.DataSource = available;
        _product.DisplayMember = nameof(DalyBakeryProduct.Name);

        if (selectedName is not null)
        {
            var index = available.FindIndex(p =>
                string.Equals(p.Name, selectedName, StringComparison.OrdinalIgnoreCase));

            if (index >= 0)
                _product.SelectedIndex = index;
        }

        _addToCartButton.Enabled = available.Count > 0;

        if (available.Count == 0)
        {
            _product.Text = "No items available. Select All Categories to browse the full menu.";
        }
    }

    private void AddToCart()
    {
        if (_product.SelectedItem is not DalyBakeryProduct item) { MessageBox.Show(this,"Please choose an available menu item."); return; }
        var qty=(int)_quantity.Value; var existing=_cart.FindIndex(x=>x.Product.Id==item.Id);
        var newQty=qty+(existing>=0?_cart[existing].Quantity:0); var limit=DalyAppServices.SignedInCustomer is null?6:24;
        if(newQty>limit){MessageBox.Show(this, DalyAppServices.SignedInCustomer is null?"Guests may order up to 6 of each item. Sign in to raise your limit to 24.":"Signed-in customers may order up to 24 of each item.");return;}
        if(existing>=0)_cart[existing]= (item,newQty); else _cart.Add((item,qty)); RefreshCart();
    }
    private void RemoveSelected()
    {
        if
            (_grid.CurrentRow is null)return; 
        var index=_grid.CurrentRow.Index;
        if
            (index>=0&&index<_cart.Count)
        {
            _cart.RemoveAt(index);
            RefreshCart();
        }
    }
    private void ClearCart()
    {
        if (_cart.Count == 0)
            return;

        var result = MessageBox.Show(
            this,
            "Are you sure you want to clear your cart?",
            "Clear Cart",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result == DialogResult.Yes)
        {
            _cart.Clear();
            RefreshCart();
        }
    }
    private void RefreshCart()
    {
        _grid.Rows.Clear();
        var totalItems = _cart.Sum(x => x.Quantity);
        _cartCount.Text = $"Cart: {_cart.Count} different products, {totalItems} total items";
        if (_cart.Count == 0)
        {
            _cartCount.Text = "Your cart is empty. Add some delicious treats to get started!";
        }
        foreach (var line in _cart)
            _grid.Rows.Add(line.Product.Name, line.Quantity, line.Product.Price.ToString("C"), (line.Product.Price * line.Quantity).ToString("C"));
        var items = _cart.Select(x => new DalyOrderItem
        {
            ProductId = x.Product.Id,
            ProductName = x.Product.Name,
            Quantity = x.Quantity,
            UnitPriceAtOrder = x.Product.Price,
            IsCookieOrMuffin = x.Product.IsCookieOrMuffin || x.Product.Category.Equals("Cookies", StringComparison.OrdinalIgnoreCase) || x.Product.Category.Equals("Muffins", StringComparison.OrdinalIgnoreCase)
        }).ToList();
        var subtotal = items.Sum(x => x.LineTotal);
        var discount = DalyAppServices.Pricing.CalculateDiscount(items);
        _subtotal.Text = $"Subtotal: {subtotal:C}    Baker's dozen discount: -{discount:C}    After discount: {subtotal - discount:C}";
    }
    private void Checkout()
    {
        if(_cart.Count==0){MessageBox.Show(this,"Your cart is empty. Add at least one item.");return;}
        if(string.IsNullOrWhiteSpace(_name.Text)||string.IsNullOrWhiteSpace(_email.Text)||!_email.Text.Contains('@')||string.IsNullOrWhiteSpace(_phone.Text)){MessageBox.Show(this,"Enter your name, a valid email address, and phone number.");return;}
        using var summary=new DalyOrderSummaryForm(_cart.ToList(),_name.Text.Trim(),_email.Text.Trim(),_phone.Text.Trim(),_pickup.Value,_notes.Text);summary.ShowDialog(this);
    }
}
