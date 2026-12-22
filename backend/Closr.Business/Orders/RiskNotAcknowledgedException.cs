namespace Closr.Business.Orders;

/// <summary>The customer is risky and the agent has not confirmed the warning yet.</summary>
public class RiskNotAcknowledgedException(Guid customerId)
    : Exception("This customer has refused a parcel before. Confirm the warning to create the order.")
{
    public Guid CustomerId { get; } = customerId;
}
