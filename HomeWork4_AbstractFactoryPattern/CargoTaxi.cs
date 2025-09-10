using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork4_AbstractFactoryPattern
{
    class CargoTaxi : AbstractTaxiFactory //ConcreteFactory2
    {
        public override Driver CreateDriver()
        {
            return new Trucker();
        }
        public override Movement CreateMovement()
        {
            return new Dragging();
        }
    }
}
