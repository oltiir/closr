namespace Closr.Data.Inbox;

public interface IConversationRepository
{
    Conversation? FindByHandle(string channel, string handle);

    Conversation? Get(Guid id);

    IReadOnlyList<Conversation> List(string? status);

    void Add(Conversation conversation);

    void Save();
}
