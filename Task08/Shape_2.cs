using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task08
{
    internal class Shape_2 : IComparable
    {
        public string Name { get; set; }
        public double Area { get; set; }

        public Shape_2(string _Name, double _Area)
        {
            Name = _Name; Area = _Area;
        }

        public override string ToString()
        {
            return $" type is {Name}, Area is {Area}";
        }

        public int CompareTo(object obj)
        {
            Shape_2 temp = (Shape_2)obj;
            return Area.CompareTo(temp.Area);
        }
    }
}
