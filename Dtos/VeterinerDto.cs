namespace VetKlinik.Dtos;

public class VeterinerDto
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = "";
    public string Uzmanlik { get; set; } = "";
    public List<string> Hizmetler { get; set; } = new();
}
