using Closr.Business.Inbox;
using Closr.Business.Inbox.Channels;
using Microsoft.AspNetCore.Mvc;

namespace Closr.Api.Controllers.Inbox;

// Luan rolin e klientit
[ApiController]
[Route("api/simulator")]
public class SimulatorController(IInboxService inbox) : ControllerBase
{
    [HttpPost("messages")]
    public ConversationDetail SendMessage(SendMessageRequest request) =>
        inbox.ReceiveMessage(request.Channel, request.Handle, request.Text);

    [HttpGet("conversation")]
    public ActionResult<ConversationDetail> GetConversation([FromQuery] Channel channel, [FromQuery] string handle)
    {
        var conversation = inbox.FindConversation(channel, handle);
        if (conversation is null) return NotFound();
        return conversation;
    }
}
