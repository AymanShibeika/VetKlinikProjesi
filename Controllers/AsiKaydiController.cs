using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

// Ödev 3: aşı kayıtları, her hayvan için ayrı listelenir
[Authorize(Roles = "Uye")]
public class AsiKaydiController : Controller
{
    private readonly AppDbContext _db;
    private readonly UserManager<Kullanici> _userManager;

    public AsiKaydiController(AppDbContext db, UserManager<Kullanici> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public IActionResult Index(int hayvanId)
    {
        var userId = _userManager.GetUserId(User);
        var hayvan = _db.EvcilHayvanlar
            .Include(h => h.Asilar)
            .FirstOrDefault(h => h.Id == hayvanId && h.SahipId == userId);
        if (hayvan == null) return NotFound();

        return View(hayvan);
    }

    public IActionResult Ekle(int hayvanId)
    {
        var hayvan = KendiHayvani(hayvanId);
        if (hayvan == null) return NotFound();

        ViewBag.HayvanAdi = hayvan.Ad;
        return View(new AsiKaydiVM { EvcilHayvanId = hayvanId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Ekle(AsiKaydiVM vm)
    {
        var hayvan = KendiHayvani(vm.EvcilHayvanId);
        if (hayvan == null) return NotFound();

        TarihleriKontrolEt(vm);
        if (!ModelState.IsValid)
        {
            ViewBag.HayvanAdi = hayvan.Ad;
            return View(vm);
        }

        _db.AsiKayitlari.Add(new AsiKaydi
        {
            EvcilHayvanId = hayvan.Id,
            AsiAdi = vm.AsiAdi,
            YapildigiTarih = vm.YapildigiTarih!.Value,
            SonrakiDozTarihi = vm.SonrakiDozTarihi
        });
        _db.SaveChanges();

        TempData["Mesaj"] = "Aşı kaydı eklendi.";
        return RedirectToAction(nameof(Index), new { hayvanId = hayvan.Id });
    }

    public IActionResult Duzenle(int id)
    {
        var asi = KendiAsisi(id);
        if (asi == null) return NotFound();

        ViewBag.HayvanAdi = asi.EvcilHayvan!.Ad;
        var vm = new AsiKaydiVM
        {
            Id = asi.Id,
            EvcilHayvanId = asi.EvcilHayvanId,
            AsiAdi = asi.AsiAdi,
            YapildigiTarih = asi.YapildigiTarih,
            SonrakiDozTarihi = asi.SonrakiDozTarihi
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Duzenle(AsiKaydiVM vm)
    {
        var asi = KendiAsisi(vm.Id);
        if (asi == null) return NotFound();

        TarihleriKontrolEt(vm);
        if (!ModelState.IsValid)
        {
            ViewBag.HayvanAdi = asi.EvcilHayvan!.Ad;
            return View(vm);
        }

        asi.AsiAdi = vm.AsiAdi;
        asi.YapildigiTarih = vm.YapildigiTarih!.Value;
        asi.SonrakiDozTarihi = vm.SonrakiDozTarihi;
        _db.SaveChanges();

        TempData["Mesaj"] = "Aşı kaydı güncellendi.";
        return RedirectToAction(nameof(Index), new { hayvanId = asi.EvcilHayvanId });
    }

    public IActionResult Sil(int id)
    {
        var asi = KendiAsisi(id);
        if (asi == null) return NotFound();
        return View(asi);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public IActionResult SilOnay(int id)
    {
        var asi = KendiAsisi(id);
        if (asi == null) return NotFound();

        _db.AsiKayitlari.Remove(asi);
        _db.SaveChanges();

        TempData["Mesaj"] = "Aşı kaydı silindi.";
        return RedirectToAction(nameof(Index), new { hayvanId = asi.EvcilHayvanId });
    }

    // Ödev B: sadece giriş yapan kullanıcının hayvanı
    private EvcilHayvan? KendiHayvani(int hayvanId)
    {
        var userId = _userManager.GetUserId(User);
        return _db.EvcilHayvanlar.FirstOrDefault(h => h.Id == hayvanId && h.SahipId == userId);
    }

    private AsiKaydi? KendiAsisi(int id)
    {
        var userId = _userManager.GetUserId(User);
        return _db.AsiKayitlari
            .Include(a => a.EvcilHayvan)
            .FirstOrDefault(a => a.Id == id && a.EvcilHayvan!.SahipId == userId);
    }

    private void TarihleriKontrolEt(AsiKaydiVM vm)
    {
        if (vm.YapildigiTarih > DateOnly.FromDateTime(DateTime.Today))
            ModelState.AddModelError("YapildigiTarih", "Yapıldığı tarih ileri bir tarih olamaz.");
        if (vm.SonrakiDozTarihi != null && vm.SonrakiDozTarihi <= vm.YapildigiTarih)
            ModelState.AddModelError("SonrakiDozTarihi", "Sonraki doz tarihi, yapıldığı tarihten sonra olmalıdır.");
    }
}
