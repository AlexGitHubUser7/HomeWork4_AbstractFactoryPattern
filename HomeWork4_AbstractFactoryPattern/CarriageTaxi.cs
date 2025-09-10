using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork4_AbstractFactoryPattern
{
    class CarriageTaxi : AbstractTaxiFactory //ConcreteFActory1
    {
        public override Driver CreateDriver()
        {
            return new Coachman();
        }
        public override Movement CreateMovement()
        {
            return new Galloping();
        }
    }
}
