using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork4_AbstractFactoryPattern
{
    //ProductB4
    class Riding : Movement
    {
        public override void Move()
        {
            Console.WriteLine("Едет");
        }
    }
}
