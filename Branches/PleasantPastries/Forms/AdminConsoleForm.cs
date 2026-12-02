
using System;
using System.Windows.Forms;

namespace OliveBranchBakes.Forms
{
    public partial class AdminConsoleForm : Form
    {
        public AdminConsoleForm()
        {
            InitializeComponent();

            btnManageOrders.Click += btnManageOrders_Click;
            btnManagerProducts.Click += btnManagerProducts_Click;
            btnManageCustomers.Click += btnManageCustomers_Click;
        }

        private void btnBackHome_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnManageOrders_Click(object sender, EventArgs e)
        {
            using var form = new OrderManagementForm();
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

        private void btnManagerProducts_Click(object sender, EventArgs e)
        {
            using var form = new ProductManagementForm();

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
        private void btnManageCustomers_Click(object sender, EventArgs e)
        {
            using var form = new CustomerManagementForm();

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
