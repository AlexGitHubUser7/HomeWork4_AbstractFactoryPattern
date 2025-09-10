using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork4_AbstractFactoryPattern
{
    class RegularTaxi : AbstractTaxiFactory //ConcreteFactory4
    {
        public override Driver CreateDriver()
        {
            return new Racer();
        }
        public override Movement CreateMovement()
        {
            return new Riding();
        }
    }
}
