using System;
using System.Collections.Generic;
using System.Text;

namespace InterfaceSegregationPrincipleDemo
{
    internal class PhysicalBook : IPayment, IPhysicalDelivery
    {
        public void PackBook()
        {
            Console.WriteLine("Book Packed");
        }

        public void ProcessPayment()
        {
            Console.WriteLine("Physical book payment successful");
        }

        public void ShipBook()
        {
            Console.WriteLine("Book Shipped");
        }
    }
}
