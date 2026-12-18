using VetKlinik.Data;
using VetKlinik.Dtos;
using VetKlinik.Models;

namespace VetKlinik.Services;

public class RaporServisi
{
    private readonly AppDbContext _db;

    public RaporServisi(AppDbContext db)
    {
        _db = db;
    }

    // Ödev 5: LINQ ile hizmet bazında randevu sayısı ve ciro (GroupBy + Sum)
    public List<HizmetCiroDto> HizmetCiroRaporu(DateOnly? baslangic, DateOnly? bitis)
    {
        var sorgu = _db.Randevular.Where(r => r.Durum == RandevuDurumu.Onaylandi || r.Durum == RandevuDurumu.Tamamlandi);

        if (baslangic != null)
        {
            var bas = baslangic.Value.ToDateTime(TimeOnly.MinValue);
            sorgu = sorgu.Where(r => r.Baslangic >= bas);
        }
        if (bitis != null)
        {
            var son = bitis.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
            sorgu = sorgu.Where(r => r.Baslangic < son);
        }

        return sorgu
            .GroupBy(r => r.Hizmet!.Ad)
            .Select(g => new HizmetCiroDto
            {
                HizmetAdi = g.Key,
                RandevuSayisi = g.Count(),
                ToplamCiro = g.Sum(r => r.Ucret)
            })
            .OrderByDescending(x => x.ToplamCiro)
            .ToList();
    }
}
