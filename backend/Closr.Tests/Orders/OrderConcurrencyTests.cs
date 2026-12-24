using Closr.Business;
using Closr.Business.Orders;
using Closr.Data;
using Closr.Data.Orders;
using Microsoft.Extensions.DependencyInjection;

namespace Closr.Tests.Orders;

/// <summary>
/// Runs against the real database, because only PostgreSQL can show that the last copy is sold once.
/// Needs "docker compose up -d". Without Docker: dotnet test --filter "Category!=Postgres".
/// </summary>
[Trait("Category", "Postgres")]
public class OrderConcurrencyTests
{
    // Its own database, so the tests never touch the demo data. Set CLOSR_TEST_DB for another port.
    private static readonly string ConnectionString = Environment.GetEnvironmentVariable("CLOSR_TEST_DB")
        ?? "Host=localhost;Port=5432;Database=closr_test;Username=closr;Password=closr";

    [Fact]
    public async Task CreateOrder_TwoAgentsLastCopy_ExactlyOneOrder()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddClosrBusiness(ConnectionString);
        await using var provider = services.BuildServiceProvider();
        provider.UpdateClosrDatabase();

        var product = new Product
        {
            Id = Guid.NewGuid(), Series = $"Test {Guid.NewGuid()}", Volume = 1, Price = 8.00m, Stock = 1
        };
        using (var scope = provider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ClosrDbContext>();
            db.Products.Add(product);
            db.SaveChanges();
        }

        // Both agents wait at the barrier, so the two orders start together.
        using var start = new Barrier(2);
        var results = await Task.WhenAll(Task.Run(Order), Task.Run(Order));

        Assert.Single(results, error => error is null);
        Assert.Single(results, error => error is OutOfStockException);

        using (var scope = provider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ClosrDbContext>();
            Assert.Equal(0, db.Products.Single(p => p.Id == product.Id).Stock);
            Assert.Equal(1, db.OrderItems.Count(i => i.ProductId == product.Id));
        }

        Exception? Order()
        {
            using var scope = provider.CreateScope();
            var orders = scope.ServiceProvider.GetRequiredService<IOrderService>();
            start.SignalAndWait();
            return Record.Exception(() => orders.CreateOrder(
                Guid.NewGuid(), [new(product.Id, 1)], "Rr. Demo 1", "044 000 111", riskAcknowledged: false));
        }
    }
}
