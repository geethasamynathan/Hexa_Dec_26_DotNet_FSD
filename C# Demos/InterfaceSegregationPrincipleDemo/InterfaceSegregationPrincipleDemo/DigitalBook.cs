using System;
using System.Collections.Generic;
using System.Text;

namespace InterfaceSegregationPrincipleDemo
{
    internal class DigitalBook :IPayment,IDigitalDelivery
    {
        public void GenerateDownload()
        {
            Console.WriteLine("Download link generated");
        }



        public void ProcessPayment()
        {
            Console.WriteLine($"Digital book payment successful");
        }


    }
}
