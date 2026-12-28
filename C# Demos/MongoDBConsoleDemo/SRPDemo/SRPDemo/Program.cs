namespace SRPDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {

            InvoiceCalculator invoice = new InvoiceCalculator();
        
            InvoiceRepository repository = new InvoiceRepository();
            InvoiceNotifier notifier = new InvoiceNotifier();
            decimal total = invoice.CalculateTotal(500, 3);
            repository.Save(total);
            notifier.Send(total);
            Console.ReadLine();
        }
    }
}
