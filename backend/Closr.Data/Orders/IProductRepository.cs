namespace Closr.Data.Orders;

/// <summary>Reads and changes the catalogue.</summary>
public interface IProductRepository
{
    Product? Get(Guid id);

    Product? Find(string series, int volume);

    /// <summary>Returns every product, by series and then by volume.</summary>
    IReadOnlyList<Product> List();

    /// <summary>Returns each series name once, in alphabetical order.</summary>
    IReadOnlyList<string> ListSeries();

    void Add(Product product);

    /// <summary>Changes the price and stock. Returns false if the product does not exist.</summary>
    bool Update(Guid id, decimal price, int stock);
}
