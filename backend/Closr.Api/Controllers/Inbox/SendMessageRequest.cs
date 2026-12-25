using Closr.Business.Inbox.Channels;

namespace Closr.Api.Controllers.Inbox;

public class SendMessageRequest
{
    public required Channel Channel { get; init; }

    public required string Handle { get; init; }

    public required string Text { get; init; }
}
