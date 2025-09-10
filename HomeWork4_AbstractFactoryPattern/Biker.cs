using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork4_AbstractFactoryPattern
{
    //ProductA3
    class Biker : Driver
    {
        public override void DriverLicense()
        {
            Console.WriteLine("Байкер");
        }
    }
}
