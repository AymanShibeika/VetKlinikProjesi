using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Dtos;
using VetKlinik.Models;

namespace VetKlinik.Services;

// Randevu kuralları tek yerde; MVC, API ve MCP bu sınıfı kullanır
public class RandevuServisi
{
    private readonly AppDbContext _db;

    public RandevuServisi(AppDbContext db)
    {
        _db = db;
    }

    // Ödev 2: sadece veterinerin müsait olduğu saatler listelenir
    public List<UygunSaatDto> UygunSaatler(int hizmetId, DateOnly tarih)
    {
        var sonuc = new List<UygunSaatDto>();
        var hizmet = _db.Hizmetler.Find(hizmetId);
        if (hizmet == null) return sonuc;

        var klinik = _db.Klinikler.First();
        var acilis = tarih.ToDateTime(klinik.AcilisSaati);
        var kapanis = tarih.ToDateTime(klinik.KapanisSaati);

        var veterinerler = _db.Veterinerler
            .Include(v => v.Musaitlikler)
            .Where(v => v.Hizmetler.Any(h => h.Id == hizmetId))
            .ToList();

        foreach (var veteriner in veterinerler)
        {
            var gunBasi = tarih.ToDateTime(TimeOnly.MinValue);
            var gunSonu = gunBasi.AddDays(1);
            var randevular = _db.Randevular
                .Where(r => r.VeterinerId == veteriner.Id && r.Durum != RandevuDurumu.Reddedildi
                            && r.Baslangic >= gunBasi && r.Baslangic < gunSonu)
                .ToList();

            foreach (var m in veteriner.Musaitlikler.Where(m => m.Gun == tarih.DayOfWeek))
            {
                var bitisSiniri = tarih.ToDateTime(m.Bitis);
                for (var baslangic = tarih.ToDateTime(m.Baslangic); baslangic.AddMinutes(hizmet.SureDakika) <= bitisSiniri; baslangic = baslangic.AddMinutes(30))
                {
                    var bitis = baslangic.AddMinutes(hizmet.SureDakika);
                    if (baslangic < acilis || bitis > kapanis) continue;
                    if (baslangic <= DateTime.Now) continue;
                    if (randevular.Any(r => r.Baslangic < bitis && baslangic < r.Bitis)) continue;

                    sonuc.Add(new UygunSaatDto { VeterinerId = veteriner.Id, VeterinerAdi = veteriner.AdSoyad, Baslangic = baslangic });
                }
            }
        }

        return sonuc.OrderBy(s => s.Baslangic).ThenBy(s => s.VeterinerAdi).ToList();
    }

    public IslemSonucu Olustur(string kullaniciId, int hayvanId, int veterinerId, int hizmetId, DateTime baslangic)
    {
        var hata = Kontrol(kullaniciId, hayvanId, veterinerId, hizmetId, baslangic, null);
        if (hata != null) return new IslemSonucu { Basarili = false, Hata = hata };

        var hizmet = _db.Hizmetler.Find(hizmetId)!;
        var randevu = new Randevu
        {
            EvcilHayvanId = hayvanId,
            VeterinerId = veterinerId,
            HizmetId = hizmetId,
            Baslangic = baslangic,
            Bitis = baslangic.AddMinutes(hizmet.SureDakika),
            Ucret = hizmet.Ucret,
            // Ödev 4: yeni randevu onay bekler
            Durum = RandevuDurumu.Bekliyor
        };
        _db.Randevular.Add(randevu);
        _db.SaveChanges();

        return new IslemSonucu { Basarili = true, RandevuId = randevu.Id };
    }

    // Üye, onay bekleyen randevusunu değiştirebilir
    public IslemSonucu Guncelle(int randevuId, string kullaniciId, int hayvanId, int veterinerId, int hizmetId, DateTime baslangic)
    {
        var randevu = _db.Randevular.FirstOrDefault(r => r.Id == randevuId && r.EvcilHayvan!.SahipId == kullaniciId);
        if (randevu == null) return new IslemSonucu { Basarili = false, Hata = "Randevu bulunamadı." };
        if (randevu.Durum != RandevuDurumu.Bekliyor)
            return new IslemSonucu { Basarili = false, Hata = "Sadece onay bekleyen randevular değiştirilebilir." };

        var hata = Kontrol(kullaniciId, hayvanId, veterinerId, hizmetId, baslangic, randevuId);
        if (hata != null) return new IslemSonucu { Basarili = false, Hata = hata };

        var hizmet = _db.Hizmetler.Find(hizmetId)!;
        randevu.EvcilHayvanId = hayvanId;
        randevu.VeterinerId = veterinerId;
        randevu.HizmetId = hizmetId;
        randevu.Baslangic = baslangic;
        randevu.Bitis = baslangic.AddMinutes(hizmet.SureDakika);
        randevu.Ucret = hizmet.Ucret;
        _db.SaveChanges();

        return new IslemSonucu { Basarili = true, RandevuId = randevu.Id };
    }

    // Ödev 4: onay süreci. Admin tüm randevuları, veteriner sadece kendi randevularını yönetir
    public IslemSonucu DurumDegistir(int randevuId, RandevuDurumu yeniDurum, string kullaniciId, bool adminMi)
    {
        var randevu = _db.Randevular.Include(r => r.Veteriner).FirstOrDefault(r => r.Id == randevuId);
        if (randevu == null || (!adminMi && randevu.Veteriner!.KullaniciId != kullaniciId))
            return new IslemSonucu { Basarili = false, Hata = "Randevu bulunamadı." };

        var gecerli = (randevu.Durum == RandevuDurumu.Bekliyor && (yeniDurum == RandevuDurumu.Onaylandi || yeniDurum == RandevuDurumu.Reddedildi))
                      || (randevu.Durum == RandevuDurumu.Onaylandi && yeniDurum == RandevuDurumu.Tamamlandi);
        if (!gecerli)
            return new IslemSonucu { Basarili = false, Hata = "Bu randevunun durumu bu şekilde değiştirilemez." };

        randevu.Durum = yeniDurum;
        _db.SaveChanges();
        return new IslemSonucu { Basarili = true, RandevuId = randevu.Id };
    }

    // Ödev 3: tamamlanan randevuya veteriner muayene notu yazar
    public IslemSonucu NotGir(int randevuId, string not, string kullaniciId)
    {
        var randevu = _db.Randevular.FirstOrDefault(r => r.Id == randevuId && r.Veteriner!.KullaniciId == kullaniciId);
        if (randevu == null)
            return new IslemSonucu { Basarili = false, Hata = "Randevu bulunamadı." };
        if (randevu.Durum != RandevuDurumu.Tamamlandi)
            return new IslemSonucu { Basarili = false, Hata = "Muayene notu sadece tamamlanan randevuya yazılabilir." };

        randevu.MuayeneNotu = not;
        _db.SaveChanges();
        return new IslemSonucu { Basarili = true, RandevuId = randevu.Id };
    }

    private string? Kontrol(string kullaniciId, int hayvanId, int veterinerId, int hizmetId, DateTime baslangic, int? haricRandevuId)
    {
        if (!_db.EvcilHayvanlar.Any(h => h.Id == hayvanId && h.SahipId == kullaniciId))
            return "Seçilen hayvan size ait değil.";

        var hizmet = _db.Hizmetler.Find(hizmetId);
        var veteriner = _db.Veterinerler
            .Include(v => v.Hizmetler)
            .Include(v => v.Musaitlikler)
            .FirstOrDefault(v => v.Id == veterinerId);
        if (hizmet == null || veteriner == null)
            return "Veteriner veya hizmet bulunamadı.";

        if (!veteriner.Hizmetler.Any(h => h.Id == hizmetId))
            return $"{veteriner.AdSoyad} bu hizmeti vermiyor.";

        if (baslangic <= DateTime.Now)
            return "Geçmiş bir saate randevu alınamaz.";

        var bitis = baslangic.AddMinutes(hizmet.SureDakika);
        var basSaat = TimeOnly.FromDateTime(baslangic);
        var bitisSaat = TimeOnly.FromDateTime(bitis);
        var klinik = _db.Klinikler.First();

        if (bitis.Date != baslangic.Date || basSaat < klinik.AcilisSaati || bitisSaat > klinik.KapanisSaati)
            return $"Randevu klinik çalışma saatleri ({klinik.AcilisSaati:HH\\:mm} - {klinik.KapanisSaati:HH\\:mm}) içinde olmalıdır.";

        // Ödev 2: randevu sadece veterinerin müsait olduğu saatlere alınabilir
        if (!veteriner.Musaitlikler.Any(m => m.Gun == baslangic.DayOfWeek && basSaat >= m.Baslangic && bitisSaat <= m.Bitis))
            return $"{veteriner.AdSoyad} seçilen gün ve saatte müsait değil.";

        // Ödev 4: çakışma kontrolü (hizmet süresi dahil)
        var cakisma = _db.Randevular.Any(r => r.VeterinerId == veterinerId
                                              && r.Durum != RandevuDurumu.Reddedildi
                                              && r.Id != haricRandevuId
                                              && r.Baslangic < bitis && baslangic < r.Bitis);
        if (cakisma)
            return $"{veteriner.AdSoyad} bu saatte dolu. {hizmet.Ad} {hizmet.SureDakika} dakika sürdüğü için başka bir randevuyla çakışıyor.";

        return null;
    }
}
