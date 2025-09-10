using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork4_AbstractFactoryPattern
{
    class MotoTaxi : AbstractTaxiFactory //ConcreteFactory3
    {
        public override Driver CreateDriver()
        {
            return new Biker();
        }
        public override Movement CreateMovement()
        {
            return new Rushing();
        }
    }
}
