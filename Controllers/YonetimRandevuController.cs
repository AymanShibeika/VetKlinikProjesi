using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.Services;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

[Authorize(Roles = "Admin,Veteriner")]
public class YonetimRandevuController : Controller
{
    private readonly AppDbContext _db;
    private readonly UserManager<Kullanici> _userManager;
    private readonly RandevuServisi _randevuServisi;

    public YonetimRandevuController(AppDbContext db, UserManager<Kullanici> userManager, RandevuServisi randevuServisi)
    {
        _db = db;
        _userManager = userManager;
        _randevuServisi = randevuServisi;
    }

    public IActionResult Index(RandevuDurumu? durum)
    {
        var userId = _userManager.GetUserId(User);
        var sorgu = _db.Randevular
            .Include(r => r.EvcilHayvan).ThenInclude(h => h!.Sahip)
            .Include(r => r.Veteriner)
            .Include(r => r.Hizmet)
            .AsQueryable();

        // Ödev B: veteriner sadece kendi randevularını görür
        if (!User.IsInRole("Admin"))
            sorgu = sorgu.Where(r => r.Veteriner!.KullaniciId == userId);

        if (durum != null)
            sorgu = sorgu.Where(r => r.Durum == durum);

        ViewBag.Durum = durum;
        return View(sorgu.OrderBy(r => r.Baslangic).ToList());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Onayla(int id)
    {
        return DurumDegistir(id, RandevuDurumu.Onaylandi, "Randevu onaylandı.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Reddet(int id)
    {
        return DurumDegistir(id, RandevuDurumu.Reddedildi, "Randevu reddedildi.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Tamamla(int id)
    {
        return DurumDegistir(id, RandevuDurumu.Tamamlandi, "Randevu tamamlandı olarak işaretlendi.");
    }

    [Authorize(Roles = "Veteriner")]
    public IActionResult NotGir(int id)
    {
        var userId = _userManager.GetUserId(User);
        var randevu = _db.Randevular
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Hizmet)
            .FirstOrDefault(r => r.Id == id && r.Veteriner!.KullaniciId == userId);
        if (randevu == null) return NotFound();

        ViewBag.Randevu = randevu;
        return View(new MuayeneNotuVM { RandevuId = id, MuayeneNotu = randevu.MuayeneNotu ?? "" });
    }

    [HttpPost]
    [Authorize(Roles = "Veteriner")]
    [ValidateAntiForgeryToken]
    public IActionResult NotGir(MuayeneNotuVM vm)
    {
        var userId = _userManager.GetUserId(User);
        var randevu = _db.Randevular
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Hizmet)
            .FirstOrDefault(r => r.Id == vm.RandevuId && r.Veteriner!.KullaniciId == userId);
        if (randevu == null) return NotFound();

        if (!ModelState.IsValid)
        {
            ViewBag.Randevu = randevu;
            return View(vm);
        }

        var sonuc = _randevuServisi.NotGir(vm.RandevuId, vm.MuayeneNotu, userId!);
        if (!sonuc.Basarili)
        {
            ModelState.AddModelError("", sonuc.Hata!);
            ViewBag.Randevu = randevu;
            return View(vm);
        }

        TempData["Mesaj"] = "Muayene notu kaydedildi.";
        return RedirectToAction(nameof(Index));
    }

    private IActionResult DurumDegistir(int id, RandevuDurumu yeniDurum, string mesaj)
    {
        var sonuc = _randevuServisi.DurumDegistir(id, yeniDurum, _userManager.GetUserId(User)!, User.IsInRole("Admin"));
        if (sonuc.Basarili)
            TempData["Mesaj"] = mesaj;
        else
            TempData["Hata"] = sonuc.Hata;
        return RedirectToAction(nameof(Index));
    }
}
