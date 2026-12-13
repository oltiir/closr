using Closr.Data.Orders;

namespace Closr.Business.Orders;

/// <summary>The rules of the Orders module, behind <see cref="IOrderService"/>.</summary>
public class OrderService(IProductRepository products, IOrderRepository orders) : IOrderService
{
    public ProductInfo? GetProductInfo(string series, int volume)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(series);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(volume);

        var product = products.Find(series, volume);
        return product is null ? null : ToInfo(product);
    }

    public IReadOnlyList<string> ListSeries() => products.ListSeries();

    public IReadOnlyList<ProductInfo> ListProducts() => products.List().Select(ToInfo).ToList();

    // Needs ICustomerService.IsRisky from the Customers module.
    public OrderInfo CreateOrder(
        Guid customerId, IReadOnlyList<OrderLine> lines, string address, string phone, bool riskAcknowledged) =>
        throw new NotImplementedException();

    public void HandToCourier(Guid orderId) => throw new NotImplementedException();

    public OrderStatus? GetOrderStatus(Guid orderId)
    {
        var order = orders.Get(orderId);
        return order is null ? null : ToStatus(order.Status);
    }

    public IReadOnlyList<OrderInfo> ListOrders(OrderStatus? status) =>
        orders.List(status is null ? null : ToState(status.Value)).Select(ToInfo).ToList();

    public IReadOnlyList<OrderInfo> FindOrdersByCustomer(Guid customerId) =>
        orders.ListByCustomer(customerId).Select(ToInfo).ToList();

    private static ProductInfo ToInfo(Product product) =>
        new(product.Id, product.Series, product.Volume, product.Price, product.Stock,
            product.PhotoUrl, product.PostUrl);

    private static OrderInfo ToInfo(Order order) =>
        new(order.Id, order.Number, order.CustomerId, order.Address, order.Phone,
            ToStatus(order.Status), order.Total, order.CreatedAt, order.Items.Select(ToInfo).ToList());

    private static OrderItemInfo ToInfo(OrderItem item)
    {
        var product = item.Product
            ?? throw new InvalidOperationException($"Order item {item.Id} was read without its product.");

        return new(item.ProductId, product.Series, product.Volume, item.Quantity, item.UnitPrice);
    }

    private static OrderStatus ToStatus(OrderState state) => state switch
    {
        OrderState.Confirmed => OrderStatus.Confirmed,
        OrderState.WithCourier => OrderStatus.WithCourier,
        OrderState.Delivered => OrderStatus.Delivered,
        OrderState.Refused => OrderStatus.Refused,
        _ => throw new ArgumentOutOfRangeException(nameof(state), state, null)
    };

    private static OrderState ToState(OrderStatus status) => status switch
    {
        OrderStatus.Confirmed => OrderState.Confirmed,
        OrderStatus.WithCourier => OrderState.WithCourier,
        OrderStatus.Delivered => OrderState.Delivered,
        OrderStatus.Refused => OrderState.Refused,
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
    };
}
