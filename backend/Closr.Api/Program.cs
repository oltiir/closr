using System.Text.Json.Serialization;
using Closr.Api;
using Closr.Business;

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

app.MapControllers();

// "Healthy" when the API can reach the database, "Unhealthy" (503) when it can't.
app.MapHealthChecks("/health");

app.Run();
