using Orders.Events;

namespace Orders.Tests;

public class OrderServiceTests
{
    [Fact]
    public void Create_publishes_the_event_with_the_amount()
    {
        OrderCreated? published = null;
        var service = new OrderService(new OrderCalculator(), e => published = e);

        service.Create(new Order { Id = "O1", CustomerId = "C1", Lines = [new OrderLine("Book", 1, 10m)] });

        Assert.Equal(new OrderCreated("O1", "C1", 16.90m), published);
    }
}
