using System;
using System.Collections.Generic;
using System.Linq;
using OliveBranchBakes.Models;

namespace OliveBranchBakes.Services
{
    public class ShoppingCartService
    {
        private static readonly List<OrderItem> _items = new();

        private readonly PricingService _pricingService =
            new PricingService();

        public List<OrderItem> GetItems()
        {
            return _items;
        }

        public void AddProduct(Product product, int quantity)
        {
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product));
            }

            if (quantity <= 0)
            {
                throw new ArgumentException(
                    "Quantity must be greater than zero.");
            }

            OrderItem? existingItem = _items.FirstOrDefault(
                item => item.ProductId == product.Id);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;

                // Recalculate the discount using the new quantity.
                existingItem.DiscountAmount =
                    _pricingService.CalculateP1Discount(
                        product, existingItem.Quantity);
            }
            else
            {
                OrderItem newItem = new OrderItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    UnitPrice = product.Price,
                    Quantity = quantity
                };

                // Calculate the initial discount.
                newItem.DiscountAmount =
                    _pricingService.CalculateP1Discount(
                        product, quantity);

                _items.Add(newItem);
            }
        }

        public void RemoveProduct(Guid productId)
        {
            OrderItem? item = _items.FirstOrDefault(
                item => item.ProductId == productId);

            if (item != null)
            {
                _items.Remove(item);
            }
        }

        public decimal CalculateSubtotal()
        {
            return _items.Sum(item => item.LineTotal);
        }

        public void ClearCart()
        {
            _items.Clear();
        }
    }
}
