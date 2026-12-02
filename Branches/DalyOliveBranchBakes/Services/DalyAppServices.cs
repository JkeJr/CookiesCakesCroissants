using OliveBranchBakes.Models;

namespace OliveBranchBakes.Services;

/// <summary>Application-level services shared by the Windows Forms screens.</summary>
public static class DalyAppServices
{
    public static DalyOrderRepository Repository { get; } = new();
    public static DalyPricingService Pricing { get; } = new();
    public static DalySchedulingService Scheduling { get; } = new();
    public static DalyMenuService Menu { get; } = new(Repository);
    public static DalyOrderService Orders { get; } = new(Repository, Pricing, Scheduling);
    public static List<DalyCustomer> Customers { get; private set; } = Repository.LoadCustomers();
    public static List<DalyCustomerAccount> Accounts { get; private set; } = Repository.LoadAccounts();
    public static DalyAccountService Account { get; private set; } = new(Customers, Accounts);
    public static DalyCustomer? SignedInCustomer { get; set; }
    static DalyAppServices()
    {
        // Merge required Phase 3 seed items into existing Phase 2 menu data instead of
        // only seeding when the file is empty. This makes new assigned items appear
        // for users who already have a saved menu.json, without deleting their products.
        var savedProducts = Repository.LoadProducts();
        var seedProducts = DalyMenuService.CreateSeedMenu();
        if (savedProducts.Count == 0)
        {
            Repository.SaveProducts(seedProducts);
        }
        else
        {
            var existingNames = new HashSet<string>(savedProducts.Select(p => p.Name.Trim()), StringComparer.OrdinalIgnoreCase);
            foreach (var seed in seedProducts)
            {
                if (!existingNames.Contains(seed.Name.Trim())) savedProducts.Add(seed);
            }
            // Repair the P1 classification for any existing cookie/muffin products.
            foreach (var product in savedProducts)
            {
                if (product.Category.Equals("Cookies", StringComparison.OrdinalIgnoreCase) ||
                    product.Category.Equals("Muffins", StringComparison.OrdinalIgnoreCase) ||
                    product.Name.Contains("cookie", StringComparison.OrdinalIgnoreCase) ||
                    product.Name.Contains("muffin", StringComparison.OrdinalIgnoreCase))
                    product.IsCookieOrMuffin = true;
            }
            Repository.SaveProducts(savedProducts);
        }
        RefreshAccounts();
    }
    public static void RefreshAccounts()
    {
        Customers = Repository.LoadCustomers(); Accounts = Repository.LoadAccounts(); Account = new DalyAccountService(Customers, Accounts);
    }
    public static (DalyCustomer customer, DalyCustomerAccount account) CreateAccount(string name, string email, string phone, string password)
    {
        RefreshAccounts(); var result = Account.CreateAccount(name, email, phone, password);
        Repository.SaveCustomers(Customers); Repository.SaveAccounts(Accounts); SignedInCustomer = result.customer; return result;
    }
    public static DalyCustomer? SignIn(string email, string password)
    {
        RefreshAccounts(); SignedInCustomer = Account.SignIn(email, password); return SignedInCustomer;
    }
}
