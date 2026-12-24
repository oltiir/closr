namespace Closr.Business.Orders;

/// <summary>A copy of one volume in the catalogue, for callers outside the module.</summary>
public record ProductInfo(
    Guid Id,
    string Series,
    int Volume,
    decimal Price,
    int Stock,
    string? PhotoUrl,
    string? PostUrl);
