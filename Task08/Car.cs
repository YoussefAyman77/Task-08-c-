using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task08
{
    internal class Car : IVehicle
    {
        public void StartEngine()
        {
            Console.WriteLine("Starting Car Engine");
        }

        public void StopEngine()
        {
            Console.WriteLine("Stoppig Car Engine");
        }
    }
}
