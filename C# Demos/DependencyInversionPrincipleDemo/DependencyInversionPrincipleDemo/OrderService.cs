using System;
using System.Collections.Generic;
using System.Text;

namespace DependencyInversionPrincipleDemo
{
    internal class OrderService
    {
        private readonly INotifier _notifier;
        public OrderService(INotifier notifier)
        {
            _notifier = notifier;
        }
        public void PlaceOrder(string orderId)
        {
            Console.WriteLine($"Order {orderId} placed successfully");
            _notifier.Send($"Order {orderId} confirmed.");
        }
    }
}
