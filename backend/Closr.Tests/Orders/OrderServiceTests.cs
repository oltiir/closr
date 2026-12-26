using Closr.Business.Customers;
using Closr.Business.Inbox.Channels;
using Closr.Business.Orders;
using Closr.Data.Orders;
using Closr.Tests.Fakes;

namespace Closr.Tests.Orders;

public class OrderServiceTests
{
    private static readonly Guid Arta = Guid.NewGuid();
    private static readonly Guid Blerim = Guid.NewGuid();

    private readonly InMemoryProductRepository _products = new();
    private readonly InMemoryOrderRepository _orders;
    private readonly FakeCustomerService _customers = new();
    private readonly OrderService _service;

    public OrderServiceTests()
    {
        _orders = new InMemoryOrderRepository(_products);
        _service = new OrderService(_products, _orders, _customers);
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
    public void AddProduct_NewVolume_IsInTheCatalogue()
    {
        var info = _service.AddProduct(" Bleach ", 1, 7.90m, 3);

        Assert.Equal("Bleach", info.Series);
        Assert.Equal(info, _service.GetProductInfo("Bleach", 1));
        Assert.Equal(["Bleach"], _service.ListSeries());
    }

    [Fact]
    public void AddProduct_SameVolumeTwice_Throws()
    {
        AddProduct("Naruto", 1, stock: 4);

        Assert.Throws<InvalidOperationException>(() => _service.AddProduct("Naruto", 1, 7.50m, 1));

        Assert.Single(_products.Products);
    }

    [Theory]
    [InlineData(" ", 1, 7, 1)]
    [InlineData("Naruto", 0, 7, 1)]
    [InlineData("Naruto", 1, 0, 1)]
    [InlineData("Naruto", 1, 7, -1)]
    public void AddProduct_BadInput_ThrowsArgument(string series, int volume, int price, int stock)
    {
        Assert.ThrowsAny<ArgumentException>(() => _service.AddProduct(series, volume, price, stock));

        Assert.Empty(_products.Products);
    }

    [Fact]
    public void UpdateProduct_ChangesPriceAndStock()
    {
        var naruto = AddProduct("Naruto", 3, stock: 0);

        var info = _service.UpdateProduct(naruto.Id, 6.90m, 5);

        Assert.Equal(6.90m, info.Price);
        Assert.Equal(5, info.Stock);
        Assert.Equal(5, _service.GetProductInfo("Naruto", 3)!.Stock);
    }

    [Theory]
    [InlineData(0, 5)]
    [InlineData(-1, 5)]
    [InlineData(7, -1)]
    public void UpdateProduct_BadInput_ThrowsArgumentAndChangesNothing(int price, int stock)
    {
        var naruto = AddProduct("Naruto", 1, stock: 4);

        Assert.Throws<ArgumentException>(() => _service.UpdateProduct(naruto.Id, price, stock));

        Assert.Equal(7.50m, naruto.Price);
        Assert.Equal(4, naruto.Stock);
    }

    [Fact]
    public void UpdateProduct_UnknownProduct_ThrowsKeyNotFound()
    {
        Assert.Throws<KeyNotFoundException>(() => _service.UpdateProduct(Guid.NewGuid(), 7.50m, 1));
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

    [Fact]
    public void CreateOrder_EnoughStock_ConfirmsAndLowersStock()
    {
        var naruto = AddProduct("Naruto", 1, stock: 4);
        var bleach = AddProduct("Bleach", 2, stock: 1);

        var order = _service.CreateOrder(
            Arta, [new(naruto.Id, 2), new(bleach.Id, 1)], "Rr. Demo 1", "044 000 111", riskAcknowledged: false);

        Assert.Equal(OrderStatus.Confirmed, order.Status);
        Assert.Equal(Arta, order.CustomerId);
        Assert.Equal(22.50m, order.Total);
        Assert.Equal(["Naruto", "Bleach"], order.Items.Select(i => i.Series));
        Assert.Equal(2, naruto.Stock);
        Assert.Equal(0, bleach.Stock);
        Assert.Single(_orders.Orders);
    }

    [Fact]
    public void CreateOrder_NotEnoughStock_ThrowsAndChangesNothing()
    {
        var naruto = AddProduct("Naruto", 1, stock: 4);
        var bleach = AddProduct("Bleach", 2, stock: 1);

        var error = Assert.Throws<OutOfStockException>(() => _service.CreateOrder(
            Arta, [new(naruto.Id, 1), new(bleach.Id, 2)], "Rr. Demo 1", "044 000 111", riskAcknowledged: false));

        Assert.Equal("Bleach", error.Series);
        Assert.Equal(2, error.Volume);
        Assert.Equal(4, naruto.Stock);
        Assert.Equal(1, bleach.Stock);
        Assert.Empty(_orders.Orders);
    }

    [Fact]
    public void CreateOrder_NoLines_ThrowsArgument()
    {
        Assert.Throws<ArgumentException>(() =>
            _service.CreateOrder(Arta, [], "Rr. Demo 1", "044 000 111", riskAcknowledged: false));
    }

    [Theory]
    [InlineData(0, "Rr. Demo 1", "044 000 111")]
    [InlineData(-1, "Rr. Demo 1", "044 000 111")]
    [InlineData(1, " ", "044 000 111")]
    [InlineData(1, "Rr. Demo 1", "")]
    public void CreateOrder_BadInput_ThrowsArgumentAndChangesNothing(int quantity, string address, string phone)
    {
        var naruto = AddProduct("Naruto", 1, stock: 4);

        Assert.Throws<ArgumentException>(() =>
            _service.CreateOrder(Arta, [new(naruto.Id, quantity)], address, phone, riskAcknowledged: false));

        Assert.Equal(4, naruto.Stock);
        Assert.Empty(_orders.Orders);
    }

    [Fact]
    public void CreateOrder_UnknownProduct_ThrowsKeyNotFound()
    {
        Assert.Throws<KeyNotFoundException>(() => _service.CreateOrder(
            Arta, [new(Guid.NewGuid(), 1)], "Rr. Demo 1", "044 000 111", riskAcknowledged: false));
    }

    [Fact]
    public void CreateOrder_RiskyNotAcknowledged_ThrowsAndChangesNothing()
    {
        var naruto = AddProduct("Naruto", 1, stock: 4);
        _customers.RiskyIds.Add(Arta);

        var error = Assert.Throws<RiskNotAcknowledgedException>(() => _service.CreateOrder(
            Arta, [new(naruto.Id, 1)], "Rr. Demo 1", "044 000 111", riskAcknowledged: false));

        Assert.Equal(Arta, error.CustomerId);
        Assert.Equal(4, naruto.Stock);
        Assert.Empty(_orders.Orders);
    }

    [Fact]
    public void CreateOrder_RiskyAcknowledged_Creates()
    {
        var naruto = AddProduct("Naruto", 1, stock: 4);
        _customers.RiskyIds.Add(Arta);

        var order = _service.CreateOrder(
            Arta, [new(naruto.Id, 1)], "Rr. Demo 1", "044 000 111", riskAcknowledged: true);

        Assert.Equal(OrderStatus.Confirmed, order.Status);
        Assert.Equal(3, naruto.Stock);
        Assert.Single(_orders.Orders);
    }

    [Fact]
    public void HandToCourier_Confirmed_MovesToWithCourier()
    {
        var order = AddOrder(Arta, OrderState.Confirmed, day: 1);

        _service.HandToCourier(order.Id);

        Assert.Equal(OrderStatus.WithCourier, _service.GetOrderStatus(order.Id));
        Assert.Equal(4, _products.Products[0].Stock);
    }

    [Theory]
    [InlineData(OrderState.WithCourier)]
    [InlineData(OrderState.Delivered)]
    [InlineData(OrderState.Refused)]
    public void HandToCourier_NotConfirmed_Throws(OrderState state)
    {
        var order = AddOrder(Arta, state, day: 1);

        Assert.Throws<InvalidOperationException>(() => _service.HandToCourier(order.Id));

        Assert.Equal(state, order.Status);
    }

    [Fact]
    public void HandToCourier_UnknownOrder_ThrowsKeyNotFound()
    {
        Assert.Throws<KeyNotFoundException>(() => _service.HandToCourier(Guid.NewGuid()));
    }

    [Fact]
    public void RecordDelivery_Refused_ReturnsStockAndTellsCustomers()
    {
        var customer = _customers.ResolveCustomer(Channel.Instagram, "@arta.reads");
        var order = AddOrder(customer.Id, OrderState.WithCourier, day: 1);

        _service.RecordDelivery(order.Id, DeliveryOutcome.Refused);

        Assert.Equal(OrderStatus.Refused, _service.GetOrderStatus(order.Id));
        Assert.Equal(5, _products.Products[0].Stock);
        Assert.Equal((customer.Id, order.Number, DeliveryOutcome.Refused), Assert.Single(_customers.RecordedOutcomes));
    }

    [Fact]
    public void RecordDelivery_Delivered_TellsCustomersAndKeepsStock()
    {
        var customer = _customers.ResolveCustomer(Channel.Instagram, "@arta.reads");
        var order = AddOrder(customer.Id, OrderState.WithCourier, day: 1);

        _service.RecordDelivery(order.Id, DeliveryOutcome.Delivered);

        Assert.Equal(OrderStatus.Delivered, _service.GetOrderStatus(order.Id));
        Assert.Equal(4, _products.Products[0].Stock);
        Assert.Equal((customer.Id, order.Number, DeliveryOutcome.Delivered), Assert.Single(_customers.RecordedOutcomes));
    }

    [Theory]
    [InlineData(OrderState.Confirmed)]
    [InlineData(OrderState.Delivered)]
    [InlineData(OrderState.Refused)]
    public void RecordDelivery_NotWithCourier_ThrowsAndChangesNothing(OrderState state)
    {
        var customer = _customers.ResolveCustomer(Channel.Instagram, "@arta.reads");
        var order = AddOrder(customer.Id, state, day: 1);

        Assert.Throws<InvalidOperationException>(() => _service.RecordDelivery(order.Id, DeliveryOutcome.Refused));

        Assert.Equal(state, order.Status);
        Assert.Equal(4, _products.Products[0].Stock);
        Assert.Empty(_customers.RecordedOutcomes);
    }

    [Fact]
    public void RecordDelivery_UnknownOrderOrCustomer_ThrowsAndChangesNothing()
    {
        var order = AddOrder(Guid.NewGuid(), OrderState.WithCourier, day: 1);

        Assert.Throws<KeyNotFoundException>(() => _service.RecordDelivery(Guid.NewGuid(), DeliveryOutcome.Delivered));
        Assert.Throws<KeyNotFoundException>(() => _service.RecordDelivery(order.Id, DeliveryOutcome.Refused));

        Assert.Equal(OrderState.WithCourier, order.Status);
        Assert.Equal(4, _products.Products[0].Stock);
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
