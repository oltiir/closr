using Closr.Business.Inbox.Channels;

namespace Closr.Business.Inbox;

public record ConversationSummary(
    Guid Id,
    Channel Channel,
    string Handle,
    Guid CustomerId,
    string CustomerName,
    bool CustomerIsRisky,
    ConversationStatus Status,
    HandOffReason? HandOffReason,
    int AssistantReplies,
    string LastMessageText,
    DateTime LastMessageAt);

public record ConversationDetail(ConversationSummary Summary, IReadOnlyList<MessageInfo> Messages);

public record MessageInfo(Guid Id, Sender Sender, string Text, DateTime SentAt);
