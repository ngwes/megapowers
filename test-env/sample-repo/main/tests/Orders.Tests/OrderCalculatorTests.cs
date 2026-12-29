namespace Orders.Tests;

public class OrderCalculatorTests
{
    private readonly OrderCalculator _calculator = new();

    private static Order CreateOrder(decimal price, decimal discount = 0) => new()
    {
        Id = "O1",
        CustomerId = "C1",
        Discount = discount,
        Lines = [new OrderLine("Book", 2, price)]
    };

    [Fact]
    public void Total_adds_lines_and_shipping() =>
        Assert.Equal(26.90m, _calculator.Total(CreateOrder(10m)));

    [Fact]
    public void Total_subtracts_the_discount() =>
        Assert.Equal(21.90m, _calculator.Total(CreateOrder(10m, discount: 5m)));
}
