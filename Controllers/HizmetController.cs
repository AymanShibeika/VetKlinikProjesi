using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

// Ödev B: Hizmet CRUD (yalnızca admin)
[Authorize(Roles = "Admin")]
public class HizmetController : Controller
{
    private readonly AppDbContext _db;

    public HizmetController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        var hizmetler = _db.Hizmetler.OrderBy(h => h.Ad).ToList();
        return View(hizmetler);
    }

    public IActionResult Ekle()
    {
        return View(new HizmetVM());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Ekle(HizmetVM vm)
    {
        if (!ModelState.IsValid) return View(vm);

        _db.Hizmetler.Add(new Hizmet { Ad = vm.Ad, SureDakika = vm.SureDakika!.Value, Ucret = vm.Ucret!.Value });
        _db.SaveChanges();

        TempData["Mesaj"] = "Hizmet eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Duzenle(int id)
    {
        var hizmet = _db.Hizmetler.Find(id);
        if (hizmet == null) return NotFound();

        var vm = new HizmetVM { Id = hizmet.Id, Ad = hizmet.Ad, SureDakika = hizmet.SureDakika, Ucret = hizmet.Ucret };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Duzenle(HizmetVM vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var hizmet = _db.Hizmetler.Find(vm.Id);
        if (hizmet == null) return NotFound();

        hizmet.Ad = vm.Ad;
        hizmet.SureDakika = vm.SureDakika!.Value;
        hizmet.Ucret = vm.Ucret!.Value;
        _db.SaveChanges();

        TempData["Mesaj"] = "Hizmet güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Sil(int id)
    {
        var hizmet = _db.Hizmetler.Find(id);
        if (hizmet == null) return NotFound();
        return View(hizmet);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public IActionResult SilOnay(int id)
    {
        var hizmet = _db.Hizmetler.Find(id);
        if (hizmet == null) return NotFound();

        if (_db.Randevular.Any(r => r.HizmetId == id))
        {
            TempData["Hata"] = "Bu hizmete ait randevular olduğu için silinemez.";
            return RedirectToAction(nameof(Index));
        }

        _db.Hizmetler.Remove(hizmet);
        _db.SaveChanges();

        TempData["Mesaj"] = "Hizmet silindi.";
        return RedirectToAction(nameof(Index));
    }
}
