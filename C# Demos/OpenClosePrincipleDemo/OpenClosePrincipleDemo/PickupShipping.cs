using System;
using System.Collections.Generic;
using System.Text;

namespace OpenClosePrincipleDemo
{
    internal class PickupShipping:IShipping
    {
        public decimal CalculateCharge()
        {
            return 0;
        }
    }
}
