namespace Closr.Data.Customers;

public class Customer
{
    public Guid Id { get; set; }

    public required string Name { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public Guid? MergedIntoId { get; set; }

    public List<ChannelIdentity> Identities { get; set; } = [];

    public List<RiskFlag> RiskFlags { get; set; } = [];
}