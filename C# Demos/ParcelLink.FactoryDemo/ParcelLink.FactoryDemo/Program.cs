namespace ParcelLink.FactoryDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {

            ShipmentFactory factory = new StandardShipmentFactory();
            factory.PrceossBooking();
            factory = new ExpressShipmentFactory();
            factory.PrceossBooking();
            Console.ReadLine();
        }
    }
}
