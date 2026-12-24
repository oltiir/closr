namespace Closr.Data.Orders;

/// <summary>One volume of a manga series in the shop's catalogue.</summary>
public class Product
{
    public Guid Id { get; set; }

    public required string Series { get; set; }

    public int Volume { get; set; }

    public decimal Price { get; set; }

    public int Stock { get; set; }

    public string? PhotoUrl { get; set; }

    public string? PostUrl { get; set; }
}
