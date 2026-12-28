using System;
using System.Collections.Generic;
using System.Text;

namespace OpenClosePrincipleDemo
{
    internal class StandardShipping:IShipping
    {
        public decimal CalculateCharge()
        {
            return 50;
        }
    }

}
