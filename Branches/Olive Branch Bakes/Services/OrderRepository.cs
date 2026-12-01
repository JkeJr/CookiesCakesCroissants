using System.Text.Json;
using System.Text.Json.Serialization;
using OliveBranchBakes.Models;

namespace OliveBranchBakes.Services;

public sealed class OrderRepository
{
    private readonly string _folder;
    private readonly JsonSerializerOptions _options = new() { WriteIndented = true, Converters = { new JsonStringEnumConverter() } };
    public OrderRepository(string? folder = null)
    {
        _folder = folder ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OliveBranchBakes");
        Directory.CreateDirectory(_folder);
    }
    private string PathFor(string file) => Path.Combine(_folder, file);
    public List<T> Load<T>(string fileName)
    { 
        var path = PathFor(fileName);
        if (!File.Exists(path)) return new List<T>();
        try { return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), _options) ?? new List<T>(); }
        catch (JsonException) { throw new InvalidDataException($"The saved data file '{fileName}' is damaged. Keep a backup and restore a valid copy."); }
    }
    public void Save<T>(string fileName, List<T> data)
    {
        Directory.CreateDirectory(_folder);
        var temp = PathFor(fileName + ".tmp");
        File.WriteAllText(temp, JsonSerializer.Serialize(data, _options));
        File.Move(temp, PathFor(fileName), true);
    }
    public List<Order> LoadOrders() => Load<Order>("orders.json");
    public void SaveOrders(List<Order> orders) => Save("orders.json", orders);
    public List<Customer> LoadCustomers() => Load<Customer>("customers.json");
    public void SaveCustomers(List<Customer> customers) => Save("customers.json", customers);
    public List<CustomerAccount> LoadAccounts() => Load<CustomerAccount>("accounts.json");
    public void SaveAccounts(List<CustomerAccount> accounts) => Save("accounts.json", accounts);
    public List<BakeryProduct> LoadProducts() => Load<BakeryProduct>("menu.json");
    public void SaveProducts(List<BakeryProduct> products) => Save("menu.json", products);
}
