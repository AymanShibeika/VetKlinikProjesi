using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Dtos;

namespace VetKlinik.Services;

public class AsiServisi
{
    private readonly AppDbContext _db;

    public AsiServisi(AppDbContext db)
    {
        _db = db;
    }

    // Hayvan adı veya id ile aranır, sadece kullanıcının kendi hayvanlarına bakılır
    public AsiTakvimiDto? AsiTakvimi(string kullaniciId, string hayvanAdiVeyaId)
    {
        var sorgu = _db.EvcilHayvanlar.Include(h => h.Asilar).Where(h => h.SahipId == kullaniciId);

        var hayvan = int.TryParse(hayvanAdiVeyaId, out var id)
            ? sorgu.FirstOrDefault(h => h.Id == id)
            : sorgu.FirstOrDefault(h => h.Ad.ToLower() == hayvanAdiVeyaId.Trim().ToLower());
        if (hayvan == null) return null;

        var bugun = DateOnly.FromDateTime(DateTime.Today);
        var asilar = hayvan.Asilar.OrderBy(a => a.YapildigiTarih)
            .Select(a => new AsiDto
            {
                Id = a.Id,
                AsiAdi = a.AsiAdi,
                YapildigiTarih = a.YapildigiTarih,
                SonrakiDozTarihi = a.SonrakiDozTarihi
            })
            .ToList();

        return new AsiTakvimiDto
        {
            HayvanId = hayvan.Id,
            HayvanAdi = hayvan.Ad,
            YapilanAsilar = asilar,
            YaklasanAsilar = asilar.Where(a => a.SonrakiDozTarihi >= bugun).OrderBy(a => a.SonrakiDozTarihi).ToList()
        };
    }
}
