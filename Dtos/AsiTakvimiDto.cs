namespace VetKlinik.Dtos;

public class AsiTakvimiDto
{
    public int HayvanId { get; set; }
    public string HayvanAdi { get; set; } = "";
    public List<AsiDto> YapilanAsilar { get; set; } = new();
    public List<AsiDto> YaklasanAsilar { get; set; } = new();
}
