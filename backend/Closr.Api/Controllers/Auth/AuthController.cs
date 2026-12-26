using System.Security.Claims;
using Closr.Business.Inbox;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Closr.Api.Controllers.Auth;

/// <summary>Signs an agent in and out. The cookie holds who the agent is, never the password.</summary>
[ApiController]
[Route("api/auth")]
public class AuthController(IInboxService inbox) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<AgentInfo>> Login(LoginRequest request)
    {
        var agent = inbox.AuthenticateAgent(request.Email.Trim().ToLower(), request.Password);
        if (agent is null)
        {
            // The same answer for a wrong email and a wrong password, so nobody can find out which emails exist.
            return Unauthorized(new { error = "wrong_login", message = "That email and password don't match." });
        }

        var identity = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, agent.Id.ToString()),
                new Claim(ClaimTypes.Name, agent.Name),
                new Claim(ClaimTypes.Email, agent.Email)
            ],
            CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
        return agent;
    }

    [AllowAnonymous]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return NoContent();
    }

    /// <summary>Returns the agent of the cookie, so the frontend knows who is signed in after a refresh.</summary>
    [Authorize]
    [HttpGet("me")]
    public AgentInfo Me() => new(
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
        User.FindFirstValue(ClaimTypes.Name)!,
        User.FindFirstValue(ClaimTypes.Email)!);
}
