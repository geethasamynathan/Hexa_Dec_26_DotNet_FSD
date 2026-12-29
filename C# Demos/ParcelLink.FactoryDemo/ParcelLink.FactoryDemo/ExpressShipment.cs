using System;
using System.Collections.Generic;
using System.Text;

namespace ParcelLink.FactoryDemo
{
    public class ExpressShipment:IShipment
    {
        public void Book()
        {
            Console.WriteLine("Express shipment Booked :Rs: 250");

        }
    }
}
