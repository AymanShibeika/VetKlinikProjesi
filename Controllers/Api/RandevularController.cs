using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Dtos;
using VetKlinik.Models;
using VetKlinik.Services;

namespace VetKlinik.Controllers.Api;

[ApiController]
[Route("api/randevular")]
[Authorize(Roles = "Uye")]
public class RandevularController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly RandevuServisi _randevuServisi;
    private readonly UserManager<Kullanici> _userManager;

    public RandevularController(AppDbContext db, RandevuServisi randevuServisi, UserManager<Kullanici> userManager)
    {
        _db = db;
        _randevuServisi = randevuServisi;
        _userManager = userManager;
    }

    // GET /api/randevular/5
    [HttpGet("{id}")]
    public ActionResult<RandevuDto> Getir(int id)
    {
        var randevu = DtoBul(id);
        if (randevu == null) return NotFound();
        return Ok(randevu);
    }

    // POST /api/randevular
    [HttpPost]
    public ActionResult<RandevuDto> Olustur(RandevuOlusturDto dto)
    {
        var sonuc = _randevuServisi.Olustur(_userManager.GetUserId(User)!, dto.HayvanId!.Value, dto.VeterinerId!.Value, dto.HizmetId!.Value, dto.Baslangic!.Value);
        if (!sonuc.Basarili)
            return BadRequest(sonuc.Hata);

        // Ödev 5: başarılıysa 201 Created, kural hatasında 400
        return CreatedAtAction(nameof(Getir), new { id = sonuc.RandevuId }, DtoBul(sonuc.RandevuId!.Value));
    }

    private RandevuDto? DtoBul(int id)
    {
        var userId = _userManager.GetUserId(User);
        return _db.Randevular
            .Where(r => r.Id == id && r.EvcilHayvan!.SahipId == userId)
            .Select(r => new RandevuDto
            {
                Id = r.Id,
                HayvanAdi = r.EvcilHayvan!.Ad,
                VeterinerAdi = r.Veteriner!.AdSoyad,
                HizmetAdi = r.Hizmet!.Ad,
                Baslangic = r.Baslangic,
                Bitis = r.Bitis,
                Ucret = r.Ucret,
                Durum = r.Durum.ToString(),
                MuayeneNotu = r.MuayeneNotu
            })
            .FirstOrDefault();
    }
}
