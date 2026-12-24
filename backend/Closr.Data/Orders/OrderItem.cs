namespace Closr.Data.Orders;

/// <summary>One line of an order.</summary>
public class OrderItem
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    public Guid ProductId { get; set; }

    /// <summary>Filled when an order is read. A new order sets only <see cref="ProductId"/>.</summary>
    public Product? Product { get; set; }

    public int Quantity { get; set; }

    /// <summary>The price at the time of the order.</summary>
    public decimal UnitPrice { get; set; }
}
