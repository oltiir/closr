namespace Closr.Data.Customers;

public class MergeSuggestion
{
    public Guid Id { get; set; }

    public Guid CustomerId { get; set; }

    public Guid DuplicateId { get; set; }

    public required string MatchedOn { get; set; }

    // "Pending", "Confirmed" or "Rejected"
    public required string Status { get; set; }
}