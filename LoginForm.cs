using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CookiesCakesCroissants
{
    public partial class LoginForm : Form
    {
        private BranchEnums? LoginBranch;

        public LoginForm()
        {
            this.DialogResult = DialogResult.Cancel;
            InitializeComponent();
        }
        public string LoggedInUsername { get; private set; }

        public DialogResult BranchLogin(BranchEnums branch)
        {
            LoginBranch = branch;
            this.ShowDialog();

            return this.DialogResult;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Get the entered username and password.
            string username = txtUserName.Text.Trim();
            string password = txtPassword.Text;

            // Check for empty fields.
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your username and password.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Validate credentials using AdminAccountManager.

            // check if we're logging into a specific branch
            bool success = (LoginBranch == null) ?
                AdminAccountManager.Login(username, password) :                 // if general
                AdminAccountManager.Login(username, password, LoginBranch);     // if specific branch
            if (success)
            {
                MessageBox.Show("Login successful!",
                    "Welcome",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoggedInUsername = username;
                // Return successful authentication to Program.cs.
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Incorrect username or password.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                txtPassword.Clear();
                txtPassword.Focus();

            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblAdmin_Click(object sender, EventArgs e)
        {

        }
    }
}
