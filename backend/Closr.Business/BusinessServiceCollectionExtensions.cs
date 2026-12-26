using Closr.Business.Inbox;
using Closr.Business.Inbox.Assistant;
using Closr.Business.Inbox.Channels;
using Closr.Business.Orders;
using Closr.Business.Customers;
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

        services.AddScoped<IInboxService, InboxService>();
        services.AddScoped<IReplyStrategy, KeywordReplyStrategy>();
        services.AddScoped<ChannelFactory>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<ICustomerService, CustomerService>();
        return services;
    }

    /// <summary>
    /// Brings the database up to date with every module's migrations. The API calls this at startup
    /// in development.
    /// </summary>
    public static void UpdateClosrDatabase(this IServiceProvider services)
    {
        services.MigrateClosrData();
    }
}
