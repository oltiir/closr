namespace Closr.Data.Inbox;

public class Message
{
    public Guid Id { get; set; }

    public Guid ConversationId { get; set; }

    public required string Sender { get; set; }

    public required string Text { get; set; }

    public DateTime SentAt { get; set; }
}
