namespace Closr.Business.Orders;

/// <summary>
/// Where an order is: Confirmed, then WithCourier, then Delivered or Refused (SAD 2.6.3).
/// </summary>
public enum OrderStatus
{
    Confirmed,
    WithCourier,
    Delivered,
    Refused
}
