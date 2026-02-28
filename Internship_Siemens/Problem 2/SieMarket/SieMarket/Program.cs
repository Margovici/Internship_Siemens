using System;
using System.Collections.Generic;
using SieMarket.Models;
using SieMarket.Services;

class Program
{
    static void Main()
    {
        // 1) 10 customers
        var names = new List<string>
        {
            "Maria", "Andrei", "Ioana", "Vlad", "Ana",
            "Paul", "Radu", "Daria", "Teo", "Alex"
        };

        var customers = new List<Customer>();
        for (int i = 0; i < names.Count; i++)
        {
            customers.Add(new Customer(i + 1, names[i]));
        }

        // 2) Orders
        var orders = new List<Order>();

        orders.Add(new Order(1, customers[0], new List<OrderItem> // Maria
        {
            new OrderItem("Milk", 10, 10m),
            new OrderItem("Coffee", 5, 60m)
        }));

        orders.Add(new Order(2, customers[0], new List<OrderItem> // Maria
        {
            new OrderItem("Bread", 20, 8m),
            new OrderItem("Cheese", 7, 50m)
        }));

        orders.Add(new Order(3, customers[1], new List<OrderItem> // Andrei
        {
            new OrderItem("Coffee", 10, 60m) // peste 500 (discount)
        }));

        orders.Add(new Order(4, customers[2], new List<OrderItem> // Ioana
        {
            new OrderItem("Milk", 30, 10m),
            new OrderItem("Chocolate", 15, 15m) //(discount)
        }));

        orders.Add(new Order(5, customers[3], new List<OrderItem> // Vlad
        {
            new OrderItem("Bread", 10, 8m),
            new OrderItem("Chocolate", 10, 15m)
        }));

        orders.Add(new Order(6, customers[4], new List<OrderItem> // Ana
        {
            new OrderItem("Parmezan", 6, 150m) //(discount)
        }));

        orders.Add(new Order(7, customers[0], new List<OrderItem> // Maria
        {
            new OrderItem("Pasta", 5, 15m),
            new OrderItem("Parmezan", 3, 150m)
        }));


        // 3) test
        Console.WriteLine("=== Orders Totals ===");
        foreach (var o in orders)
        {
            Console.WriteLine(
                $"Order #{o.Id} | {o.Customer.Name} | Before: {o.GetTotalBeforeDiscount()} | After: {o.GetTotalAfterDiscount()}"
            );
        }

        // 2.3 - top spender
        decimal maxSpent;
        Customer topCustomer = OrderAnalytics.GetTopSpender(orders, out maxSpent);

        Console.WriteLine();
        Console.WriteLine("=== Top spender ===");
        Console.WriteLine($"Customer: {topCustomer.Name} | Total spent: {maxSpent}");

        // 2.4 - popular products
        Console.WriteLine();
        Console.WriteLine("=== 2.4 Popular products ===");

        var popularProducts = OrderAnalytics.GetPopularProducts(orders);

        foreach (var p in popularProducts)
        {
            Console.WriteLine($"{p.ProductName} -> {p.TotalQuantitySold}");
        }


    }
}