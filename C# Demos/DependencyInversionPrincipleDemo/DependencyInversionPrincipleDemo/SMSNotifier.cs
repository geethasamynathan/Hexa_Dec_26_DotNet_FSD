using System;
using System.Collections.Generic;
using System.Text;

namespace DependencyInversionPrincipleDemo
{
    internal class SMSNotifier : INotifier
    {
        public void Send(string message)
        {

            Console.WriteLine($"SMS : {message} ");
        }
    }
}
