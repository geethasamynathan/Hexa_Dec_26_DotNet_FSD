using System;
using System.Collections.Generic;
using System.Text;

namespace ParcelLink.ObserverDemo
{
    public class TrackingService
    {
        public void UpdateStatus(string parcelId)
        {
            Console.WriteLine($"Tracking Updated for  {parcelId}");
        }
    }
}
