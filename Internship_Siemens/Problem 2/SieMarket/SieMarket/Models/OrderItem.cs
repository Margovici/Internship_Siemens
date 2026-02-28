using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SieMarket.Models
{
    public class OrderItem
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPriceAtPurchase { get; set; }

        public OrderItem(string productName, int quantity, decimal unitPriceAtPurchase)
        {
            if (string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("Product name cannot be null or empty.", nameof(productName));
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));
            if (unitPriceAtPurchase < 0)
                throw new ArgumentException("Unit price at purchase cannot be negative.", nameof(unitPriceAtPurchase));
            ProductName = productName;
            Quantity = quantity;
            UnitPriceAtPurchase = unitPriceAtPurchase;
        }
        public decimal GetLineTotal()
        {
            return Quantity * UnitPriceAtPurchase;
        }

    }
}
