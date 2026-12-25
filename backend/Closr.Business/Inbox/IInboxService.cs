using Closr.Business.Inbox.Channels;

namespace Closr.Business.Inbox;

public interface IInboxService
{
    ConversationDetail ReceiveMessage(Channel channel, string handle, string text);

    ConversationDetail? FindConversation(Channel channel, string handle);
}
