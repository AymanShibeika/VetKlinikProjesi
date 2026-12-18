using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.ViewComponents;

// Menüde onay bekleyen randevu sayısını gösterir
public class BekleyenRandevuRozetiViewComponent : ViewComponent
{
    private readonly AppDbContext _db;
    private readonly UserManager<Kullanici> _userManager;

    public BekleyenRandevuRozetiViewComponent(AppDbContext db, UserManager<Kullanici> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public IViewComponentResult Invoke()
    {
        var sorgu = _db.Randevular.Where(r => r.Durum == RandevuDurumu.Bekliyor);

        if (!UserClaimsPrincipal.IsInRole("Admin"))
        {
            var userId = _userManager.GetUserId(UserClaimsPrincipal);
            sorgu = sorgu.Where(r => r.Veteriner!.KullaniciId == userId);
        }

        return View(sorgu.Count());
    }
}
