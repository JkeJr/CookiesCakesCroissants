//using OliveBranchBakes;

using OliveBranchBakes;
using OliveBranchBakes.Forms;
using System.Runtime.CompilerServices;

namespace CookiesCakesCroissants
{
    public partial class GroupAdminConsoleForm : Form
    {
        public static GroupAdminConsoleForm globalAdminForm;

        public GroupAdminConsoleForm()
        {
            globalAdminForm = this;
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = new LoginForm().BranchLogin(BranchEnums.SconesNSweets);
            if (result == DialogResult.OK)
            {
                this.Hide();
                new OliveBranchBakes.PayesWelcomeForm().Show();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult result = new LoginForm().BranchLogin(BranchEnums.PleasantPastries);
            if (result == DialogResult.OK)
            {
                this.Hide();
                new WelcomeFormR().Show();
            }
        }

        private void btnDaly_Click(object sender, EventArgs e)
        {
            DialogResult result = new LoginForm().BranchLogin(BranchEnums.DalyOliveBranchBakes);
            if (result == DialogResult.OK)
            {
                this.Hide();
                new DalyWelcomeForm().Show();
            }
        }

        public void SetUsername(string username)
        {
            lblUserName.Text = $"Welcome, {username}";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show
                (
                 "Are you sure you want to log out?",
                 "Confirm Logout",
                  MessageBoxButtons.YesNo,
                  MessageBoxIcon.Question
                );

            if (confirm == DialogResult.Yes)
            {
                lblUserName.Text = "";

                using (AdminChecker checker = new AdminChecker())
                {
                    DialogResult result = checker.ShowDialog(this);

                    if (result != DialogResult.OK)
                    {
                        this.Close();
                        return;
                    }
                }

                using (LoginForm login = new LoginForm())
                {
                    DialogResult result = login.ShowDialog(this);

                    if (result == DialogResult.OK)
                    {
                        SetUsername(login.LoggedInUsername);
                    }
                    else
                    {
                        this.Close();
                    }
                }
            }
        }
    }
}
