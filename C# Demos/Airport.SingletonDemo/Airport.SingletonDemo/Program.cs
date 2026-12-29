namespace Airport.SingletonDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AirportConfiguration config1 = AirportConfiguration.Instance;
            AirportConfiguration config2 = AirportConfiguration.Instance;
            AirportConfiguration config3 = AirportConfiguration.Instance;
            config1.MaxBaggageWeight = 30;
            Console.WriteLine(config1.MaxBaggageWeight);
            Console.WriteLine(config2.MaxBaggageWeight);
            Console.WriteLine(config3.MaxBaggageWeight);
            Console.WriteLine(ReferenceEquals(config1, config2));
            Console.ReadLine();
        }
    }
}
