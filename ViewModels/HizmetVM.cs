using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels;

public class HizmetVM
{
    public int Id { get; set; }

    [Required(ErrorMessage = "{0} zorunludur.")]
    [StringLength(100, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Hizmet Adı")]
    public string Ad { get; set; } = "";

    [Required(ErrorMessage = "{0} zorunludur.")]
    [Range(5, 480, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
    [Display(Name = "Süre (dakika)")]
    public int? SureDakika { get; set; }

    [Required(ErrorMessage = "{0} zorunludur.")]
    [Range(1, 100000, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
    [Display(Name = "Ücret (TL)")]
    public decimal? Ucret { get; set; }
}
