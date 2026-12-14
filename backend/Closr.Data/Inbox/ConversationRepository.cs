using Microsoft.EntityFrameworkCore;

namespace Closr.Data.Inbox;

public class ConversationRepository(ClosrDbContext db) : IConversationRepository
{
    public Conversation? FindByHandle(string channel, string handle) =>
        db.Conversations
            .Include(c => c.Messages.OrderBy(m => m.SentAt))
            .FirstOrDefault(c => c.Channel == channel && c.Handle == handle);

    public void Add(Conversation conversation) => db.Conversations.Add(conversation);

    public void Save() => db.SaveChanges();
}
