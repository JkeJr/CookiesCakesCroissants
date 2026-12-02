using CookiesCakesCroissants;

namespace OliveBranchBakes.Forms;
public sealed class DalyWelcomeForm : DalyBakeryForm
{
    public DalyWelcomeForm() : base("Welcome to our kitchen", "A little sweetness, simply ordered.")
    {
        Heading("Made with care. Shared with love.", 18, Olive);
        ActionButton("Start a guest order", () => Visit(() => new DalyCustomerOrderForm()));
        ActionButton("Customer login / Create account", () => Visit(() => new DalyCustomerAccountForm()));
        ActionButton("Administrator", () => MessageBox.Show(this, "Coming in Phase 4."));
        ActionButton("Exit", () =>
        {
            this.Close();
            GroupAdminConsoleForm.globalAdminForm.Show();
        }, true);
    }
}
