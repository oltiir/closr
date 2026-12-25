using Closr.Data.Inbox;
using Closr.Data.Orders;
using Microsoft.EntityFrameworkCore;

namespace Closr.Data;

/// <summary>
/// The one database session for all three modules.
/// Each module adds its tables here with one line, for example:
/// <c>public DbSet&lt;Conversation&gt; Conversations =&gt; Set&lt;Conversation&gt;();</c>
/// and keeps the table setup (an <see cref="IEntityTypeConfiguration{TEntity}"/>) in its own folder.
/// </summary>
public class ClosrDbContext(DbContextOptions<ClosrDbContext> options) : DbContext(options)
{
    public DbSet<Agent> Agents => Set<Agent>();

    public DbSet<Conversation> Conversations => Set<Conversation>();

    public DbSet<Message> Messages => Set<Message>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Finds every IEntityTypeConfiguration in Closr.Data, so the modules never edit this method.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ClosrDbContext).Assembly);
    }
}
