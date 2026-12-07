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
    }
}
