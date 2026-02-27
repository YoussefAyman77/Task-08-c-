using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task08
{
    internal class Rectangle : Shape
    {
        public double Lenght { get; set; }
        public double Width { get; set; }

        public Rectangle(double _Lenght, double _Width)
        {
            Lenght = _Lenght;
            Width = _Width;
        }
        public override double GetArea()
        {
            return Lenght* Width;
        }
    }
}
