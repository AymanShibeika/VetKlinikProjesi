using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

// Ödev 3: hayvan sahibi birden fazla evcil hayvan ekleyebilir
[Authorize(Roles = "Uye")]
public class EvcilHayvanController : Controller
{
    private readonly AppDbContext _db;
    private readonly UserManager<Kullanici> _userManager;

    public EvcilHayvanController(AppDbContext db, UserManager<Kullanici> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public IActionResult Index()
    {
        var userId = _userManager.GetUserId(User);
        var hayvanlar = _db.EvcilHayvanlar
            .Include(h => h.Asilar)
            .Where(h => h.SahipId == userId)
            .OrderBy(h => h.Ad)
            .ToList();
        return View(hayvanlar);
    }

    public IActionResult Ekle()
    {
        return View(new EvcilHayvanVM());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Ekle(EvcilHayvanVM vm)
    {
        if (vm.DogumTarihi > DateOnly.FromDateTime(DateTime.Today))
            ModelState.AddModelError("DogumTarihi", "Doğum tarihi ileri bir tarih olamaz.");

        if (!ModelState.IsValid) return View(vm);

        _db.EvcilHayvanlar.Add(new EvcilHayvan
        {
            Ad = vm.Ad,
            Tur = vm.Tur,
            Irk = vm.Irk,
            DogumTarihi = vm.DogumTarihi!.Value,
            Kilo = vm.Kilo!.Value,
            SahipId = _userManager.GetUserId(User)!
        });
        _db.SaveChanges();

        TempData["Mesaj"] = "Evcil hayvan eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Duzenle(int id)
    {
        // Ödev B: id değiştirilerek başkasının kaydına erişilemez
        var userId = _userManager.GetUserId(User);
        var hayvan = _db.EvcilHayvanlar.FirstOrDefault(h => h.Id == id && h.SahipId == userId);
        if (hayvan == null) return NotFound();

        var vm = new EvcilHayvanVM
        {
            Id = hayvan.Id,
            Ad = hayvan.Ad,
            Tur = hayvan.Tur,
            Irk = hayvan.Irk,
            DogumTarihi = hayvan.DogumTarihi,
            Kilo = hayvan.Kilo
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Duzenle(EvcilHayvanVM vm)
    {
        if (vm.DogumTarihi > DateOnly.FromDateTime(DateTime.Today))
            ModelState.AddModelError("DogumTarihi", "Doğum tarihi ileri bir tarih olamaz.");

        if (!ModelState.IsValid) return View(vm);

        var userId = _userManager.GetUserId(User);
        var hayvan = _db.EvcilHayvanlar.FirstOrDefault(h => h.Id == vm.Id && h.SahipId == userId);
        if (hayvan == null) return NotFound();

        hayvan.Ad = vm.Ad;
        hayvan.Tur = vm.Tur;
        hayvan.Irk = vm.Irk;
        hayvan.DogumTarihi = vm.DogumTarihi!.Value;
        hayvan.Kilo = vm.Kilo!.Value;
        _db.SaveChanges();

        TempData["Mesaj"] = "Evcil hayvan güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Sil(int id)
    {
        var userId = _userManager.GetUserId(User);
        var hayvan = _db.EvcilHayvanlar.FirstOrDefault(h => h.Id == id && h.SahipId == userId);
        if (hayvan == null) return NotFound();
        return View(hayvan);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public IActionResult SilOnay(int id)
    {
        var userId = _userManager.GetUserId(User);
        var hayvan = _db.EvcilHayvanlar.FirstOrDefault(h => h.Id == id && h.SahipId == userId);
        if (hayvan == null) return NotFound();

        if (_db.Randevular.Any(r => r.EvcilHayvanId == id))
        {
            TempData["Hata"] = "Randevu kaydı olan hayvan silinemez.";
            return RedirectToAction(nameof(Index));
        }

        _db.EvcilHayvanlar.Remove(hayvan);
        _db.SaveChanges();

        TempData["Mesaj"] = "Evcil hayvan silindi.";
        return RedirectToAction(nameof(Index));
    }
}
