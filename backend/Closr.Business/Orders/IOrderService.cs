using Closr.Business.Customers;

namespace Closr.Business.Orders;

/// <summary>
/// The only way into the Orders module, for the API and for the Inbox module.
/// The full specification is in SAD section 5.4.2.
/// </summary>
public interface IOrderService
{
    /// <summary>Returns the volume with its price and stock, or null if the shop does not sell it.</summary>
    ProductInfo? GetProductInfo(string series, int volume);

    /// <summary>Returns every series name in the catalogue once, in alphabetical order.</summary>
    IReadOnlyList<string> ListSeries();

    /// <summary>Returns the whole catalogue, including the volumes that are sold out.</summary>
    IReadOnlyList<ProductInfo> ListProducts();

    /// <summary>Adds a new volume to the catalogue. The same volume cannot be added twice.</summary>
    ProductInfo AddProduct(string series, int volume, decimal price, int stock);

    /// <summary>Changes the price and the number of copies of a volume. Existing orders keep their price.</summary>
    ProductInfo UpdateProduct(Guid productId, decimal price, int stock);

    /// <summary>Creates a confirmed order and takes its products out of the stock.</summary>
    /// <exception cref="OutOfStockException">A product does not have enough stock.</exception>
    /// <exception cref="RiskNotAcknowledgedException">
    /// The customer is risky and <paramref name="riskAcknowledged"/> is false.
    /// </exception>
    OrderInfo CreateOrder(
        Guid customerId,
        IReadOnlyList<OrderLine> lines,
        string address,
        string phone,
        bool riskAcknowledged);

    /// <summary>Moves a confirmed order to WithCourier.</summary>
    void HandToCourier(Guid orderId);

    /// <summary>
    /// Closes an order that is with the courier. A refused parcel goes back to the stock. Customers is told the result.
    /// </summary>
    void RecordDelivery(Guid orderId, DeliveryOutcome outcome);

    /// <summary>Returns the order's status, or null if the order does not exist.</summary>
    OrderStatus? GetOrderStatus(Guid orderId);

    /// <summary>Returns the orders in one status, or all of them, newest first.</summary>
    IReadOnlyList<OrderInfo> ListOrders(OrderStatus? status);

    /// <summary>Returns one customer's orders, newest first.</summary>
    IReadOnlyList<OrderInfo> FindOrdersByCustomer(Guid customerId);
}
