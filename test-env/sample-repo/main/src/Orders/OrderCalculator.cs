namespace Orders;

public class OrderCalculator
{
    public const decimal ShippingCost = 6.90m;

    public decimal Subtotal(Order order)
    {
        decimal tot = 0;
        for (int i = 0; i < order.Lines.Count; i++)
        {
            var l = order.Lines[i];
            tot = tot + (l.Quantity * l.UnitPrice);
        }
        return tot;
    }

    public decimal Total(Order order)
    {
        // TODO: reuse Subtotal
        decimal x = 0;
        foreach (var l in order.Lines)
        {
            x += l.Quantity * l.UnitPrice;
        }
        x = x - order.Discount;
        if (x < 0) { x = 0; }
        return x + ShippingCost;
    }
}
