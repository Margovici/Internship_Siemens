using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SieMarket.Models
{
    public class Order
    {
        public int Id { get; }
        public Customer Customer { get; }
        public DateTime CreatedAt { get; }
        public List<OrderItem> Items { get; }

        public Order(int id, Customer customer, IEnumerable<OrderItem> items, DateTime? createdAt = null)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id), "Id must be > 0.");

            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            if (items == null)
                throw new ArgumentNullException(nameof(items));

            var itemList = items.ToList();
            if(itemList.Count==0)
                throw new ArgumentException("Order must contain at least one item.", nameof(items));
            
            Id = id;
            Customer = customer;
            Items = itemList;
            CreatedAt = DateTime.UtcNow;
        }

        public decimal GetTotalBeforeDiscount()
        {
            return Items.Sum(i => i.GetLineTotal());
        }

        // Discount
        public decimal GetTotalAfterDiscount()
        {
            decimal total = GetTotalBeforeDiscount();
            if(total > 500m)
                total=total* 0.9m; // 10% discount for orders over $500
            return total;
        }
    }
}
