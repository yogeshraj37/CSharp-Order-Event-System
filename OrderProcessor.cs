using System;

namespace OrderApp
{
    // Delegate Definition
    public delegate void OrderPlacedHandler(Order order);

    public class OrderProcessor
    {
        // Event using Delegate
        public event OrderPlacedHandler OnOrderPlaced;

        public void ProcessOrder(Order order)
        {
            Console.WriteLine($"Order Placed: {order.OrderId}");

            // Null-safe Event Invocation
            OnOrderPlaced?.Invoke(order);
        }
    }
}