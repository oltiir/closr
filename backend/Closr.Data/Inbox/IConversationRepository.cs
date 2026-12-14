namespace Closr.Data.Inbox;

public interface IConversationRepository
{
    Conversation? FindByHandle(string channel, string handle);

    void Add(Conversation conversation);

    void Save();
}
