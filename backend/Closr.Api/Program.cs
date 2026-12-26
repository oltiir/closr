using System.Text.Json.Serialization;
using Closr.Api;
using Closr.Business;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Closr")
    ?? throw new InvalidOperationException(
        "The connection string 'ConnectionStrings:Closr' is missing. " +
        "For local development it is in appsettings.Development.json; see 'Run it locally' in the README.");

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Enums travel as names ("Confirmed"), not numbers.
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ErrorHandling>();

builder.Services.AddClosrBusiness(connectionString);

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "closr";

        // The frontend shows the login page itself, so the API answers with a status and never redirects.
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Applies the teammates' new migrations to the local database, so nobody runs them by hand.
    app.Services.UpdateClosrDatabase();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

// Every /api route needs a signed-in agent. The simulator plays the customer, who has no account.
var api = app.MapControllers();
api.RequireAuthorization();
api.Add(endpoint =>
{
    if (endpoint is RouteEndpointBuilder route && route.RoutePattern.RawText?.StartsWith("api/simulator") == true)
    {
        endpoint.Metadata.Add(new AllowAnonymousAttribute());
    }
});

// "Healthy" when the API can reach the database, "Unhealthy" (503) when it can't.
app.MapHealthChecks("/health");

app.Run();
