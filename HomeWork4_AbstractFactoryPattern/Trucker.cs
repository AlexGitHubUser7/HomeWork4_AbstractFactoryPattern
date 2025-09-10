using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork4_AbstractFactoryPattern
{
    //ProductA2
    class Trucker : Driver
    {
        public override void DriverLicense()
        {
            Console.WriteLine("Дальнобойщик");
        }
    }
}
