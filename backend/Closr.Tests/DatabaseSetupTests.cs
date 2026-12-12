using Closr.Business;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Closr.Tests;

public class DatabaseSetupTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void AddClosrBusiness_WithBlankConnectionString_Throws(string connectionString)
    {
        var services = new ServiceCollection();

        Assert.Throws<ArgumentException>(() => services.AddClosrBusiness(connectionString));
    }

    [Fact]
    public async Task AddClosrBusiness_WhenDatabaseIsUnreachable_ReportsUnhealthy()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddClosrBusiness("Host=localhost;Port=1;Database=closr;Username=closr;Password=closr;Timeout=2");
        using var provider = services.BuildServiceProvider();

        var report = await provider.GetRequiredService<HealthCheckService>().CheckHealthAsync();

        Assert.Equal(HealthStatus.Unhealthy, report.Status);
    }

    [Fact]
    public void UpdateClosrDatabase_WhenDatabaseIsUnreachable_SaysHowToStartIt()
    {
        var services = new ServiceCollection();
        services.AddClosrBusiness("Host=localhost;Port=1;Database=closr;Username=closr;Password=closr;Timeout=2");
        using var provider = services.BuildServiceProvider();

        var error = Assert.Throws<InvalidOperationException>(() => provider.UpdateClosrDatabase());

        Assert.Contains("docker compose up -d", error.Message);
    }
}
