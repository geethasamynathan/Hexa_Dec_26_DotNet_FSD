using System;
using System.Collections.Generic;
using System.Text;

namespace Airport.SingletonDemo
{
    public sealed class AirportConfiguration
    {
        private static readonly AirportConfiguration _instance = new AirportConfiguration();
        private AirportConfiguration()
        {

        }
        public static AirportConfiguration Instance
        {
            get { return _instance; }
        }
        public string AirportName { get; set; } = "Chennai Airpirt";
        public int MaxBaggageWeight { get; set; } = 25;
    }
}
