namespace Closr.Data.Customers;

public class RiskFlag
{
    public Guid Id { get; set; }

    public Guid CustomerId { get; set; }

    public required string Reason { get; set; }

    public int? OrderNumber { get; set; }

    public DateTime CreatedAt { get; set; }
}