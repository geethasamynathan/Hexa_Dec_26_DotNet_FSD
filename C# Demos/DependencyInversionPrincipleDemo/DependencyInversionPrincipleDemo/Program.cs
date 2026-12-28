namespace DependencyInversionPrincipleDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            INotifier emailNotifier = new EmailNotifier();
            OrderService emailService = new OrderService(emailNotifier);
            emailService.PlaceOrder("ORD101");

            INotifier smsNotofier = new SMSNotifier();
            OrderService smsService = new OrderService(smsNotofier);
            smsService.PlaceOrder("ORD102");
            Console.ReadLine();
        }
    }
}
