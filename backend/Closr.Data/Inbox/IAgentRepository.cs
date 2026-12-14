namespace Closr.Data.Inbox;

public interface IAgentRepository
{
    Agent? FindByEmail(string email);
}
