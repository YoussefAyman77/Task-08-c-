using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task08
{
    internal class Bike : IVehicle
    {
        public void StartEngine()
        {
            Console.WriteLine("Starting Bike Engine");
        }

        public void StopEngine()
        {
            Console.WriteLine("Stoppig Bike Engine");
        }
    }
}
