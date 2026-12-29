using System;
using System.Collections.Generic;
using System.Text;

namespace ParcelLink.FactoryDemo
{
  public  abstract class ShipmentFactory
    {
       public  abstract IShipment CreateShipment();
        public void PrceossBooking()
        {
            IShipment shipment = CreateShipment();
            shipment.Book();
        }
    }
}
