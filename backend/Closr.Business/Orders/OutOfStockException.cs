namespace Closr.Business.Orders;

/// <summary>A product does not have enough stock, so the order was not created.</summary>
public class OutOfStockException(string series, int volume)
    : Exception($"{series}, volume {volume} does not have enough stock.")
{
    public string Series { get; } = series;

    public int Volume { get; } = volume;
}
