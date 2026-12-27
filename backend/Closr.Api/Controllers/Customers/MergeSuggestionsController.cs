using Closr.Business.Customers;
using Microsoft.AspNetCore.Mvc;

namespace Closr.Api.Controllers.Customers;

[ApiController]
[Route("api/merge-suggestions")]
public class MergeSuggestionsController(ICustomerService customers) : ControllerBase
{
    [HttpGet]
    public IReadOnlyList<MergeSuggestionInfo> List() => customers.ListMergeSuggestions();

    [HttpPost("{id:guid}/confirm")]
    public CustomerDetail Confirm(Guid id) => customers.ConfirmMerge(id);

    [HttpPost("{id:guid}/reject")]
    public IActionResult Reject(Guid id)
    {
        customers.RejectMerge(id);
        return NoContent();
    }
}