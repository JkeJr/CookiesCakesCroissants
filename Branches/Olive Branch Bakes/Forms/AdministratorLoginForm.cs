namespace OliveBranchBakes.Forms;
public sealed class AdministratorLoginForm : BakeryForm
{
    public AdministratorLoginForm() : base("Administrator login", "A little sweetness, simply ordered.")
    {
        Field("Administrator email", new TextBox());
Field("Password", new TextBox { UseSystemPasswordChar = true });
Note("No authentication is implemented. Preview opens sample administrator content only.");
ActionButton("Preview administrator console", () => Visit(() => new AdministratorConsoleForm()));
Back();
    }
}
