using Closr.Business.Orders;
using Microsoft.AspNetCore.Mvc;

namespace Closr.Api.Controllers.Orders;

/// <summary>The catalogue, for the stock page and the order form.</summary>
[ApiController]
[Route("api/products")]
public class ProductsController(IOrderService orders) : ControllerBase
{
    [HttpGet]
    public IReadOnlyList<ProductInfo> List() => orders.ListProducts();

    [HttpGet("series")]
    public IReadOnlyList<string> ListSeries() => orders.ListSeries();
}
