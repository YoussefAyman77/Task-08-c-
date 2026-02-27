using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task08
{
    internal class Product : IComparable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        public Product(int _Id, string _Name, decimal _Price)
        {
            Id = _Id;
            Name = _Name;
            Price = _Price;
        }

        public override string ToString() {
            return ($"id i {Id} , name is {Name} , price is {Price}");
        }

        public int CompareTo(object obj)
        {
            Product p = (Product)obj;
            return Price.CompareTo(p.Price);
        }
    }
}
