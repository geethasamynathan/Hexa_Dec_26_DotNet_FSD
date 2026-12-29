using System;
using System.Collections.Generic;
using System.Text;

namespace ParcelLink.FactoryDemo
{
    public class StandardShipment:IShipment
    {
        public void Book()
        {
            Console.WriteLine("Standard shipment books-Rs.100");
        }
    }
}
