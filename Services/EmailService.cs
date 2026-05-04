using System;

namespace OrderApp.Services
{
    public class EmailService
    {
        public void SendEmail(Order order)
        {
            Console.WriteLine($"Email sent to {order.CustomerName} for Order {order.OrderId}");
        }
    }
}