namespace Closr.Data.Orders;

/// <summary>The demo catalogue and the demo orders (docs/demo-script.md).</summary>
internal static class OrdersSeed
{
    // The demo customers of the Customers module.
    private static readonly Guid Arta = new("0a000000-0000-0000-0000-000000000001");
    private static readonly Guid Liridona = new("0a000000-0000-0000-0000-000000000002");
    private static readonly Guid Blerim = new("0a000000-0000-0000-0000-000000000003");

    public static Product[] Products { get; } =
    [
        .. Series(1, "One Piece", "one-piece", 7.50m, 5, 3, 4, 2),
        .. Series(2, "Naruto", "naruto", 7.50m, 4, 6, 0, 3),
        .. Series(3, "Attack on Titan", "attack-on-titan", 8.00m, 1, 4, 0, 2)
    ];

    public static Order[] Orders { get; } =
    [
        NewOrder(1038, Arta, "Rr. Demo 1, Prishtinë", "+383 44 000 111", OrderState.Refused, 7.50m, 10),
        NewOrder(1044, Blerim, "Rr. Demo 2, Prizren", "+383 49 000 222", OrderState.WithCourier, 7.50m, 17),
        NewOrder(1045, Liridona, "Rr. Demo 3, Pejë", "+383 45 000 333", OrderState.Delivered, 7.50m, 18),
        NewOrder(1046, Liridona, "Rr. Demo 3, Pejë", "+383 45 000 333", OrderState.Confirmed, 8.00m, 20)
    ];

    public static OrderItem[] Items { get; } =
    [
        NewItem(1038, ProductId(2, 2), 7.50m),
        NewItem(1044, ProductId(2, 1), 7.50m),
        NewItem(1045, ProductId(1, 1), 7.50m),
        NewItem(1046, ProductId(3, 2), 8.00m)
    ];

    // One product per stock number: the first is volume 1, the second volume 2, and so on.
    private static IEnumerable<Product> Series(
        int seriesNumber, string name, string slug, decimal price, params int[] stocks) =>
        stocks.Select((stock, index) => new Product
        {
            Id = ProductId(seriesNumber, index + 1),
            Series = name,
            Volume = index + 1,
            Price = price,
            Stock = stock,
            PhotoUrl = $"/covers/{slug}-{index + 1}.svg",
            PostUrl = $"https://example.com/posts/{slug}-{index + 1}"
        });

    private static Order NewOrder(
        int number, Guid customerId, string address, string phone, OrderState status, decimal total, int day) =>
        new()
        {
            Id = OrderId(number),
            Number = number,
            CustomerId = customerId,
            Address = address,
            Phone = phone,
            Status = status,
            Total = total,
            CreatedAt = new DateTime(2026, 12, day, 10, 0, 0, DateTimeKind.Utc)
        };

    private static OrderItem NewItem(int orderNumber, Guid productId, decimal unitPrice) =>
        new()
        {
            Id = new Guid($"0d000000-0000-0000-0000-{orderNumber:D12}"),
            OrderId = OrderId(orderNumber),
            ProductId = productId,
            Quantity = 1,
            UnitPrice = unitPrice
        };

    private static Guid ProductId(int seriesNumber, int volume) =>
        new($"0b000000-0000-0000-0000-000000000{seriesNumber}{volume:D2}");

    private static Guid OrderId(int number) => new($"0c000000-0000-0000-0000-{number:D12}");
}
