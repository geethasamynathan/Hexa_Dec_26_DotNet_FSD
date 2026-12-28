using System;
using System.Collections.Generic;
using System.Text;

namespace LiskovSubtitutionPrincipleDemo
{
    internal class FixedDiscount : IDiscount
    {
        public decimal GetDiscount(decimal subtotal)
        {
            return Math.Min(200m, subtotal);
        }
    }
}
