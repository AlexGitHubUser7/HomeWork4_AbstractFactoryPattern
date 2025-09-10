using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork4_AbstractFactoryPattern
{
    //ProductB3
    class Rushing : Movement
    {
        public override void Move()
        {
            Console.WriteLine("Мчится");
        }
    }
}
