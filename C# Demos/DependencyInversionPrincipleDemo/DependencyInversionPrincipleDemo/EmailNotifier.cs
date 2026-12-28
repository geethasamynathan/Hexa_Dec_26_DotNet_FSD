using System;
using System.Collections.Generic;
using System.Text;

namespace DependencyInversionPrincipleDemo
{
    internal class EmailNotifier:INotifier
    {
        public void Send(string message)
        {
            Console.WriteLine($"Email : {message} ");
        }
    }
}
