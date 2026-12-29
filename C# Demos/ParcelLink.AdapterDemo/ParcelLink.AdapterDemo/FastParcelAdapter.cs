using System;
using System.Collections.Generic;
using System.Text;

namespace ParcelLink.AdapterDemo
{
    internal class FastParcelAdapter:ICourierService
    {
        private readonly FastParcelApi _api;
        public FastParcelAdapter(FastParcelApi api)
        {
            _api = api;
        }
        public void BookShipment(string city,int weightKg)
        {
            if (weightKg <= 0)
            {
                throw new ArgumentException("Weight must be Positive.");

            }
            int weightGrams = checked(weightKg * 1000);
            _api.CreateBooking(city,weightGrams);
        }

    }
}
