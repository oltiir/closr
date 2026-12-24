namespace Closr.Data.Orders;

/// <summary>
/// The stored form of the order's status. This layer cannot use OrderStatus from Closr.Business,
/// so OrderService converts between the two.
/// </summary>
public enum OrderState
{
    Confirmed,
    WithCourier,
    Delivered,
    Refused
}
