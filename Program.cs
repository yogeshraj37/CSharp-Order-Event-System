using OrderApp;
using OrderApp.Services;

class Program
{
    static void Main()
    {
        OrderProcessor processor = new OrderProcessor();

        EmailService emailService = new EmailService();
        SMSService smsService = new SMSService();
        LoggerService loggerService = new LoggerService();

        // Subscribe Multiple Handlers
        processor.OnOrderPlaced += emailService.SendEmail;
        processor.OnOrderPlaced += smsService.SendSMS;
        processor.OnOrderPlaced += loggerService.LogOrder;

        Order order = new Order
        {
            OrderId = 101,
            CustomerName = "Yogesh",
            Amount = 2500
        };

        processor.ProcessOrder(order);

        Console.WriteLine("\n--- Unsubscribing SMS Service ---\n");

        // Unsubscribe Example
        processor.OnOrderPlaced -= smsService.SendSMS;

        Order secondOrder = new Order
        {
            OrderId = 102,
            CustomerName = "Raj",
            Amount = 3500
        };

        processor.ProcessOrder(secondOrder);
    }
}