using Closr.Data;
using Microsoft.Extensions.DependencyInjection;

namespace Closr.Business;

public static class BusinessServiceCollectionExtensions
{
    /// <summary>
    /// Sets up the business layer and, through it, the data layer.
    /// This is the only setup method the API calls. Each module registers its services here.
    /// </summary>
    public static IServiceCollection AddClosrBusiness(this IServiceCollection services, string connectionString)
    {
        services.AddClosrData(connectionString);

        return services;
    }
}
