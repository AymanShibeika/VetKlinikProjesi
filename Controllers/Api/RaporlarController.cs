using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Dtos;
using VetKlinik.Services;

namespace VetKlinik.Controllers.Api;

[ApiController]
[Route("api/raporlar")]
[Authorize(Roles = "Admin")]
public class RaporlarController : ControllerBase
{
    private readonly RaporServisi _raporServisi;

    public RaporlarController(RaporServisi raporServisi)
    {
        _raporServisi = raporServisi;
    }

    // GET /api/raporlar/hizmet-ciro?baslangic=2026-12-01&bitis=2026-12-31
    [HttpGet("hizmet-ciro")]
    public ActionResult<List<HizmetCiroDto>> HizmetCiro(DateOnly? baslangic, DateOnly? bitis)
    {
        return Ok(_raporServisi.HizmetCiroRaporu(baslangic, bitis));
    }
}
