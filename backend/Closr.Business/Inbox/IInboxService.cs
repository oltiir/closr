using Closr.Business.Inbox.Channels;

namespace Closr.Business.Inbox;

public interface IInboxService
{
    ConversationDetail ReceiveMessage(Channel channel, string handle, string text);

    IReadOnlyList<ConversationSummary> ListConversations(ConversationStatus? status);

    ConversationDetail? GetConversation(Guid conversationId);

    ConversationDetail? FindConversation(Channel channel, string handle);

    ConversationDetail TakeConversation(Guid conversationId, Guid agentId);

    MessageInfo Reply(Guid conversationId, Guid agentId, string text);

    void Resolve(Guid conversationId, Guid agentId);

    AgentInfo? AuthenticateAgent(string email, string password);
}
