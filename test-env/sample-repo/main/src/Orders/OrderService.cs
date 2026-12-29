using Orders.Events;

namespace Orders;

public class OrderService(OrderCalculator calculator, Action<OrderCreated> publish)
{
    public void Create(Order order)
    {
        if (order.Lines.Count == 0)
            throw new ArgumentException("The order has no lines.", nameof(order));

        publish(new OrderCreated(order.Id, order.CustomerId, calculator.Total(order)));
    }
}
