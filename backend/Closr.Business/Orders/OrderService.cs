using Closr.Business.Customers;
using Closr.Data.Orders;

namespace Closr.Business.Orders;

/// <summary>The rules of the Orders module, behind <see cref="IOrderService"/>.</summary>
public class OrderService(IProductRepository products, IOrderRepository orders, ICustomerService customers)
    : IOrderService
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

    public ProductInfo AddProduct(string series, int volume, decimal price, int stock)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(series);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(volume);
        CheckPriceAndStock(price, stock);

        series = series.Trim();
        if (products.Find(series, volume) is not null)
        {
            throw new InvalidOperationException($"{series} vol. {volume} is already in the catalogue.");
        }

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Series = series,
            Volume = volume,
            Price = price,
            Stock = stock
        };
        products.Add(product);

        return ToInfo(product);
    }

    public ProductInfo UpdateProduct(Guid productId, decimal price, int stock)
    {
        CheckPriceAndStock(price, stock);

        if (!products.Update(productId, price, stock))
        {
            throw new KeyNotFoundException($"Product {productId} is not in the catalogue.");
        }

        return ToInfo(products.Get(productId)!);
    }

    public OrderInfo CreateOrder(
        Guid customerId, IReadOnlyList<OrderLine> lines, string address, string phone, bool riskAcknowledged)
    {
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentException.ThrowIfNullOrWhiteSpace(address);
        ArgumentException.ThrowIfNullOrWhiteSpace(phone);

        if (lines.Count == 0)
        {
            throw new ArgumentException("An order needs at least one product.", nameof(lines));
        }

        if (lines.Any(line => line.Quantity <= 0))
        {
            throw new ArgumentException("Every quantity must be greater than 0.", nameof(lines));
        }

        var items = lines.Select(ToItem).ToList();

        // A risky customer is a warning, not a block: the agent confirms it and the order goes on.
        if (!riskAcknowledged && customers.IsRisky(customerId))
        {
            throw new RiskNotAcknowledgedException(customerId);
        }

        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            Address = address,
            Phone = phone,
            Status = OrderState.Confirmed,
            Total = items.Sum(item => item.Quantity * item.UnitPrice),
            CreatedAt = DateTime.UtcNow,
            Items = items
        };

        if (!orders.TryCreate(order, out var missing))
        {
            throw missing is null
                ? new KeyNotFoundException("A product in the order is no longer in the catalogue.")
                : new OutOfStockException(missing.Series, missing.Volume);
        }

        // Read again, because the saved items do not carry their products.
        return ToInfo(orders.Get(order.Id)!);
    }

    public void HandToCourier(Guid orderId)
    {
        var order = orders.Get(orderId)
            ?? throw new KeyNotFoundException($"Order {orderId} does not exist.");

        // The repository checks the state again while it saves, so two agents cannot both do this.
        if (!orders.HandToCourier(orderId))
        {
            throw new InvalidOperationException(
                $"Order {order.Number} cannot go to the courier, because it is not Confirmed.");
        }
    }

    public void RecordDelivery(Guid orderId, DeliveryOutcome outcome)
    {
        if (!Enum.IsDefined(outcome))
        {
            throw new ArgumentOutOfRangeException(nameof(outcome), outcome, "The outcome is Delivered or Refused.");
        }

        var order = orders.Get(orderId)
            ?? throw new KeyNotFoundException($"Order {orderId} does not exist.");

        // Checked first, so an order never closes without its result reaching Customers.
        if (customers.GetCustomer(order.CustomerId) is null)
        {
            throw new KeyNotFoundException($"The customer of order {order.Number} does not exist.");
        }

        var recorded = outcome == DeliveryOutcome.Refused
            ? orders.MarkRefusedAndReturnStock(orderId)
            : orders.MarkDelivered(orderId);

        if (!recorded)
        {
            throw new InvalidOperationException(
                $"The delivery of order {order.Number} cannot be recorded, because it is not with the courier.");
        }

        customers.RecordOrderOutcome(order.CustomerId, order.Number, outcome);
    }

    public OrderStatus? GetOrderStatus(Guid orderId)
    {
        var order = orders.Get(orderId);
        return order is null ? null : ToStatus(order.Status);
    }

    public IReadOnlyList<OrderInfo> ListOrders(OrderStatus? status) =>
        orders.List(status is null ? null : ToState(status.Value)).Select(ToInfo).ToList();

    public IReadOnlyList<OrderInfo> FindOrdersByCustomer(Guid customerId) =>
        orders.ListByCustomer(customerId).Select(ToInfo).ToList();

    private static void CheckPriceAndStock(decimal price, int stock)
    {
        if (price <= 0)
        {
            throw new ArgumentException("The price must be greater than 0.", nameof(price));
        }

        if (stock < 0)
        {
            throw new ArgumentException("The stock cannot be less than 0.", nameof(stock));
        }
    }

    // Keeps the price of this moment, so a later price change does not touch the order.
    private OrderItem ToItem(OrderLine line)
    {
        var product = products.Get(line.ProductId)
            ?? throw new KeyNotFoundException($"Product {line.ProductId} is not in the catalogue.");

        return new OrderItem
        {
            Id = Guid.NewGuid(),
            ProductId = product.Id,
            Quantity = line.Quantity,
            UnitPrice = product.Price
        };
    }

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
