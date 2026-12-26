using Closr.Business.Customers;

namespace Closr.Api.Controllers.Orders;

/// <summary>The body of POST /api/orders/{id}/delivery: "Delivered" or "Refused".</summary>
public class RecordDeliveryRequest
{
    public required DeliveryOutcome Outcome { get; init; }
}
