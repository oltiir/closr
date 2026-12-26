using Closr.Data.Inbox;
using Closr.Data.Orders;
using Microsoft.EntityFrameworkCore;
using Closr.Data.Customers;

namespace Closr.Data;


public class ClosrDbContext(DbContextOptions<ClosrDbContext> options) : DbContext(options)
{
    public DbSet<Agent> Agents => Set<Agent>();

    public DbSet<Conversation> Conversations => Set<Conversation>();

    public DbSet<Message> Messages => Set<Message>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();


    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<ChannelIdentity> ChannelIdentities => Set<ChannelIdentity>();

    public DbSet<RiskFlag> RiskFlags => Set<RiskFlag>();

    public DbSet<MergeSuggestion> MergeSuggestions => Set<MergeSuggestion>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Finds every IEntityTypeConfiguration in Closr.Data, so the modules never edit this method.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ClosrDbContext).Assembly);
    }
}
