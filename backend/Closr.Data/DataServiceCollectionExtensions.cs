using Closr.Data.Inbox;
using Closr.Data.Orders;
using Closr.Data.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Closr.Data;

public static class DataServiceCollectionExtensions
{
    /// <summary>
    /// Connects <see cref="ClosrDbContext"/> to PostgreSQL and adds a "database" health check.
    /// Called only by Closr.Business, so the API never sees this layer.
    /// </summary>
    public static IServiceCollection AddClosrData(this IServiceCollection services, string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<ClosrDbContext>(options => options.UseNpgsql(connectionString));
        services.AddHealthChecks().AddDbContextCheck<ClosrDbContext>("database");

        services.AddScoped<IConversationRepository, ConversationRepository>();
        services.AddScoped<IAgentRepository, AgentRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IMergeSuggestionRepository, MergeSuggestionRepository>();
        services.AddScoped<IMergeSuggestionRepository, MergeSuggestionRepository>();
        return services;
    }

    /// <summary>
    /// Applies the migrations the database does not have yet. Called by Closr.Business when the API
    /// starts in development, so nobody has to run "dotnet ef database update" after pulling.
    /// </summary>
    public static void MigrateClosrData(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ClosrDbContext>();

        try
        {
            db.Database.Migrate();
        }
        catch (Exception ex) when (ex is NpgsqlException || ex.InnerException is NpgsqlException)
        {
            throw new InvalidOperationException(
                $"Could not reach the database at {db.Database.GetDbConnection().DataSource}. " +
                "Start it with 'docker compose up -d' from the repo root.", ex);
        }
    }
}
