using System;
using System.Drawing;
using System.Windows.Forms;
using OliveBranchBakes.Models;

namespace OliveBranchBakes.Forms
{
    public partial class EditCustomerForm : Form
    {
        private readonly Customer _customer;

        private readonly TextBox _firstNameTextBox = new TextBox();
        private readonly TextBox _lastNameTextBox = new TextBox();
        private readonly TextBox _emailTextBox = new TextBox();
        private readonly TextBox _phoneTextBox = new TextBox();
        private readonly Button _saveButton = new Button();
        private readonly Button _cancelButton = new Button();
        private readonly CheckBox _activeCheckBox = new CheckBox();

        public EditCustomerForm(Customer customer)
        {
            InitializeComponent();

            _customer = customer;

            Text = "Edit Customer";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(500, 500);
            AddLabel("First Name:", 30, 30);
            AddTextBox(_firstNameTextBox, 30, 55);

            AddLabel("Last Name:", 30, 100);
            AddTextBox(_lastNameTextBox, 30, 125);

            AddLabel("Email:", 30, 170);
            AddTextBox(_emailTextBox, 30, 195);

            AddLabel("Phone Number:", 30, 240);
            AddTextBox(_phoneTextBox, 30, 265);

            _activeCheckBox.Text = "Active";
            _activeCheckBox.Location = new Point(30, 315);
            _activeCheckBox.AutoSize = true;
            Controls.Add(_activeCheckBox);

            LoadCustomerInformation();

            _saveButton.Text = "Save Changes";
            _saveButton.Location = new Point(30, 370);
            _saveButton.Size = new Size(150, 40);
            _saveButton.Click += SaveButton_Click;
            Controls.Add(_saveButton);

            _cancelButton.Text = "Cancel";
            _cancelButton.Location = new Point(200, 370);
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
        private void LoadCustomerInformation()
        {
            _firstNameTextBox.Text = _customer.FirstName;
            _lastNameTextBox.Text = _customer.LastName;
            _emailTextBox.Text = _customer.Email;
            _phoneTextBox.Text = _customer.PhoneNumber;
            _activeCheckBox.Checked = _customer.IsActive;
        }
        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_firstNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(_lastNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(_emailTextBox.Text))
            {
                MessageBox.Show(
                    "Please enter the customer's first name, last name, and email.");
                return;
            }

            _customer.FirstName = _firstNameTextBox.Text.Trim();
            _customer.LastName = _lastNameTextBox.Text.Trim();
            _customer.Email = _emailTextBox.Text.Trim();
            _customer.PhoneNumber = _phoneTextBox.Text.Trim();
            _customer.IsActive = _activeCheckBox.Checked;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
