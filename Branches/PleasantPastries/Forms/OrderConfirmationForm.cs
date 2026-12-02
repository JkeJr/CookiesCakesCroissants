using System;
using System.Windows.Forms;
using OliveBranchBakes.Models;

namespace OliveBranchBakes.Forms
{
    public partial class OrderConfirmationForm : Form
    {
        private readonly Order _order;

        public OrderConfirmationForm(Order order)
        {
            InitializeComponent();
            _order = order;

            Text = "Order Confirmation";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new System.Drawing.Size(600, 600);

            Label heading = new Label
            {
                Text = "Order Confirmed!",
                Font = new System.Drawing.Font("Arial", 20, System.Drawing.FontStyle.Bold),
                AutoSize = true,
                Location = new System.Drawing.Point(30, 25)
            };

            Label orderNumber = new Label
            {
                Text = "Order Number: " + _order.Id,
                AutoSize = true,
                Location = new System.Drawing.Point(30, 85)
            };

            Label customer = new Label
            {
                Text = "Customer: " + _order.CustomerName,
                AutoSize = true,
                Location = new System.Drawing.Point(30, 115)
            };

            Label fulfillment = new Label
            {
                Text = "Fulfillment: " + _order.FulfillmentMethod,
                AutoSize = true,
                Location = new System.Drawing.Point(30, 145)
            };

            Label itemsHeading = new Label
            {
                Text = "Items Ordered:",
                Font = new System.Drawing.Font("Arial", 11, System.Drawing.FontStyle.Bold),
                AutoSize = true,
                Location = new System.Drawing.Point(30, 195)
            };

            ListBox itemsList = new ListBox
            {
                Location = new System.Drawing.Point(30, 225),
                Size = new System.Drawing.Size(500, 120)
            };

            foreach (var item in _order.Items)
            {
                itemsList.Items.Add(
                    item.ProductName + " x " + item.Quantity +
                    " - " + item.LineTotal.ToString("C"));
            }

            Label discount = new Label
            {
                Text = "Discount: " + _order.DiscountTotal.ToString("C"),
                AutoSize = true,
                Location = new System.Drawing.Point(30, 370)
            };

            Label subtotal = new Label
            {
                Text = "Subtotal: " + _order.Subtotal.ToString("C"),
                AutoSize = true,
                Location = new System.Drawing.Point(30, 400)
            };

            Label tax = new Label
            {
                Text = "Tax: " + _order.Tax.ToString("C"),
                AutoSize = true,
                Location = new System.Drawing.Point(30, 430)
            };

            Label finalTotal = new Label
            {
                Text = "Order Total: " + _order.Total.ToString("C"),
                Font = new System.Drawing.Font("Arial", 13, System.Drawing.FontStyle.Bold),
                AutoSize = true,
                Location = new System.Drawing.Point(30, 475)
            };

            Controls.Add(heading);
            Controls.Add(orderNumber);
            Controls.Add(customer);
            Controls.Add(fulfillment);
            Controls.Add(itemsHeading);
            Controls.Add(itemsList);
            Controls.Add(discount);
            Controls.Add(subtotal);
            Controls.Add(tax);
            Controls.Add(finalTotal);
        }
    }
}
