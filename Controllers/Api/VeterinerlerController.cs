using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Dtos;
using VetKlinik.Services;

namespace VetKlinik.Controllers.Api;

// Ödev 5: REST API, entity yerine DTO döner
[ApiController]
[Route("api/veterinerler")]
public class VeterinerlerController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly RandevuServisi _randevuServisi;

    public VeterinerlerController(AppDbContext db, RandevuServisi randevuServisi)
    {
        _db = db;
        _randevuServisi = randevuServisi;
    }

    // GET /api/veterinerler
    [HttpGet]
    public ActionResult<List<VeterinerDto>> Listele()
    {
        var liste = _db.Veterinerler
            .Include(v => v.Hizmetler)
            .OrderBy(v => v.AdSoyad)
            .Select(v => new VeterinerDto
            {
                Id = v.Id,
                AdSoyad = v.AdSoyad,
                Uzmanlik = v.Uzmanlik,
                Hizmetler = v.Hizmetler.Select(h => h.Ad).ToList()
            })
            .ToList();
        return Ok(liste);
    }

    // GET /api/veterinerler/uygun?hizmetId=1&tarih=2026-12-14
    // Ödev 5: LINQ filtreleme (müsaitlik + çakışma)
    [HttpGet("uygun")]
    public ActionResult<List<UygunSaatDto>> Uygun(int? hizmetId, DateOnly? tarih)
    {
        if (hizmetId == null || tarih == null)
            return BadRequest("hizmetId ve tarih zorunludur.");
        if (tarih < DateOnly.FromDateTime(DateTime.Today))
            return BadRequest("Geçmiş bir tarih seçilemez.");
        if (!_db.Hizmetler.Any(h => h.Id == hizmetId))
            return NotFound("Hizmet bulunamadı.");

        return Ok(_randevuServisi.UygunSaatler(hizmetId.Value, tarih.Value));
    }
}
