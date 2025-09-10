using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork4_AbstractFactoryPattern
{
    //AbstractFactory
    abstract class AbstractTaxiFactory
    {
        public abstract Driver CreateDriver(); //ProductA
        public abstract Movement CreateMovement(); //ProductB
    }
}
