using Microsoft.AspNetCore.Identity;

namespace VetKlinik.Models;

public class Kullanici : IdentityUser
{
    public string AdSoyad { get; set; } = "";

    // MCP sunucusuna bağlanırken kullanılan kişisel anahtar
    public string? McpToken { get; set; }
}
