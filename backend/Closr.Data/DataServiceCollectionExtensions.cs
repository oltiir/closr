using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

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

        return services;
    }
}
