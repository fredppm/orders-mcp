namespace Orders;

public class OrdersHandler
{
    private readonly Order? _order;

    public OrdersHandler(Order? order)
    {
        _order = order;
    }

    public Order GetOrder()
    {
        if (_order is null)
            throw new InvalidOperationException("Order is not available.");

        return _order;
    }
}

public record Order(string Id);
