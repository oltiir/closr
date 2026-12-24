namespace Closr.Data.Orders;

/// <summary>
/// Reads and writes orders. An order and its stock change are saved together or not at all.
/// The operations that change the state return false when the order is not in the state they start from.
/// </summary>
public interface IOrderRepository
{
    /// <summary>
    /// Saves a new order and takes its items out of the stock. When a product lacks stock, nothing is
    /// saved, the result is false and <paramref name="missing"/> is that product.
    /// </summary>
    bool TryCreate(Order order, out Product? missing);

    Order? Get(Guid id);

    /// <summary>Returns the orders in one state, or all of them, newest first.</summary>
    IReadOnlyList<Order> List(OrderState? state);

    /// <summary>Returns one customer's orders, newest first.</summary>
    IReadOnlyList<Order> ListByCustomer(Guid customerId);

    /// <summary>Confirmed to WithCourier.</summary>
    bool HandToCourier(Guid id);

    /// <summary>WithCourier to Delivered.</summary>
    bool MarkDelivered(Guid id);

    /// <summary>WithCourier to Refused. The items go back to the stock.</summary>
    bool MarkRefusedAndReturnStock(Guid id);
}
