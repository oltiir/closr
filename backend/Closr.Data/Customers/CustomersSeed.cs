namespace Closr.Data.Customers;

/// <summary>The demo customers (docs/demo-script.md). The ids of the first three match OrdersSeed.</summary>
internal static class CustomersSeed
{
    private static readonly Guid Arta = new("0a000000-0000-0000-0000-000000000001");
    private static readonly Guid Liridona = new("0a000000-0000-0000-0000-000000000002");
    private static readonly Guid Blerim = new("0a000000-0000-0000-0000-000000000003");

    
    private static readonly Guid BlerimInstagram = new("0a000000-0000-0000-0000-000000000004");

    public static Customer[] Customers { get; } =
    [
        new() { Id = Arta, Name = "Arta Krasniqi", Phone = "044000111" },
        new() { Id = Liridona, Name = "Liridona Berisha", Phone = "045000333" },
        new() { Id = Blerim, Name = "Blerim Gashi", Phone = "049000222" },
        new() { Id = BlerimInstagram, Name = "blerim_g" }
    ];


    public static ChannelIdentity[] Identities { get; } =
    [
        Identity(1, Arta, "Instagram", "@arta.reads"),
        Identity(2, Liridona, "Facebook", "Liridona Berisha"),
        Identity(3, Blerim, "WhatsApp", "+383 49 000 222"),
        Identity(4, BlerimInstagram, "Instagram", "@blerim_g")
    ];

    public static RiskFlag[] RiskFlags { get; } =
    [
        new()
        {
            Id = new Guid("0f000000-0000-0000-0000-000000000001"),
            CustomerId = Arta,
            Reason = "Refused order #1038",
            OrderNumber = 1038,
            CreatedAt = new DateTime(2026, 12, 10, 10, 0, 0, DateTimeKind.Utc)
        }
    ];

    private static ChannelIdentity Identity(int number, Guid customerId, string channel, string handle) =>
        new()
        {
            Id = new Guid($"1a000000-0000-0000-0000-{number:D12}"),
            CustomerId = customerId,
            Channel = channel,
            Handle = handle
        };
}