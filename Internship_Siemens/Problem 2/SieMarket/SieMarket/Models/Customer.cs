using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SieMarket.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Customer(int id, string name)
        {
            if(id<=0)
                throw new ArgumentException("Customer ID must be greater than zero.", nameof(id));
            if(string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Customer name cannot be null or empty.", nameof(name));
            Id = id;
            Name = name;

        }
        public override string ToString() => Name;

    }
}
