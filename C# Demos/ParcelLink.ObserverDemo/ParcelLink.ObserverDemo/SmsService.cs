using System;
using System.Collections.Generic;
using System.Text;

namespace ParcelLink.ObserverDemo
{
    public class SmsService
    {
        public void SendSMS(string parcelId)
        {
            Console.WriteLine($"SMMS sent for {parcelId}");
        }
    }
}
