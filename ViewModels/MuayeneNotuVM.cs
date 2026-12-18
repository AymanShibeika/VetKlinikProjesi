using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels;

public class MuayeneNotuVM
{
    public int RandevuId { get; set; }

    [Required(ErrorMessage = "{0} zorunludur.")]
    [StringLength(1000, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Muayene Notu")]
    public string MuayeneNotu { get; set; } = "";
}
