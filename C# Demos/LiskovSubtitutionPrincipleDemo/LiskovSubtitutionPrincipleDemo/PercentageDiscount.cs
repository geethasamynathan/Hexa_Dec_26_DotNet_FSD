using System;
using System.Collections.Generic;
using System.Text;

namespace LiskovSubtitutionPrincipleDemo
{
    internal class PercentageDiscount : IDiscount
    {
        public decimal GetDiscount(decimal subtotal)
        {
            return subtotal * 0.10m;
        }
    }
}
