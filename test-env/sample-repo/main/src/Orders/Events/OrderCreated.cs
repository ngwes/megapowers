namespace Orders.Events;

/// <summary>Published when an order is created. The billing and warehouse services read it.</summary>
public record OrderCreated(string OrderId, string CustomerId, decimal Amount);
