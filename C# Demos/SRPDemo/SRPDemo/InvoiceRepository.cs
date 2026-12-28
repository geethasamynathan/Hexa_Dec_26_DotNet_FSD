using System;
using System.Collections.Generic;
using System.Text;

namespace SRPDemo
{
    public class InvoiceRepository
    {
        public void Save(decimal total)
        {
            Console.WriteLine($"Invoice saved : Rs : {total}");
        }

       
    }
}
