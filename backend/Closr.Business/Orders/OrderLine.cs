namespace Closr.Business.Orders;

/// <summary>One product and how many the customer wants, as input for a new order.</summary>
public record OrderLine(Guid ProductId, int Quantity);
