namespace Orders;

public record Order(string Id, string Status);

public interface IOrderRepository
{
    Order? FindById(string orderId);
}

public class OrdersHandler(IOrderRepository repository)
{
    public Order GetOrder(string orderId)
    {
        if (orderId is null)
            throw new ArgumentNullException(nameof(orderId));

        var order = repository.FindById(orderId);

        if (order is null)
            throw new InvalidOperationException($"Order '{orderId}' was not found.");

        return order;
    }
}

