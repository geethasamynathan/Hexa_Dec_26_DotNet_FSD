using System;
using System.Collections.Generic;
using System.Text;

namespace ParcelLink.ObserverDemo
{
    public class Shipmentservice
    {
        public event Action<string>? ParcelDelivered;
        public void MarkDelivered(string parcelId)
        {
            Console.WriteLine($"{parcelId} delivered successfully.");
           ParcelDelivered?.Invoke(parcelId);
        }

      
    }
}
