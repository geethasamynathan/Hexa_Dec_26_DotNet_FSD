namespace ParcelLink.ObserverDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Shipmentservice shipment=new Shipmentservice();
            SmsService sms = new SmsService();
            TrackingService tracking = new TrackingService();
            FinanceService finance = new FinanceService();
            EmailService email=new  EmailService();
            shipment.ParcelDelivered += sms.SendSMS;
            shipment.ParcelDelivered += tracking.UpdateStatus;
            shipment.ParcelDelivered += finance.ClosePayment;
            shipment.ParcelDelivered += email.SendEmail;
            shipment.MarkDelivered("PL201");
            Console.ReadLine();
        }
    }
}
