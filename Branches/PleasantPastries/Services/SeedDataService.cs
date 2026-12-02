
using OliveBranchBakes.Models;

namespace OliveBranchBakes.Services
{
    public class SeedDataService
    {
        private readonly DataStore _dataStore;

        public SeedDataService(DataStore dataStore)
        {
            _dataStore = dataStore;
        }


        public void SaveSeedData()
        {
            if (_dataStore.Load<List<Product>>("products.json") == null)
            {
                _dataStore.Save("products.json", SeedData.CreateProducts());
            }

            if (_dataStore.Load<List<Customer>>("customers.json") == null)
            {
                _dataStore.Save("customers.json", SeedData.CreateCustomers());
            }

            if (_dataStore.Load<List<Order>>("orders.json") == null)
            {
                List<Product> products =
                    _dataStore.Load<List<Product>>("products.json")
                    ?? SeedData.CreateProducts();

                List<Customer> customers =
                    _dataStore.Load<List<Customer>>("customers.json")
                    ?? SeedData.CreateCustomers();

                _dataStore.Save(
                    "orders.json",
                    SeedData.CreateOrders(products, customers));
            }

            if (_dataStore.Load<AppSettings>("settings.json") == null)
            {
                _dataStore.Save("settings.json", SeedData.CreateSettings());
            }
        }


        public List<Product> LoadProducts()
        {
            return _dataStore.Load<List<Product>>("products.json")
                ?? new List<Product>();
        }

        public List<Customer> LoadCustomers()
        {
            return _dataStore.Load<List<Customer>>("customers.json")
                ?? new List<Customer>();
        }

        public List<Order> LoadOrders()
        {
            return _dataStore.Load<List<Order>>("orders.json")
                ?? new List<Order>();
        }

        public AppSettings LoadSettings()
        {
            return _dataStore.Load<AppSettings>("settings.json")
                ?? SeedData.CreateSettings();
        }
    }
}
