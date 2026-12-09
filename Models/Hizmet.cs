namespace VetKlinik.Models;

// Ödev 1: hizmet türleri, süre ve ücret
public class Hizmet
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }

    public List<Veteriner> Veterinerler { get; set; } = new();
}
