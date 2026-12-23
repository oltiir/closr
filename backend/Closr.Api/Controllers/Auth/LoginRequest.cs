namespace Closr.Api.Controllers.Auth;

/// <summary>The body of POST /api/auth/login.</summary>
public class LoginRequest
{
    public required string Email { get; init; }

    public required string Password { get; init; }
}
