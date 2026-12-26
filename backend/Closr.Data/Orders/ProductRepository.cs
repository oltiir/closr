using Microsoft.EntityFrameworkCore;

namespace Closr.Data.Orders;

public class ProductRepository(ClosrDbContext db) : IProductRepository
{
    public Product? Get(Guid id) =>
        db.Products.AsNoTracking().FirstOrDefault(p => p.Id == id);

    public Product? Find(string series, int volume) =>
        db.Products.AsNoTracking().FirstOrDefault(p => p.Series == series && p.Volume == volume);

    public IReadOnlyList<Product> List() =>
        db.Products.AsNoTracking().OrderBy(p => p.Series).ThenBy(p => p.Volume).ToList();

    public IReadOnlyList<string> ListSeries() =>
        db.Products.Select(p => p.Series).Distinct().OrderBy(series => series).ToList();

    public void Add(Product product)
    {
        db.Products.Add(product);
        db.SaveChanges();
    }

    public bool Update(Guid id, decimal price, int stock) =>
        db.Products
            .Where(p => p.Id == id)
            .ExecuteUpdate(set => set.SetProperty(p => p.Price, price).SetProperty(p => p.Stock, stock)) == 1;
}
