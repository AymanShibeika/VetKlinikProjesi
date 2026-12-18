using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.Services;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

[Authorize(Roles = "Uye")]
public class RandevuController : Controller
{
    private readonly AppDbContext _db;
    private readonly UserManager<Kullanici> _userManager;
    private readonly RandevuServisi _randevuServisi;

    public RandevuController(AppDbContext db, UserManager<Kullanici> userManager, RandevuServisi randevuServisi)
    {
        _db = db;
        _userManager = userManager;
        _randevuServisi = randevuServisi;
    }

    public IActionResult Index()
    {
        var userId = _userManager.GetUserId(User);
        var randevular = _db.Randevular
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Veteriner)
            .Include(r => r.Hizmet)
            .Where(r => r.EvcilHayvan!.SahipId == userId)
            .OrderByDescending(r => r.Baslangic)
            .ToList();
        return View(randevular);
    }

    public IActionResult Detay(int id)
    {
        var randevu = KendiRandevusu(id);
        if (randevu == null) return NotFound();
        return View(randevu);
    }

    public IActionResult Al()
    {
        ListeleriDoldur();
        return View(new RandevuAlVM { Tarih = DateOnly.FromDateTime(DateTime.Today.AddDays(1)) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Al(RandevuAlVM vm)
    {
        if (!ModelState.IsValid)
        {
            ListeleriDoldur();
            return View(vm);
        }

        var baslangic = vm.Tarih!.Value.ToDateTime(vm.Saat!.Value);
        var sonuc = _randevuServisi.Olustur(_userManager.GetUserId(User)!, vm.HayvanId!.Value, vm.VeterinerId!.Value, vm.HizmetId!.Value, baslangic);
        if (!sonuc.Basarili)
        {
            // Ödev 4: çakışma varsa kullanıcıya uyarı gösterilir
            ModelState.AddModelError("", sonuc.Hata!);
            ListeleriDoldur();
            return View(vm);
        }

        TempData["Mesaj"] = "Randevu talebiniz alındı. Onay bekleniyor.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Duzenle(int id)
    {
        var randevu = KendiRandevusu(id);
        if (randevu == null) return NotFound();
        if (randevu.Durum != RandevuDurumu.Bekliyor)
        {
            TempData["Hata"] = "Sadece onay bekleyen randevular değiştirilebilir.";
            return RedirectToAction(nameof(Index));
        }

        var vm = new RandevuAlVM
        {
            Id = randevu.Id,
            HayvanId = randevu.EvcilHayvanId,
            HizmetId = randevu.HizmetId,
            VeterinerId = randevu.VeterinerId,
            Tarih = DateOnly.FromDateTime(randevu.Baslangic),
            Saat = TimeOnly.FromDateTime(randevu.Baslangic)
        };
        ListeleriDoldur();
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Duzenle(RandevuAlVM vm)
    {
        if (!ModelState.IsValid)
        {
            ListeleriDoldur();
            return View(vm);
        }

        var baslangic = vm.Tarih!.Value.ToDateTime(vm.Saat!.Value);
        var sonuc = _randevuServisi.Guncelle(vm.Id, _userManager.GetUserId(User)!, vm.HayvanId!.Value, vm.VeterinerId!.Value, vm.HizmetId!.Value, baslangic);
        if (!sonuc.Basarili)
        {
            ModelState.AddModelError("", sonuc.Hata!);
            ListeleriDoldur();
            return View(vm);
        }

        TempData["Mesaj"] = "Randevu güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Iptal(int id)
    {
        var randevu = KendiRandevusu(id);
        if (randevu == null) return NotFound();
        if (randevu.Durum != RandevuDurumu.Bekliyor)
        {
            TempData["Hata"] = "Sadece onay bekleyen randevular iptal edilebilir.";
            return RedirectToAction(nameof(Index));
        }
        return View(randevu);
    }

    [HttpPost, ActionName("Iptal")]
    [ValidateAntiForgeryToken]
    public IActionResult IptalOnay(int id)
    {
        var randevu = KendiRandevusu(id);
        if (randevu == null) return NotFound();
        if (randevu.Durum != RandevuDurumu.Bekliyor)
        {
            TempData["Hata"] = "Sadece onay bekleyen randevular iptal edilebilir.";
            return RedirectToAction(nameof(Index));
        }

        _db.Randevular.Remove(randevu);
        _db.SaveChanges();

        TempData["Mesaj"] = "Randevu iptal edildi.";
        return RedirectToAction(nameof(Index));
    }

    // Ödev B: sadece kendi hayvanının randevusu
    private Randevu? KendiRandevusu(int id)
    {
        var userId = _userManager.GetUserId(User);
        return _db.Randevular
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Veteriner)
            .Include(r => r.Hizmet)
            .FirstOrDefault(r => r.Id == id && r.EvcilHayvan!.SahipId == userId);
    }

    private void ListeleriDoldur()
    {
        var userId = _userManager.GetUserId(User);
        ViewBag.Hayvanlar = new SelectList(_db.EvcilHayvanlar.Where(h => h.SahipId == userId).OrderBy(h => h.Ad).ToList(), "Id", "Ad");
        ViewBag.Hizmetler = _db.Hizmetler.OrderBy(h => h.Ad).ToList()
            .Select(h => new SelectListItem($"{h.Ad} ({h.SureDakika} dk, {h.Ucret:N0} TL)", h.Id.ToString()));
        ViewBag.Veterinerler = _db.Veterinerler.OrderBy(v => v.AdSoyad).ToList()
            .Select(v => new SelectListItem($"{v.AdSoyad} - {v.Uzmanlik}", v.Id.ToString()));
    }
}
