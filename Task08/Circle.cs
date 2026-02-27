using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task08
{
    internal class Circle : Shape
    {
        public double Radius { get; set; }

        public Circle(double _Radius)
        {
            Radius = _Radius;
        }
        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }
    }
}
