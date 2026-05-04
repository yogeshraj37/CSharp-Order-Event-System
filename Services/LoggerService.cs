using System;

namespace OrderApp.Services
{
    public class LoggerService
    {
        public void LogOrder(Order order)
        {
            Console.WriteLine($"Order {order.OrderId} logged successfully");
        }
    }
}