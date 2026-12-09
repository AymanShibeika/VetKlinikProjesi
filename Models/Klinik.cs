namespace VetKlinik.Models;

// Ödev 1: tek klinik, çalışma saatleri
public class Klinik
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public TimeOnly AcilisSaati { get; set; }
    public TimeOnly KapanisSaati { get; set; }
}
