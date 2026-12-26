using Closr.Business.Customers;
using Closr.Business.Orders;

namespace Closr.Tests.Fakes;

/// <summary>
/// An IOrderService without a database, for tests of the modules that call Orders.
/// A test fills Products and Orders, and the lookups answer from them.
/// </summary>
public class FakeOrderService : IOrderService
{
    public List<ProductInfo> Products { get; } = [];

    public List<OrderInfo> Orders { get; } = [];

    public ProductInfo? GetProductInfo(string series, int volume) =>
        Products.FirstOrDefault(p => p.Series == series && p.Volume == volume);

    public IReadOnlyList<string> ListSeries() =>
        Products.Select(p => p.Series).Distinct().Order().ToList();

    public IReadOnlyList<ProductInfo> ListProducts() =>
        Products.OrderBy(p => p.Series).ThenBy(p => p.Volume).ToList();

    public OrderStatus? GetOrderStatus(Guid orderId) =>
        Orders.FirstOrDefault(o => o.Id == orderId)?.Status;

    public IReadOnlyList<OrderInfo> ListOrders(OrderStatus? status) =>
        Orders.Where(o => status is null || o.Status == status)
            .OrderByDescending(o => o.CreatedAt).ToList();

    public IReadOnlyList<OrderInfo> FindOrdersByCustomer(Guid customerId) =>
        Orders.Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.CreatedAt).ToList();

    public ProductInfo AddProduct(string series, int volume, decimal price, int stock) =>
        throw new NotSupportedException("FakeOrderService only answers lookups.");

    public ProductInfo UpdateProduct(Guid productId, decimal price, int stock) =>
        throw new NotSupportedException("FakeOrderService only answers lookups.");

    // Only the orders page changes orders, and its rules are tested on the real OrderService.
    public OrderInfo CreateOrder(
        Guid customerId, IReadOnlyList<OrderLine> lines, string address, string phone, bool riskAcknowledged) =>
        throw new NotSupportedException("FakeOrderService only answers lookups.");

    public void HandToCourier(Guid orderId) =>
        throw new NotSupportedException("FakeOrderService only answers lookups.");

    public void RecordDelivery(Guid orderId, DeliveryOutcome outcome) =>
        throw new NotSupportedException("FakeOrderService only answers lookups.");
}
