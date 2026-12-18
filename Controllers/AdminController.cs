using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

// Ödev B: admin paneli
[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly AppDbContext _db;

    public AdminController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        ViewBag.HizmetSayisi = _db.Hizmetler.Count();
        ViewBag.VeterinerSayisi = _db.Veterinerler.Count();
        ViewBag.HayvanSayisi = _db.EvcilHayvanlar.Count();
        ViewBag.RandevuSayisi = _db.Randevular.Count();
        ViewBag.BekleyenSayisi = _db.Randevular.Count(r => r.Durum == RandevuDurumu.Bekliyor);
        return View();
    }

    // Ödev 1: klinik adı ve çalışma saatleri
    public IActionResult KlinikAyarlari()
    {
        var klinik = _db.Klinikler.First();
        var vm = new KlinikVM { Ad = klinik.Ad, AcilisSaati = klinik.AcilisSaati, KapanisSaati = klinik.KapanisSaati };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult KlinikAyarlari(KlinikVM vm)
    {
        if (vm.AcilisSaati >= vm.KapanisSaati)
            ModelState.AddModelError("KapanisSaati", "Kapanış saati açılış saatinden sonra olmalıdır.");

        if (!ModelState.IsValid) return View(vm);

        var klinik = _db.Klinikler.First();
        klinik.Ad = vm.Ad;
        klinik.AcilisSaati = vm.AcilisSaati!.Value;
        klinik.KapanisSaati = vm.KapanisSaati!.Value;
        _db.SaveChanges();

        TempData["Mesaj"] = "Klinik bilgileri kaydedildi.";
        return RedirectToAction(nameof(KlinikAyarlari));
    }

    // Ödev 5: sayfa veriyi /api/raporlar/hizmet-ciro adresinden jQuery ile alır
    public IActionResult Rapor()
    {
        return View();
    }
}
