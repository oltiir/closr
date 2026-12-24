using Closr.Data.Orders;

namespace Closr.Tests.Orders;

/// <summary>Keeps orders in a list and changes the stock of the given products, like the real one.</summary>
public class InMemoryOrderRepository(InMemoryProductRepository products) : IOrderRepository
{
    public List<Order> Orders { get; } = [];

    public bool TryCreate(Order order, out Product? missing)
    {
        missing = order.Items
            .GroupBy(i => i.ProductId)
            .OrderBy(lines => lines.Key)
            .Select(lines => (Product: products.Get(lines.Key)!, Quantity: lines.Sum(i => i.Quantity)))
            .FirstOrDefault(needed => needed.Product.Stock < needed.Quantity).Product;

        if (missing is not null)
        {
            return false;
        }

        foreach (var item in order.Items)
        {
            item.Product = products.Get(item.ProductId)!;
            item.Product.Stock -= item.Quantity;
        }

        order.Number = Orders.Select(o => o.Number).DefaultIfEmpty(1046).Max() + 1;
        Orders.Add(order);
        return true;
    }

    public Order? Get(Guid id) => Orders.FirstOrDefault(o => o.Id == id);

    public IReadOnlyList<Order> List(OrderState? state) =>
        NewestFirst(Orders.Where(o => state is null || o.Status == state));

    public IReadOnlyList<Order> ListByCustomer(Guid customerId) =>
        NewestFirst(Orders.Where(o => o.CustomerId == customerId));

    public bool HandToCourier(Guid id) => Move(id, OrderState.Confirmed, OrderState.WithCourier);

    public bool MarkDelivered(Guid id) => Move(id, OrderState.WithCourier, OrderState.Delivered);

    public bool MarkRefusedAndReturnStock(Guid id)
    {
        if (!Move(id, OrderState.WithCourier, OrderState.Refused))
        {
            return false;
        }

        foreach (var item in Get(id)!.Items)
        {
            products.Get(item.ProductId)!.Stock += item.Quantity;
        }

        return true;
    }

    private bool Move(Guid id, OrderState from, OrderState to)
    {
        var order = Get(id);
        if (order is null || order.Status != from)
        {
            return false;
        }

        order.Status = to;
        return true;
    }

    private static List<Order> NewestFirst(IEnumerable<Order> orders) =>
        orders.OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Number).ToList();
}
