using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork4_AbstractFactoryPattern
{
    //ProductB2
    class Dragging : Movement
    {
        public override void Move()
        {
            Console.WriteLine("Тащится");
        }
    }
}
