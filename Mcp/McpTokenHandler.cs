using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using VetKlinik.Models;

namespace VetKlinik.Mcp;

// Ödev 6: MCP isteği "Authorization: Bearer <token>" başlığıyla gelir, token sahibi kullanıcı bulunur
public class McpTokenHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly UserManager<Kullanici> _userManager;

    public McpTokenHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder,
        UserManager<Kullanici> userManager) : base(options, logger, encoder)
    {
        _userManager = userManager;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var baslik = Request.Headers.Authorization.ToString();
        if (!baslik.StartsWith("Bearer "))
            return AuthenticateResult.Fail("Token gönderilmedi.");

        var token = baslik.Substring("Bearer ".Length).Trim();
        var kullanici = await _userManager.Users.FirstOrDefaultAsync(k => k.McpToken == token);
        if (kullanici == null)
            return AuthenticateResult.Fail("Geçersiz token.");

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, kullanici.Id),
            new Claim(ClaimTypes.Name, kullanici.UserName!)
        };
        foreach (var rol in await _userManager.GetRolesAsync(kullanici))
            claims.Add(new Claim(ClaimTypes.Role, rol));

        var kimlik = new ClaimsIdentity(claims, Scheme.Name);
        return AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(kimlik), Scheme.Name));
    }
}
