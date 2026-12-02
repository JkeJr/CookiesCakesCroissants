using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace OliveBranchBakes.Forms
{
    public partial class AdminLoginForm : Form
    {
        public AdminLoginForm()
        {
            InitializeComponent();
        }

        private void btnBackHome_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtAdminPassword.Text;

            if (username == "767311" && password == "10115251")
            {
                using var form = new AdminConsoleForm();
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
            else
            {
                MessageBox.Show(
                    "Incorrect username or password. Please try again.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}
