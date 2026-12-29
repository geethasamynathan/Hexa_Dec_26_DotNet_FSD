using System;
using System.Collections.Generic;
using System.Text;

namespace ParcelLink.FactoryDemo
{
    public class StandardShipmentFactory:ShipmentFactory
    {
        public override IShipment CreateShipment()
        {
            return new StandardShipment();
        }
    }
}
