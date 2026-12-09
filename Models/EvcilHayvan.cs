namespace VetKlinik.Models;

// Ödev 3: tür, ırk, doğum tarihi, kilo
public class EvcilHayvan
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public string Tur { get; set; } = "";
    public string Irk { get; set; } = "";
    public DateOnly DogumTarihi { get; set; }
    public decimal Kilo { get; set; }

    // Ödev 3: bir sahibin birden fazla hayvanı olabilir
    public string SahipId { get; set; } = "";
    public Kullanici? Sahip { get; set; }

    public List<AsiKaydi> Asilar { get; set; } = new();
}
