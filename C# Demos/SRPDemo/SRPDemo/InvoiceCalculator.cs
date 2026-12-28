using System;
using System.Collections.Generic;
using System.Text;

namespace SRPDemo
{
    public class InvoiceCalculator
    {
        public decimal CalculateTotal(decimal price, int quantity)
        {
            decimal subtotal = price * quantity;
            decimal serviceCharge = subtotal * 0.05m;
            return subtotal + serviceCharge;
        }

    }
       
    
}
