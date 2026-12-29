using System;
using System.Collections.Generic;
using System.Text;

namespace ParcelLink.FactoryDemo
{
    internal class ExpressShipmentFactory : ShipmentFactory
    {
        public override IShipment CreateShipment()
        {
            return new ExpressShipment();
        }
    }
}
