using Closr.Data.Inbox;

namespace Closr.Tests.Inbox;

public class InMemoryConversationRepository : IConversationRepository
{
    public List<Conversation> Conversations { get; } = [];

    public Conversation? FindByHandle(string channel, string handle) =>
        Conversations.FirstOrDefault(c => c.Channel == channel && c.Handle == handle);

    public void Add(Conversation conversation) => Conversations.Add(conversation);

    public void Save()
    {
    }
}
