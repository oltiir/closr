namespace Closr.Api.Controllers.Inbox;

public class ReplyRequest
{
    public required Guid AgentId { get; init; }

    public required string Text { get; init; }
}
