using Closr.Data.Orders;

namespace Closr.Tests.Orders;

public class InMemoryProductRepository : IProductRepository
{
    public List<Product> Products { get; } = [];

    public Product? Get(Guid id) => Products.FirstOrDefault(p => p.Id == id);

    public Product? Find(string series, int volume) =>
        Products.FirstOrDefault(p => p.Series == series && p.Volume == volume);

    public IReadOnlyList<Product> List() =>
        Products.OrderBy(p => p.Series).ThenBy(p => p.Volume).ToList();

    public IReadOnlyList<string> ListSeries() =>
        Products.Select(p => p.Series).Distinct().Order().ToList();

    public void Add(Product product) => Products.Add(product);

    public bool Update(Guid id, decimal price, int stock)
    {
        var product = Get(id);
        if (product is null) return false;

        product.Price = price;
        product.Stock = stock;
        return true;
    }
}
