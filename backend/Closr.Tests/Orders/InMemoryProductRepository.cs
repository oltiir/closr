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
}
