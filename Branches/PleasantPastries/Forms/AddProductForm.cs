using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using OliveBranchBakes.Models;

namespace OliveBranchBakes.Forms
{
    public partial class AddProductForm : Form
    {
        public Product NewProduct { get; private set; }
        private readonly TextBox _nameTextBox = new TextBox();
        private readonly TextBox _categoryTextBox = new TextBox();
        private readonly TextBox _descriptionTextBox = new TextBox();
        private readonly TextBox _priceTextBox = new TextBox();
        private readonly CheckBox _activeCheckBox = new CheckBox();
        private readonly CheckBox _seasonalCheckBox = new CheckBox();
        private readonly Button _saveButton = new Button();
        private readonly Button _cancelButton = new Button();

        public AddProductForm()
        {
            InitializeComponent();

            Text = "Add New Product";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(500, 550);
            AddLabel("Product Name:", 30, 30);
            AddTextBox(_nameTextBox, 30, 55);

            AddLabel("Category:", 30, 100);
            AddTextBox(_categoryTextBox, 30, 125);

            AddLabel("Description:", 30, 170);
            AddTextBox(_descriptionTextBox, 30, 195);

            AddLabel("Price:", 30, 240);
            AddTextBox(_priceTextBox, 30, 265);

            _activeCheckBox.Text = "Active";
            _activeCheckBox.Checked = true;
            _activeCheckBox.AutoCheck = true;
            _activeCheckBox.Enabled = true;
            _activeCheckBox.Location = new Point(30, 315);
            _activeCheckBox.AutoSize = true;
            Controls.Add(_activeCheckBox);

            _seasonalCheckBox.Text = "Seasonal";
            _seasonalCheckBox.Checked = false;
            _seasonalCheckBox.AutoCheck = true;
            _seasonalCheckBox.Enabled = true;
            _seasonalCheckBox.Location = new Point(150, 315);
            _seasonalCheckBox.AutoSize = true;
            Controls.Add(_seasonalCheckBox);

            _saveButton.Text = "Save Product";
            _saveButton.Location = new Point(30, 380);
            _saveButton.Size = new Size(150, 40);
            _saveButton.Click += SaveButton_Click;
            Controls.Add(_saveButton);

            _cancelButton.Text = "Cancel";
            _cancelButton.Location = new Point(200, 380);
            _cancelButton.Size = new Size(150, 40);
            _cancelButton.Click += (sender, e) => Close();
            Controls.Add(_cancelButton);
        }
        private void AddLabel(string text, int x, int y)
        {
            Label label = new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true
            };

            Controls.Add(label);
        }

        private void AddTextBox(TextBox textBox, int x, int y)
        {
            textBox.Location = new Point(x, y);
            textBox.Size = new Size(400, 25);

            Controls.Add(textBox);
        }
        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_nameTextBox.Text) ||
                string.IsNullOrWhiteSpace(_categoryTextBox.Text))
            {
                MessageBox.Show("Please enter a product name and category.");
                return;
            }

            if (!decimal.TryParse(
                _priceTextBox.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal price) || price < 0)
            {
                MessageBox.Show("Please enter a valid price.");
                return;
            }

            NewProduct = new Product
            {
                Name = _nameTextBox.Text.Trim(),
                Category = _categoryTextBox.Text.Trim(),
                Description = _descriptionTextBox.Text.Trim(),
                Price = price,
                IsActive = _activeCheckBox.Checked,
                IsSeasonal = _seasonalCheckBox.Checked
            };

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
