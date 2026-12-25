namespace Closr.Data.Inbox;

public class Conversation
{
    public Guid Id { get; set; }

    public required string Channel { get; set; }

    public required string Handle { get; set; }

    public Guid CustomerId { get; set; }

    public string CustomerName { get; set; } = "";

    public bool CustomerIsRisky { get; set; }

    public required string Status { get; set; }

    public string? HandOffReason { get; set; }

    public int AssistantReplies { get; set; }

    public Guid? AgentId { get; set; }

    public List<Message> Messages { get; set; } = [];
}
