namespace Closr.Api.Controllers.Orders;

/// <summary>The body of POST /api/products.</summary>
public class AddProductRequest
{
    public required string Series { get; init; }

    public required int Volume { get; init; }

    public required decimal Price { get; init; }

    public required int Stock { get; init; }
}
