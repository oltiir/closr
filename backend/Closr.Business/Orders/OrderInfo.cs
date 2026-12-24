namespace Closr.Business.Orders;

/// <summary>A copy of one order with its items, for callers outside the module.</summary>
public record OrderInfo(
    Guid Id,
    int Number,
    Guid CustomerId,
    string Address,
    string Phone,
    OrderStatus Status,
    decimal Total,
    DateTime CreatedAt,
    IReadOnlyList<OrderItemInfo> Items);

/// <summary>One line of an order. UnitPrice is the price at the time of the order.</summary>
public record OrderItemInfo(
    Guid ProductId,
    string Series,
    int Volume,
    int Quantity,
    decimal UnitPrice);
