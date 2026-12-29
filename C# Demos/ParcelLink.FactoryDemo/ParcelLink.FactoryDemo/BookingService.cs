using System;
using System.Collections.Generic;
using System.Text;

namespace ParcelLink.FactoryDemo
{
    public class BookingService
    {
        public void BookShipment(string shipmentType)
        {
            if (shipmentType == "Standard")
            {
                StandardShipment shipment = new StandardShipment();
                shipment.Book();
            }
            else if (shipmentType == "Express")
            {
                ExpressShipment shipment = new ExpressShipment();
                shipment.Book();
            }
            else
            {
                Console.WriteLine("Invalid Shipment Type");
            }

        }
    }
}
    
