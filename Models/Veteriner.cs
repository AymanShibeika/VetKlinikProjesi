namespace VetKlinik.Models;

public class Veteriner
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = "";

    // Ödev 2: uzmanlık alanı
    public string Uzmanlik { get; set; } = "";

    public string KullaniciId { get; set; } = "";
    public Kullanici? Kullanici { get; set; }

    // Ödev 2: verebildiği hizmetler (çoka çok, ara tabloyu EF oluşturur)
    public List<Hizmet> Hizmetler { get; set; } = new();

    public List<Musaitlik> Musaitlikler { get; set; } = new();
}
