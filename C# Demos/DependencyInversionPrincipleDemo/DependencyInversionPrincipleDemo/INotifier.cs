using System;
using System.Collections.Generic;
using System.Text;

namespace DependencyInversionPrincipleDemo
{
    internal interface INotifier
    {
        void Send(string message);
    }
}
