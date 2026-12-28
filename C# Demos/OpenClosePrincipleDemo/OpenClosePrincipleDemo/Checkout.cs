using System;
using System.Collections.Generic;
using System.Text;

namespace OpenClosePrincipleDemo
{
    internal class Checkout
    {
        public void PrintShippingCharge(IShipping shipping)
        {
            decimal charge = shipping.CalculateCharge();
            Console.WriteLine($"Shipping Charge :Rs : {charge}");
        }
    }
}
