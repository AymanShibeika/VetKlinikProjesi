using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Data;
using VetKlinik.Models;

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
}
