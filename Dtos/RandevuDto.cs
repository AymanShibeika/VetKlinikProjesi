namespace VetKlinik.Dtos;

public class RandevuDto
{
    public int Id { get; set; }
    public string HayvanAdi { get; set; } = "";
    public string VeterinerAdi { get; set; } = "";
    public string HizmetAdi { get; set; } = "";
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public decimal Ucret { get; set; }
    public string Durum { get; set; } = "";
    public string? MuayeneNotu { get; set; }
}
