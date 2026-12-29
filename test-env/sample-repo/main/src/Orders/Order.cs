namespace Orders;

public record OrderLine(string Product, int Quantity, decimal UnitPrice);

public class Order
{
    public required string Id { get; init; }
    public required string CustomerId { get; init; }
    public List<OrderLine> Lines { get; init; } = [];

    /// <summary>Discount in euros, applied to the whole order.</summary>
    public decimal Discount { get; init; }
}
