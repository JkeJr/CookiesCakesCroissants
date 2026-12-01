using OliveBranchBakes.Services;
namespace OliveBranchBakes.Forms;
public sealed class CustomerAccountForm : BakeryForm
{
    private readonly TextBox _name=new(),_email=new(),_phone=new(),_password=new(){UseSystemPasswordChar=true};
    public CustomerAccountForm() : base("Customer login / Account","Sign in or create an account to keep your order history.")
    {
        Heading("Sign in",18,Olive);Field("Email",_email);Field("Password",_password);ActionButton("Sign in",SignIn);
        Heading("Create an account",18,Olive);Field("Full name",_name);Field("Email address",new TextBox());
        // Use a separate set of account fields so signing in remains independent.
        var createEmail=(TextBox)Body.Controls[Body.Controls.Count-1];Field("Phone",_phone);Field("Create password (8+ characters and at least one number)",new TextBox{UseSystemPasswordChar=true});
        var createPassword=(TextBox)Body.Controls[Body.Controls.Count-1];ActionButton("Create account",()=>Create(createEmail.Text,createPassword.Text));
        if (AppServices.SignedInCustomer is { } c)
        {
            Note($"Currently signed in as {c.Name} ({c.Email}).");

            Heading("My Previous Orders", 18, Olive);

            var orders = AppServices.Orders.GetCustomerHistory(c.Id);

            if (orders.Count == 0)
            {
                Note("You haven't placed any orders yet.");
            }
            else
            {
                foreach (var order in orders)
                {
                    Note(
                        $"Order: {order.ConfirmationNumber}\n" +
                        $"Date: {order.OrderedAt:g}\n" +
                        $"Pickup: {order.PickupAt:g}\n" +
                        $"Total: {order.Total:C}\n" +
                        $"Status: {order.Status}"
                    );
                }
            }
        }
        ActionButton("View Order History", ViewHistory);
        ActionButton("Continue to ordering",()=>Visit(()=>new CustomerOrderForm()),true);Back();
    }
    private void SignIn(){var c=AppServices.SignIn(_email.Text,_password.Text);if(c is null){MessageBox.Show(this,"Email or password was not recognized.");return;}MessageBox.Show(this,$"Welcome back, {c.Name}! You are signed in.");}
    private void Create(string email,string password){try{var result=AppServices.CreateAccount(_name.Text,email,_phone.Text,password);MessageBox.Show(this,$"Account created for {result.customer.Name}. You are now signed in.");}catch(ArgumentException ex){MessageBox.Show(this,ex.Message,"Check account details");}}
    private void ViewHistory()
    {
        var customer = AppServices.SignedInCustomer;

        if (customer == null)
        {
            MessageBox.Show(this, "Please sign in first.");
            return;
        }

        var orders = AppServices.Orders.GetCustomerHistory(customer.Id);

        if (orders.Count == 0)
        {
            MessageBox.Show(this, "You haven't placed any orders yet.");
            return;
        }

        var history = string.Join(
            Environment.NewLine + Environment.NewLine,
            orders.Select(order =>
                $"Order: {order.ConfirmationNumber}\n" +
                $"Date: {order.OrderedAt:g}\n" +
                $"Pickup: {order.PickupAt:g}\n" +
                $"Status: {order.Status}\n" +
                $"Items: {string.Join(", ", order.Items.Select(item => $"{item.ProductName} x{item.Quantity}"))}"
            )
        );

        MessageBox.Show(this, history, "My Order History");
    }
}
