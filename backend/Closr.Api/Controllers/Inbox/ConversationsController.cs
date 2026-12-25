using System.Security.Claims;
using Closr.Business.Inbox;
using Microsoft.AspNetCore.Mvc;

namespace Closr.Api.Controllers.Inbox;

[ApiController]
[Route("api/conversations")]
public class ConversationsController(IInboxService inbox) : ControllerBase
{
    [HttpGet]
    public IReadOnlyList<ConversationSummary> List([FromQuery] ConversationStatus? status) =>
        inbox.ListConversations(status);

    [HttpGet("{id:guid}")]
    public ActionResult<ConversationDetail> Get(Guid id)
    {
        var conversation = inbox.GetConversation(id);
        if (conversation is null) return NotFound();
        return conversation;
    }

    [HttpPost("{id:guid}/take")]
    public ConversationDetail Take(Guid id) => inbox.TakeConversation(id, AgentId);

    [HttpPost("{id:guid}/reply")]
    public MessageInfo Reply(Guid id, ReplyRequest request) => inbox.Reply(id, AgentId, request.Text);

    [HttpPost("{id:guid}/resolve")]
    public IActionResult Resolve(Guid id)
    {
        inbox.Resolve(id, AgentId);
        return NoContent();
    }

    // Agjenti qe ka bere login
    private Guid AgentId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
