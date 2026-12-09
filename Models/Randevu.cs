namespace VetKlinik.Models;

// Ödev 4: randevu detayları (hizmet, süre, ücret, veteriner, hayvan, tarih)
public class Randevu
{
    public int Id { get; set; }

    public int EvcilHayvanId { get; set; }
    public EvcilHayvan? EvcilHayvan { get; set; }

    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }

    public int HizmetId { get; set; }
    public Hizmet? Hizmet { get; set; }

    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }

    // Randevu anındaki ücret, hizmet fiyatı sonradan değişse de korunur
    public decimal Ucret { get; set; }

    public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;

    // Ödev 3: tamamlanan randevu için veteriner notu
    public string? MuayeneNotu { get; set; }
}
