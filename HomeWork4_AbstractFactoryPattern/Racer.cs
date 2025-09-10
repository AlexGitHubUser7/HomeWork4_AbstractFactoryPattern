using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork4_AbstractFactoryPattern
{
    //ProductA4
    class Racer : Driver
    {
        public override void DriverLicense()
        {
            Console.WriteLine("Гонщик");
        }
    }
}
