using System;
using System.Collections.Generic;
using System.Text;

namespace ParcelLink.AdapterDemo
{
    public class BookingService
    {private readonly ICourierService _courier;
        public BookingService(ICourierService courier)
        {
            _courier = courier;
        }
        public void BookShipment(string city, int weightKg)
        {
            _courier.BookShipment(city, weightKg);
            Console.WriteLine("Shipment sucessfully registerd.");

        }
    }
}
