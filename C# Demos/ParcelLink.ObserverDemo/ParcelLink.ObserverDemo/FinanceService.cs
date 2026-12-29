using System;
using System.Collections.Generic;
using System.Text;

namespace ParcelLink.ObserverDemo
{
    public class FinanceService
    {
        public void ClosePayment(string parcelId)
        {
            Console.WriteLine($"Payment closed for {parcelId}");
        }
    }
}
