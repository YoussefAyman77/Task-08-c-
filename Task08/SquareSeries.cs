using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task08
{
    internal class SquareSeries : IShapeSeries
    {

        public int Length { get; set; }
        public int CurrentShapeArea { get; set; }

        public SquareSeries()
        {
            Length = CurrentShapeArea = 1;
        }

        public void GetNextArea()
        {
            Length++;
            CurrentShapeArea = Length * Length;
        }

        public void ResetSeries()
        {
            Length = 1;
        }
    }
}
