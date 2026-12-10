using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Models;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

public class HesapController : Controller
{
    private readonly UserManager<Kullanici> _userManager;
    private readonly SignInManager<Kullanici> _signInManager;

    public HesapController(UserManager<Kullanici> userManager, SignInManager<Kullanici> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // Ödev B: kayıt sayfası
    public IActionResult Kayit()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Kayit(KayitVM vm)
    {
        if (await _userManager.FindByEmailAsync(vm.Email) != null)
            ModelState.AddModelError("Email", "Bu e-posta ile kayıtlı bir kullanıcı var.");

        if (!ModelState.IsValid) return View(vm);

        var kullanici = new Kullanici { UserName = vm.Email, Email = vm.Email, AdSoyad = vm.AdSoyad };
        var sonuc = await _userManager.CreateAsync(kullanici, vm.Sifre);
        if (!sonuc.Succeeded)
        {
            foreach (var hata in sonuc.Errors)
                ModelState.AddModelError("", hata.Description);
            return View(vm);
        }

        // Ödev 3: kayıt olan kişi hayvan sahibi (Uye) rolüyle başlar
        await _userManager.AddToRoleAsync(kullanici, "Uye");
        await _signInManager.SignInAsync(kullanici, isPersistent: false);

        TempData["Mesaj"] = "Kaydınız oluşturuldu. Hoş geldiniz!";
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Giris(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Giris(GirisVM vm, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(vm);

        var sonuc = await _signInManager.PasswordSignInAsync(vm.Email, vm.Sifre, vm.BeniHatirla, lockoutOnFailure: false);
        if (!sonuc.Succeeded)
        {
            ModelState.AddModelError("", "E-posta veya şifre hatalı.");
            return View(vm);
        }

        TempData["Mesaj"] = "Giriş yapıldı.";
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cikis()
    {
        await _signInManager.SignOutAsync();
        TempData["Mesaj"] = "Çıkış yapıldı.";
        return RedirectToAction("Index", "Home");
    }

    public IActionResult YetkisizErisim()
    {
        return View();
    }
}
