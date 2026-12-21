using Closr.Data.Inbox;

namespace Closr.Tests.Inbox;

public class InMemoryAgentRepository : IAgentRepository
{
    public List<Agent> Agents { get; } = [];

    public Agent? FindByEmail(string email) => Agents.FirstOrDefault(a => a.Email == email);
}
