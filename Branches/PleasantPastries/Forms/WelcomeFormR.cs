using CookiesCakesCroissants;
using OliveBranchBakes.Forms;

namespace OliveBranchBakes
{
    public partial class WelcomeFormR : Form
    {
        public WelcomeFormR()
        {
            this.FormClosed += new FormClosedEventHandler(Form1_FormClosed);
            InitializeComponent();
        }
        void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            GroupAdminConsoleForm.globalAdminForm.Show();
        }

        private void btnBrowseBakery_Click(object sender, EventArgs e)
        {
            using var form = new CustomerOrderForm();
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

        private void btnCustomerAccount_Click(object sender, EventArgs e)
        {
            using var form = new AccountForm();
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

        private void btnAdministrator_Click(object sender, EventArgs e)
        {
            using var form = new AdminLoginForm();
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
