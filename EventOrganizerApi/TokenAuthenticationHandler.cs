using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace EventOrganizerApi;

public class TokenAuthenticationOptions :         
    AuthenticationSchemeOptions
{
    public const string DefaultScheme = "TokenAuthenticationScheme";
}

public class TokenAuthenticationHandler :         
    AuthenticationHandler<TokenAuthenticationOptions>
{
    readonly IConfiguration config;

    public TokenAuthenticationHandler         
        (IOptionsMonitor<TokenAuthenticationOptions> options, 
        ILoggerFactory logger, UrlEncoder encoder, IConfiguration config_)
        : base(options, logger, encoder)
    {
        config = config_;
    }
    
   protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        string? headerToken = Request.Headers.Authorization;
        string token = config["AdminToken"] ?? "";

        if (!string.IsNullOrEmpty(token) &&
            (string.IsNullOrEmpty(headerToken) || headerToken != $"Bearer {token}"))
        {
            return AuthenticateResult.Fail($"Invalid token.");
        }

        var claimsIdentity = new ClaimsIdentity
            (null, this.Scheme.Name);

        var claimsPrincipal = new ClaimsPrincipal 
            (claimsIdentity);

        return AuthenticateResult.Success
            (new AuthenticationTicket(claimsPrincipal, 
            this.Scheme.Name));
    }
}