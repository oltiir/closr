namespace Closr.Data.Inbox;

public class AgentRepository(ClosrDbContext db) : IAgentRepository
{
    public Agent? FindByEmail(string email) => db.Agents.FirstOrDefault(a => a.Email == email);
}
