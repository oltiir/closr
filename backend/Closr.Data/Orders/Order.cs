namespace Closr.Data.Orders;

/// <summary>One cash-on-delivery order with its items.</summary>
public class Order
{
    public Guid Id { get; set; }

    /// <summary>The number people say in a chat. The database gives it to a new order.</summary>
    public int Number { get; set; }

    /// <summary>Only the id, because the customer belongs to the Customers module.</summary>
    public Guid CustomerId { get; set; }

    public required string Address { get; set; }

    public required string Phone { get; set; }

    public OrderState Status { get; set; }

    public decimal Total { get; set; }

    /// <summary>In UTC.</summary>
    public DateTime CreatedAt { get; set; }

    public List<OrderItem> Items { get; set; } = [];
}
