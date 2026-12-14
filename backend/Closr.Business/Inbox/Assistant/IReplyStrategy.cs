namespace Closr.Business.Inbox.Assistant;

public interface IReplyStrategy
{
    AssistantReply Suggest(string text, Guid customerId);
}
