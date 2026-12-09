namespace VetKlinik.Models;

// Ödev 2: veterinerin müsait olduğu gün ve saatler
public class Musaitlik
{
    public int Id { get; set; }
    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }
    public DayOfWeek Gun { get; set; }
    public TimeOnly Baslangic { get; set; }
    public TimeOnly Bitis { get; set; }
}
