using System;
using System.Collections.Generic;
using System.Windows.Forms;
using OliveBranchBakes.Models;
using OliveBranchBakes.Services;

namespace OliveBranchBakes
{
    public static class PieCapacityTest
    {
        public static void Run()
        {
            Product pie = new Product
            {
                Name = "Apple Pie",
                Category = "Pies",
                Price = 22.00m
            };

            List<Product> products = new List<Product>
            {
                pie
            };

            DateTime pickupDate = DateTime.Today.AddDays(3);

            List<Order> orders = new List<Order>
            {
                new Order
                {
                    PickupDateTime = pickupDate,
                    Status = "Received",
                    Items = new List<OrderItem>
                    {
                        new OrderItem
                        {
                            ProductId = pie.Id,
                            ProductName = pie.Name,
                            UnitPrice = pie.Price,
                            Quantity = 12
                        }
                    }
                }
            };

            PieCapacityService service = new PieCapacityService();

            bool acceptsOne = service.CanAcceptPieOrder(
            orders, products, pickupDate, 1);

            MessageBox.Show(
            "12 pies already ordered.\n\n" +
            "Request 1 pie: " +
            (acceptsOne ? "Accepted" : "Rejected") +
            "\nRemaining capacity: " +
            service.GetRemainingPieCapacity(
            orders, products, pickupDate),
            "Pie Capacity Test");
        }
    }
}

