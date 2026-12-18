using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

// Ödev B: Veteriner CRUD (yalnızca admin)
[Authorize(Roles = "Admin")]
public class VeterinerController : Controller
{
    private readonly AppDbContext _db;
    private readonly UserManager<Kullanici> _userManager;

    public VeterinerController(AppDbContext db, UserManager<Kullanici> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public IActionResult Index()
    {
        var veterinerler = _db.Veterinerler
            .Include(v => v.Hizmetler)
            .Include(v => v.Musaitlikler)
            .Include(v => v.Kullanici)
            .OrderBy(v => v.AdSoyad)
            .ToList();
        return View(veterinerler);
    }

    public IActionResult Ekle()
    {
        ViewBag.Hizmetler = _db.Hizmetler.OrderBy(h => h.Ad).ToList();
        return View(new VeterinerEkleVM());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(VeterinerEkleVM vm)
    {
        if (await _userManager.FindByEmailAsync(vm.Email) != null)
            ModelState.AddModelError("Email", "Bu e-posta ile kayıtlı bir kullanıcı var.");

        if (!ModelState.IsValid)
        {
            ViewBag.Hizmetler = _db.Hizmetler.OrderBy(h => h.Ad).ToList();
            return View(vm);
        }

        // Veterinerin kendi paneline girebilmesi için kullanıcı hesabı da açılır
        var kullanici = new Kullanici { UserName = vm.Email, Email = vm.Email, AdSoyad = vm.AdSoyad };
        var sonuc = await _userManager.CreateAsync(kullanici, vm.Sifre);
        if (!sonuc.Succeeded)
        {
            foreach (var hata in sonuc.Errors)
                ModelState.AddModelError("", hata.Description);
            ViewBag.Hizmetler = _db.Hizmetler.OrderBy(h => h.Ad).ToList();
            return View(vm);
        }
        await _userManager.AddToRoleAsync(kullanici, "Veteriner");

        var veteriner = new Veteriner
        {
            AdSoyad = vm.AdSoyad,
            Uzmanlik = vm.Uzmanlik,
            KullaniciId = kullanici.Id,
            Hizmetler = _db.Hizmetler.Where(h => vm.SeciliHizmetIdler.Contains(h.Id)).ToList()
        };
        _db.Veterinerler.Add(veteriner);
        _db.SaveChanges();

        TempData["Mesaj"] = "Veteriner eklendi. Şimdi müsaitlik saatlerini ekleyebilirsiniz.";
        return RedirectToAction(nameof(Duzenle), new { id = veteriner.Id });
    }

    public IActionResult Duzenle(int id)
    {
        var veteriner = _db.Veterinerler.Include(v => v.Hizmetler).FirstOrDefault(v => v.Id == id);
        if (veteriner == null) return NotFound();

        var vm = new VeterinerDuzenleVM
        {
            Id = veteriner.Id,
            AdSoyad = veteriner.AdSoyad,
            Uzmanlik = veteriner.Uzmanlik,
            SeciliHizmetIdler = veteriner.Hizmetler.Select(h => h.Id).ToList()
        };
        DuzenleSayfasiniDoldur(id);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Duzenle(VeterinerDuzenleVM vm)
    {
        if (!ModelState.IsValid)
        {
            DuzenleSayfasiniDoldur(vm.Id);
            return View(vm);
        }

        var veteriner = _db.Veterinerler.Include(v => v.Hizmetler).FirstOrDefault(v => v.Id == vm.Id);
        if (veteriner == null) return NotFound();

        veteriner.AdSoyad = vm.AdSoyad;
        veteriner.Uzmanlik = vm.Uzmanlik;
        veteriner.Hizmetler.Clear();
        veteriner.Hizmetler.AddRange(_db.Hizmetler.Where(h => vm.SeciliHizmetIdler.Contains(h.Id)));
        _db.SaveChanges();

        TempData["Mesaj"] = "Veteriner güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Sil(int id)
    {
        var veteriner = _db.Veterinerler.Include(v => v.Kullanici).FirstOrDefault(v => v.Id == id);
        if (veteriner == null) return NotFound();
        return View(veteriner);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        var veteriner = _db.Veterinerler.Find(id);
        if (veteriner == null) return NotFound();

        if (_db.Randevular.Any(r => r.VeterinerId == id))
        {
            TempData["Hata"] = "Bu veterinere ait randevular olduğu için silinemez.";
            return RedirectToAction(nameof(Index));
        }

        var kullanici = await _userManager.FindByIdAsync(veteriner.KullaniciId);
        _db.Veterinerler.Remove(veteriner);
        _db.SaveChanges();
        if (kullanici != null)
            await _userManager.DeleteAsync(kullanici);

        TempData["Mesaj"] = "Veteriner silindi.";
        return RedirectToAction(nameof(Index));
    }

    // Ödev 2: veterinerin müsaitlik saatleri
    public IActionResult MusaitlikEkle(int id)
    {
        var veteriner = _db.Veterinerler.Find(id);
        if (veteriner == null) return NotFound();

        ViewBag.VeterinerAdi = veteriner.AdSoyad;
        ViewBag.Gunler = GunListesi();
        return View(new MusaitlikVM { VeterinerId = id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult MusaitlikEkle(MusaitlikVM vm)
    {
        var veteriner = _db.Veterinerler.Find(vm.VeterinerId);
        if (veteriner == null) return NotFound();

        var klinik = _db.Klinikler.First();
        if (vm.Baslangic >= vm.Bitis)
            ModelState.AddModelError("Bitis", "Bitiş saati başlangıçtan sonra olmalıdır.");
        else if (vm.Baslangic < klinik.AcilisSaati || vm.Bitis > klinik.KapanisSaati)
            ModelState.AddModelError("", $"Saatler klinik çalışma saatleri ({klinik.AcilisSaati:HH\\:mm} - {klinik.KapanisSaati:HH\\:mm}) içinde olmalıdır.");
        else if (_db.Musaitlikler.Any(m => m.VeterinerId == vm.VeterinerId && m.Gun == vm.Gun
                                           && m.Baslangic < vm.Bitis && vm.Baslangic < m.Bitis))
            ModelState.AddModelError("", "Bu gün için çakışan bir müsaitlik zaten var.");

        if (!ModelState.IsValid)
        {
            ViewBag.VeterinerAdi = veteriner.AdSoyad;
            ViewBag.Gunler = GunListesi();
            return View(vm);
        }

        _db.Musaitlikler.Add(new Musaitlik
        {
            VeterinerId = vm.VeterinerId,
            Gun = vm.Gun!.Value,
            Baslangic = vm.Baslangic!.Value,
            Bitis = vm.Bitis!.Value
        });
        _db.SaveChanges();

        TempData["Mesaj"] = "Müsaitlik eklendi.";
        return RedirectToAction(nameof(Duzenle), new { id = vm.VeterinerId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult MusaitlikSil(int id)
    {
        var musaitlik = _db.Musaitlikler.Find(id);
        if (musaitlik == null) return NotFound();

        _db.Musaitlikler.Remove(musaitlik);
        _db.SaveChanges();

        TempData["Mesaj"] = "Müsaitlik silindi.";
        return RedirectToAction(nameof(Duzenle), new { id = musaitlik.VeterinerId });
    }

    private void DuzenleSayfasiniDoldur(int veterinerId)
    {
        ViewBag.Hizmetler = _db.Hizmetler.OrderBy(h => h.Ad).ToList();
        ViewBag.Musaitlikler = _db.Musaitlikler
            .Where(m => m.VeterinerId == veterinerId)
            .ToList()
            .OrderBy(m => ((int)m.Gun + 6) % 7)
            .ThenBy(m => m.Baslangic)
            .ToList();
    }

    // Pazartesi ile başlayan Türkçe gün listesi
    private List<SelectListItem> GunListesi()
    {
        var gunler = new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday,
                             DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday };
        return gunler.Select(g => new SelectListItem(CultureInfo.CurrentCulture.DateTimeFormat.GetDayName(g), g.ToString())).ToList();
    }
}
