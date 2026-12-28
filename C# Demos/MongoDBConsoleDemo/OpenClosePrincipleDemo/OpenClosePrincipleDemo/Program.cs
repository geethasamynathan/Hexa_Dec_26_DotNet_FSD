namespace OpenClosePrincipleDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ShippingCalculator calculator = new ShippingCalculator();

            //Console.WriteLine(calculator.Calculate("Standard")); 
            //Console.WriteLine(calculator.Calculate("Express"));

            Checkout checkout = new Checkout();
            
            checkout.PrintShippingCharge(new StandardShipping());
            checkout.PrintShippingCharge(new ExpressShipping());
            checkout.PrintShippingCharge(new PickupShipping());
            Console.ReadLine();
        }
    }
}
