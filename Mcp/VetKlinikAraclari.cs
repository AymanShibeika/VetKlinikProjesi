using System.ComponentModel;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;
using VetKlinik.Data;
using VetKlinik.Dtos;
using VetKlinik.Services;

namespace VetKlinik.Mcp;

// Ödev 6: MCP araçları, MVC ve API ile aynı servisleri kullanır
// Her araç token sahibinin kimliğiyle (ClaimsPrincipal) çalışır, sadece onun verisini görür
[McpServerToolType]
public class VetKlinikAraclari
{
    private readonly AppDbContext _db;
    private readonly RandevuServisi _randevuServisi;
    private readonly AsiServisi _asiServisi;

    public VetKlinikAraclari(AppDbContext db, RandevuServisi randevuServisi, AsiServisi asiServisi)
    {
        _db = db;
        _randevuServisi = randevuServisi;
        _asiServisi = asiServisi;
    }

    [McpServerTool(Name = "hizmetler"), Description("Klinikteki hizmetleri id, süre ve ücretleriyle listeler.")]
    public List<string> Hizmetler()
    {
        return _db.Hizmetler.OrderBy(h => h.Id).ToList()
            .Select(h => $"{h.Id}: {h.Ad} ({h.SureDakika} dk, {h.Ucret:N0} TL)")
            .ToList();
    }

    [McpServerTool(Name = "uygun_saatler"), Description("Verilen gün için bir hizmetin boş randevu saatlerini ve veterinerlerini listeler.")]
    public object UygunSaatler(
        [Description("Hizmet id (hizmetler aracından alınabilir)")] int hizmetId,
        [Description("Tarih, yyyy-MM-dd biçiminde")] DateOnly tarih)
    {
        if (tarih < DateOnly.FromDateTime(DateTime.Today))
            return "Geçmiş bir tarih seçilemez.";
        if (!_db.Hizmetler.Any(h => h.Id == hizmetId))
            return "Hizmet bulunamadı.";

        return _randevuServisi.UygunSaatler(hizmetId, tarih);
    }

    [McpServerTool(Name = "asi_takvimi"), Description("Kullanıcının hayvanının yapılan ve yaklaşan aşılarını gösterir.")]
    public object AsiTakvimi(ClaimsPrincipal user, [Description("Hayvanın adı, örn. Pamuk")] string hayvanAdi)
    {
        var takvim = _asiServisi.AsiTakvimi(user.FindFirstValue(ClaimTypes.NameIdentifier)!, hayvanAdi);
        if (takvim == null) return $"'{hayvanAdi}' adında bir hayvanınız bulunamadı.";
        return takvim;
    }

    [McpServerTool(Name = "randevularim"), Description("Kullanıcının hayvanlarına ait randevuları ve durumlarını listeler.")]
    public List<RandevuDto> Randevularim(ClaimsPrincipal user)
    {
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return _db.Randevular
            .Where(r => r.EvcilHayvan!.SahipId == userId)
            .OrderBy(r => r.Baslangic)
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
            .ToList();
    }

    // Ödev 6: veritabanına yazan araç
    [McpServerTool(Name = "randevu_olustur"), Description("Kullanıcının hayvanı için randevu talebi oluşturur. Randevu onay bekler durumunda kaydedilir.")]
    public string RandevuOlustur(ClaimsPrincipal user,
        [Description("Hayvanın adı, örn. Pamuk")] string hayvanAdi,
        [Description("Hizmet id")] int hizmetId,
        [Description("Veteriner id (uygun_saatler aracından alınabilir)")] int veterinerId,
        [Description("Randevu başlangıcı, yyyy-MM-ddTHH:mm biçiminde")] DateTime baslangic)
    {
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var hayvan = _db.EvcilHayvanlar.FirstOrDefault(h => h.SahipId == userId && h.Ad.ToLower() == hayvanAdi.Trim().ToLower());
        if (hayvan == null) return $"'{hayvanAdi}' adında bir hayvanınız bulunamadı.";

        var sonuc = _randevuServisi.Olustur(userId, hayvan.Id, veterinerId, hizmetId, baslangic);
        if (!sonuc.Basarili) return "Randevu oluşturulamadı: " + sonuc.Hata;

        return $"Randevu oluşturuldu (no: {sonuc.RandevuId}). Durum: onay bekliyor.";
    }
}
