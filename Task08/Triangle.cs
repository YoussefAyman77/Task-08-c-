using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task08
{
    internal class Triangle : GeometricShape
    {
        public override double Perimeter
        {
            get { return 2.0 * (Dimension1 + Dimension2); }
        }

        public Triangle(double _Dimension1, double _Dimension2):base(_Dimension1, _Dimension2)
        {
        }


        public override double CalculateArea()
        {
            return 0.5 * Dimension1 * Dimension2;
        }
    }
}
