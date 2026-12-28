namespace InterfaceSegregationPrincipleDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PhysicalBook physicalBook = new PhysicalBook();
            physicalBook.ProcessPayment();
            physicalBook.PackBook();
            physicalBook.ShipBook();

            DigitalBook digitalBook = new DigitalBook();
            digitalBook.ProcessPayment();
            digitalBook.GenerateDownload();
        }
    }
}
