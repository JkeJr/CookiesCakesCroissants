//using OliveBranchBakes;

using OliveBranchBakes;
using OliveBranchBakes.Forms;
using System.Runtime.CompilerServices;

namespace CookiesCakesCroissants
{
    public partial class GroupAdminConsoleForm : Form
    {
        public static GroupAdminConsoleForm globalAdminForm;
        private Branch User;

        public GroupAdminConsoleForm()
        {
            globalAdminForm = this;
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = new LoginForm().BranchLogin(BranchEnums.SconesNSweets, User);
            if (result == DialogResult.OK)
            {
                this.Hide();
                new OliveBranchBakes.PayesWelcomeForm().Show();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult result = new LoginForm().BranchLogin(BranchEnums.PleasantPastries, User);
            if (result == DialogResult.OK)
            {
                this.Hide();
                new WelcomeFormR().Show();
            }
        }

        private void btnDaly_Click(object sender, EventArgs e)
        {
            DialogResult result = new LoginForm().BranchLogin(BranchEnums.DalyOliveBranchBakes, User);
            if (result == DialogResult.OK)
            {
                this.Hide();
                new DalyWelcomeForm().Show();
            }
        }

        public void SetUser(Branch branchUser)
        {
            this.User = branchUser;
            lblUserName.Text = $"Welcome, {User.Username}";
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

                DialogResult result = MessageBox.Show("Before you can access, login is required", "Login Required", 
                                                        MessageBoxButtons.OKCancel);
                if (result != DialogResult.OK)
                {
                    this.Close();
                    return;
                }

                using (LoginForm login = new LoginForm())
                {
                    DialogResult loginResult = login.ShowDialog(this);

                    if (loginResult == DialogResult.OK)
                    {
                        SetUser(login.LoggedInUser);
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
