using System;
using System.Collections.Generic;
using System.Text;

namespace OpenClosePrincipleDemo
{
    internal class ExpressShipping : IShipping
    {
        public decimal CalculateCharge()
        {
            return 100;
        }
    }
}
