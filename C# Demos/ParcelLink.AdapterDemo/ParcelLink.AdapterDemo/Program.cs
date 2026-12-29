namespace ParcelLink.AdapterDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
           FastParcelApi externalAPi=new FastParcelApi();
            ICourierService courier=new FastParcelAdapter(externalAPi);
            BookingService booking = new BookingService(courier);
            booking.BookShipment("Mumbai", 4);
            Console.ReadLine();
        }
    }
}
