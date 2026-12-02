using System.Security.Cryptography;
using OliveBranchBakes.Models;

namespace OliveBranchBakes.Services;

public sealed class DalyAccountService
{
    private readonly List<DalyCustomer> _customers;
    private readonly List<DalyCustomerAccount> _accounts;
    public DalyAccountService(List<DalyCustomer> customers, List<DalyCustomerAccount> accounts)
    { _customers = customers; _accounts = accounts; }

    public (DalyCustomer customer, DalyCustomerAccount account) CreateAccount(string name, string email, string phone, string password)
    {
        name = name.Trim(); email = email.Trim(); phone = phone.Trim();
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Please enter your name.");
        if (!email.Contains('@') || email.StartsWith('@') || email.EndsWith('@')) throw new ArgumentException("Please enter a valid email address.");
        if (string.IsNullOrWhiteSpace(phone)) throw new ArgumentException("Please enter a phone number.");
        if (password.Length < 8 || !password.Any(char.IsDigit)) throw new ArgumentException("Password must be at least 8 characters and contain a number.");
        if (_accounts.Any(a => string.Equals(a.Email, email, StringComparison.OrdinalIgnoreCase))) throw new ArgumentException("An account already exists for that email.");
        var customer = new DalyCustomer { Name = name, Email = email, Phone = phone };
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 150_000, HashAlgorithmName.SHA256, 32);
        var account = new DalyCustomerAccount { CustomerId = customer.Id, Email = email, PasswordSalt = Convert.ToBase64String(salt), PasswordHash = Convert.ToBase64String(hash) };
        _customers.Add(customer); _accounts.Add(account); return (customer, account);
    }

    public DalyCustomer? SignIn(string email, string password)
    {
        var account = _accounts.FirstOrDefault(a => string.Equals(a.Email, email.Trim(), StringComparison.OrdinalIgnoreCase));
        if (account is null) return null;
        try
        {
            var salt = Convert.FromBase64String(account.PasswordSalt);
            var expected = Convert.FromBase64String(account.PasswordHash);
            var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, 150_000, HashAlgorithmName.SHA256, expected.Length);
            return CryptographicOperations.FixedTimeEquals(actual, expected) ? _customers.FirstOrDefault(c => c.Id == account.CustomerId) : null;
        }
        catch (FormatException) { return null; }
    }
}
