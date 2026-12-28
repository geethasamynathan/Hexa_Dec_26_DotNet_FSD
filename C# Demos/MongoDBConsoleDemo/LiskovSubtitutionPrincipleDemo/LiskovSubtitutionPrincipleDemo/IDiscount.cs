using System;
using System.Collections.Generic;
using System.Text;

namespace LiskovSubtitutionPrincipleDemo
{
    internal interface IDiscount
    {
        decimal GetDiscount(decimal subtotal);
    }
}
