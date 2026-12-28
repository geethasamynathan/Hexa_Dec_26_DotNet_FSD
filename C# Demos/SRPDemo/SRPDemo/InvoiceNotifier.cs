using System;
using System.Collections.Generic;
using System.Text;

namespace SRPDemo
{
    public class InvoiceNotifier
    {
        public void Send(decimal total)
        {
            Console.WriteLine($"Email sent : Invoice Rs: {total}");
        }
    }
}
