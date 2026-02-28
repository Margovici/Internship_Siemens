using System;
using System.Collections.Generic;
using SieMarket.Models;

namespace SieMarket.Services
{
    public static class OrderAnalytics
    {
        //2.3 - top spender
        public static Customer GetTopSpender(List<Order> orders, out decimal maxSpent)
        {
            if (orders == null)
                throw new ArgumentNullException(nameof(orders));

            if (orders.Count == 0)
                throw new ArgumentException("Orders list is empty.", nameof(orders));

            var totalsByCustomerId = new Dictionary<int, decimal>();
            var customersById = new Dictionary<int, Customer>();

            foreach (var o in orders)
            {
                int id = o.Customer.Id;
                customersById[id] = o.Customer;

                decimal orderTotal = o.GetTotalAfterDiscount(); // final total after discount

                if (totalsByCustomerId.ContainsKey(id))
                    totalsByCustomerId[id] += orderTotal;
                else
                    totalsByCustomerId[id] = orderTotal;
            }

            maxSpent = -1m;
            int topId = -1;

            foreach (var entry in totalsByCustomerId)
            {
                if (entry.Value > maxSpent)
                {
                    maxSpent = entry.Value;
                    topId = entry.Key;
                }
            }

            return customersById[topId];
        }

        //2.4 - product popularity
        public static List<ProductSales> GetPopularProducts(List<Order> orders)
        {
            if (orders == null)
                throw new ArgumentNullException(nameof(orders));

            var totalsByProduct = new Dictionary<string, int>();  // name+quantity sold

            foreach (var o in orders)
            {
                foreach (var item in o.Items)
                {
                    string name = item.ProductName;
                    int qty = item.Quantity;

                    if (totalsByProduct.ContainsKey(name))
                        totalsByProduct[name] += qty;
                    else
                        totalsByProduct[name] = qty;
                }
            }

            var result = new List<ProductSales>();
            foreach (var entry in totalsByProduct)
            {
                result.Add(new ProductSales
                {
                    ProductName = entry.Key,
                    TotalQuantitySold = entry.Value
                });
            }

            // sort by quantity sold descending
            result.Sort((a, b) => b.TotalQuantitySold.CompareTo(a.TotalQuantitySold));

            return result;
        }

    }
}