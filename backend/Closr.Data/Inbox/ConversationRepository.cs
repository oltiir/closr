using Microsoft.EntityFrameworkCore;

namespace Closr.Data.Inbox;

public class ConversationRepository(ClosrDbContext db) : IConversationRepository
{
    public Conversation? FindByHandle(string channel, string handle) =>
        db.Conversations
            .Include(c => c.Messages.OrderBy(m => m.SentAt))
            .FirstOrDefault(c => c.Channel == channel && c.Handle == handle);

    public Conversation? Get(Guid id) =>
        db.Conversations
            .Include(c => c.Messages.OrderBy(m => m.SentAt))
            .FirstOrDefault(c => c.Id == id);

    public IReadOnlyList<Conversation> List(string? status) =>
        db.Conversations
            .Include(c => c.Messages.OrderBy(m => m.SentAt))
            .Where(c => status == null || c.Status == status)
            .OrderByDescending(c => c.Messages.Max(m => m.SentAt))
            .ToList();

    public void Add(Conversation conversation) => db.Conversations.Add(conversation);

    public void Save() => db.SaveChanges();
}
