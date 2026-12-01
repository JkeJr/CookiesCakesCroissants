namespace OliveBranchBakes.Forms;
public sealed class WelcomeForm : BakeryForm
{
    public WelcomeForm() : base("Welcome to our kitchen", "A little sweetness, simply ordered.")
    {
        Heading("Made with care. Shared with love.", 18, Olive);
        ActionButton("Start a guest order", () => Visit(() => new CustomerOrderForm()));
        ActionButton("Customer login / Create account", () => Visit(() => new CustomerAccountForm()));
        ActionButton("Administrator", () => MessageBox.Show(this, "Coming in Phase 4.")); 
        ActionButton("Exit", Close, true);
    }
}
