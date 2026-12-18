using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Dtos;
using VetKlinik.Models;
using VetKlinik.Services;

namespace VetKlinik.Controllers.Api;

[ApiController]
[Route("api/hayvanlar")]
[Authorize]
public class HayvanlarController : ControllerBase
{
    private readonly AsiServisi _asiServisi;
    private readonly UserManager<Kullanici> _userManager;

    public HayvanlarController(AsiServisi asiServisi, UserManager<Kullanici> userManager)
    {
        _asiServisi = asiServisi;
        _userManager = userManager;
    }

    // GET /api/hayvanlar/1/asilar
    [HttpGet("{id}/asilar")]
    public ActionResult<AsiTakvimiDto> Asilar(int id)
    {
        var takvim = _asiServisi.AsiTakvimi(_userManager.GetUserId(User)!, id.ToString());
        if (takvim == null) return NotFound("Hayvan bulunamadı.");
        return Ok(takvim);
    }
}
