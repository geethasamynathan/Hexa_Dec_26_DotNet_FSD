using System;
using System.Collections.Generic;
using System.Text;

namespace ParcelLink.ObserverDemo
{
    public class EmailService
    {
        public void SendEmail(string parcelId)
        {
            Console.WriteLine($"Email sent for  {parcelId}");
        }
    }
}
