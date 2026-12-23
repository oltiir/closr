using Closr.Business.Orders;
using Microsoft.AspNetCore.Mvc;

namespace Closr.Api.Controllers.Orders;

/// <summary>Orders over HTTP. The rules are in the business layer, and ErrorHandling turns its exceptions into errors.</summary>
[ApiController]
[Route("api/orders")]
public class OrdersController(IOrderService orders) : ControllerBase
{
    /// <summary>Returns the orders, newest first. Both filters are optional and work together.</summary>
    [HttpGet]
    public IReadOnlyList<OrderInfo> List([FromQuery] OrderStatus? status, [FromQuery] Guid? customerId)
    {
        if (customerId is null)
        {
            return orders.ListOrders(status);
        }

        return orders.FindOrdersByCustomer(customerId.Value)
            .Where(order => status is null || order.Status == status)
            .ToList();
    }

    [HttpGet("{id:guid}")]
    public ActionResult<OrderInfo> Get(Guid id)
    {
        var order = orders.ListOrders(null).FirstOrDefault(o => o.Id == id);
        return order is null ? NotFound() : order;
    }

    [HttpPost]
    [ProducesResponseType<OrderInfo>(StatusCodes.Status201Created)]
    public IActionResult Create(CreateOrderRequest request)
    {
        var order = orders.CreateOrder(
            request.CustomerId, request.Lines, request.Address, request.Phone, request.RiskAcknowledged);

        return StatusCode(StatusCodes.Status201Created, order);
    }

    [HttpPost("{id:guid}/hand-to-courier")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult HandToCourier(Guid id)
    {
        orders.HandToCourier(id);
        return NoContent();
    }

    [HttpPost("{id:guid}/delivery")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult RecordDelivery(Guid id, RecordDeliveryRequest request)
    {
        orders.RecordDelivery(id, request.Outcome);
        return NoContent();
    }
}
