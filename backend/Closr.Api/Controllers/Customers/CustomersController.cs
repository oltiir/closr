using Closr.Business.Customers;
using Microsoft.AspNetCore.Mvc;

namespace Closr.Api.Controllers.Customers;

[ApiController]
[Route("api/customers")]
public class CustomersController(ICustomerService customers) : ControllerBase
{
    [HttpGet]
    public IReadOnlyList<CustomerInfo> List([FromQuery] string? search) =>
        customers.ListCustomers(search);

    [HttpGet("{id:guid}")]
    public ActionResult<CustomerDetail> Get(Guid id)
    {
        var customer = customers.GetCustomer(id);
        if (customer is null) return NotFound();
        return customer;
    }

    [HttpPut("{id:guid}/contact")]
    public CustomerInfo UpdateContact(Guid id, UpdateContactRequest request) =>
        customers.UpdateContact(id, request.Phone, request.Email);
}