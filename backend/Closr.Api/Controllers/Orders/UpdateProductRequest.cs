namespace Closr.Api.Controllers.Orders;

/// <summary>The body of PUT /api/products/{id}.</summary>
public class UpdateProductRequest
{
    public required decimal Price { get; init; }

    public required int Stock { get; init; }
}
