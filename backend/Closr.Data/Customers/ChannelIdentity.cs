namespace Closr.Data.Customers;

public class ChannelIdentity
{
    public Guid Id { get; set; }

    public Guid CustomerId { get; set; }

    public required string Channel { get; set; }

    public required string Handle { get; set; }
}