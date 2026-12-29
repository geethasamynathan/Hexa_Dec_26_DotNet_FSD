using System;
using System.Collections.Generic;
using System.Text;

namespace ParcelLink.AdapterDemo
{
    public class FastParcelApi
    {
        public void CreateBooking(string city,int weightGrams)
        {
            Console.WriteLine($"FastParcel booking : {city}");
            Console.WriteLine($"Weight :{weightGrams} grams");
        }
    }
}
