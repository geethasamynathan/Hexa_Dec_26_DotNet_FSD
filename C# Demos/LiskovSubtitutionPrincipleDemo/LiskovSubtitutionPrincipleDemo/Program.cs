namespace LiskovSubtitutionPrincipleDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Checkout checkout = new Checkout();
            checkout.PrintTotal(150, new PercentageDiscount());
            checkout.PrintTotal(150, new FixedDiscount());

            Console.ReadLine();
        }
    }
}
