using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Mak.AgentStudio.Api;

public sealed class ApiKeyAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var expected = Context.RequestServices.GetRequiredService<IConfiguration>()["MAK_API_KEY"];
        var supplied = Request.Headers["X-MAK-API-KEY"].ToString();
        if (string.IsNullOrWhiteSpace(expected) || !CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(supplied)))
            return Task.FromResult(AuthenticateResult.Fail("A valid MAK_API_KEY is required."));

        var actor = Request.Headers["X-MAK-ACTOR"].ToString();
        if (string.IsNullOrWhiteSpace(actor)) return Task.FromResult(AuthenticateResult.Fail("X-MAK-ACTOR is required."));
        var actorType = Context.RequestServices.GetRequiredService<IConfiguration>()["MAK_API_ACTOR_TYPE"] ?? "service";
        var identity = new ClaimsIdentity(Scheme.Name);
        identity.AddClaim(new Claim(ClaimTypes.Name, actor));
        identity.AddClaim(new Claim("actor_type", actorType));
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name)));
    }
}
