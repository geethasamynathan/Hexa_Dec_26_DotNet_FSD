using System;
using System.Collections.Generic;
using System.Text;

namespace LiskovSubtitutionPrincipleDemo
{
    internal class Checkout
    {
        public void PrintTotal(decimal subtotal,IDiscount discountPolicy)
        {
            if (subtotal < 0)
            {
                throw new ArgumentException("Subtotl cannot be negative");
            }
            decimal discount = discountPolicy.GetDiscount(subtotal);
            decimal payable = subtotal - discount;

            Console.WriteLine($"Subtotal : Rs .{subtotal:0.00}");
            Console.WriteLine($"Discount: Rs.{discount:0.00}");
            Console.WriteLine($"Payable: Rs. {payable:0.00}");

        }
    }
}
