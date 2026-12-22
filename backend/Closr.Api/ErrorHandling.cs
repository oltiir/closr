using Closr.Business.Orders;
using Microsoft.AspNetCore.Diagnostics;

namespace Closr.Api;

/// <summary>
/// Turns the exceptions of the business layer into HTTP errors, so the controllers need no try/catch.
/// An exception that is not listed here stays a 500.
/// </summary>
public class ErrorHandling : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        (int Status, object Body)? error = exception switch
        {
            OutOfStockException e => (StatusCodes.Status409Conflict,
                new { error = "out_of_stock", series = e.Series, volume = e.Volume }),
            RiskNotAcknowledgedException => (StatusCodes.Status409Conflict,
                new { error = "risk_not_acknowledged" }),
            ArgumentException e => (StatusCodes.Status400BadRequest,
                new { error = "bad_request", message = e.Message }),
            KeyNotFoundException e => (StatusCodes.Status404NotFound,
                new { error = "not_found", message = e.Message }),
            InvalidOperationException e => (StatusCodes.Status409Conflict,
                new { error = "wrong_state", message = e.Message }),
            _ => null
        };

        if (error is null)
        {
            return false;
        }

        context.Response.StatusCode = error.Value.Status;
        await context.Response.WriteAsJsonAsync(error.Value.Body, cancellationToken);
        return true;
    }
}
