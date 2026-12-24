using Closr.Business.Orders;

namespace Closr.Api.Controllers.Orders;

/// <summary>The body of POST /api/orders. A body without a required field gets 400.</summary>
public class CreateOrderRequest
{
    public required Guid CustomerId { get; init; }

    public required IReadOnlyList<OrderLine> Lines { get; init; }

    public required string Address { get; init; }

    public required string Phone { get; init; }

    /// <summary>True after the agent confirmed the warning for a risky customer.</summary>
    public bool RiskAcknowledged { get; init; }
}
