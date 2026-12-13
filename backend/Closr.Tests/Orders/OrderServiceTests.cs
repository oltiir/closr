using Closr.Business.Orders;
using Closr.Data.Orders;

namespace Closr.Tests.Orders;

public class OrderServiceTests
{
    private static readonly Guid Arta = Guid.NewGuid();
    private static readonly Guid Blerim = Guid.NewGuid();

    private readonly InMemoryProductRepository _products = new();
    private readonly InMemoryOrderRepository _orders;
    private readonly OrderService _service;

    public OrderServiceTests()
    {
        _orders = new InMemoryOrderRepository(_products);
        _service = new OrderService(_products, _orders);
    }

    [Fact]
    public void GetProductInfo_UnknownVolume_ReturnsNull()
    {
        AddProduct("Naruto", 1, stock: 4);

        Assert.Null(_service.GetProductInfo("Naruto", 99));
    }

    [Fact]
    public void GetProductInfo_SoldOutVolume_ReturnsItWithStockZero()
    {
        AddProduct("Naruto", 3, stock: 0);

        var info = _service.GetProductInfo("Naruto", 3);

        Assert.NotNull(info);
        Assert.Equal(0, info.Stock);
        Assert.Equal(7.50m, info.Price);
    }

    [Theory]
    [InlineData("", 1)]
    [InlineData("  ", 1)]
    [InlineData("Naruto", 0)]
    public void GetProductInfo_BadInput_ThrowsArgument(string series, int volume)
    {
        Assert.ThrowsAny<ArgumentException>(() => _service.GetProductInfo(series, volume));
    }

    [Fact]
    public void GetOrderStatus_UnknownOrder_ReturnsNull()
    {
        Assert.Null(_service.GetOrderStatus(Guid.NewGuid()));
    }

    [Theory]
    [InlineData(OrderState.Confirmed, OrderStatus.Confirmed)]
    [InlineData(OrderState.WithCourier, OrderStatus.WithCourier)]
    [InlineData(OrderState.Delivered, OrderStatus.Delivered)]
    [InlineData(OrderState.Refused, OrderStatus.Refused)]
    public void ListOrders_ByStatus_ReturnsOnlyThatStatus(OrderState stored, OrderStatus asked)
    {
        foreach (var state in Enum.GetValues<OrderState>())
        {
            AddOrder(Arta, state, day: 1);
        }

        var order = Assert.Single(_service.ListOrders(asked));

        Assert.Equal(asked, order.Status);
        Assert.Equal(stored, _orders.Get(order.Id)!.Status);
        Assert.Equal(4, _service.ListOrders(null).Count);
    }

    [Fact]
    public void FindOrdersByCustomer_ReturnsOnlyTheirOrdersNewestFirst()
    {
        var older = AddOrder(Arta, OrderState.Delivered, day: 1);
        var newer = AddOrder(Arta, OrderState.Confirmed, day: 2);
        AddOrder(Blerim, OrderState.Confirmed, day: 3);

        var found = _service.FindOrdersByCustomer(Arta);

        Assert.Equal([newer.Id, older.Id], found.Select(o => o.Id));
        Assert.Equal("Naruto", found[0].Items[0].Series);
    }

    private Product AddProduct(string series, int volume, int stock)
    {
        var product = new Product
        {
            Id = Guid.NewGuid(), Series = series, Volume = volume, Price = 7.50m, Stock = stock
        };
        _products.Products.Add(product);
        return product;
    }

    private Order AddOrder(Guid customerId, OrderState state, int day)
    {
        var product = AddProduct("Naruto", 1, stock: 4);
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            Address = "Rr. Demo 1",
            Phone = "044 000 111",
            Status = state,
            Total = 7.50m,
            CreatedAt = new DateTime(2026, 12, day, 0, 0, 0, DateTimeKind.Utc),
            Items = [new OrderItem { Id = Guid.NewGuid(), ProductId = product.Id, Product = product, Quantity = 1, UnitPrice = 7.50m }]
        };
        _orders.Orders.Add(order);
        return order;
    }
}
