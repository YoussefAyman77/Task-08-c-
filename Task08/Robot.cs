using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task08
{
    internal class Robot : IWalkable
    {

        public void walk()
        {
            Console.WriteLine("Robot starts walking");
        }
        void IWalkable.Walk()
        {
            Console.WriteLine("Robot Starts Walking using the interface");
        }
    }
}
