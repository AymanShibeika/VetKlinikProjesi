using System.Security.Cryptography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Models;

namespace VetKlinik.Controllers;

[Authorize]
public class ProfilController : Controller
{
    private readonly UserManager<Kullanici> _userManager;

    public ProfilController(UserManager<Kullanici> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var kullanici = await _userManager.GetUserAsync(User);
        if (kullanici == null) return NotFound();
        return View(kullanici);
    }

    // Ödev 6: MCP bağlantısı için kişisel token
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> YeniToken()
    {
        var kullanici = await _userManager.GetUserAsync(User);
        if (kullanici == null) return NotFound();

        kullanici.McpToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        await _userManager.UpdateAsync(kullanici);

        TempData["Mesaj"] = "Yeni MCP token oluşturuldu. Eski token artık çalışmaz.";
        return RedirectToAction(nameof(Index));
    }
}
