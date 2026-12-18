using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels;

public class KlinikVM
{
    [Required(ErrorMessage = "{0} zorunludur.")]
    [StringLength(100, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Klinik Adı")]
    public string Ad { get; set; } = "";

    [Required(ErrorMessage = "{0} zorunludur.")]
    [DataType(DataType.Time)]
    [Display(Name = "Açılış Saati")]
    public TimeOnly? AcilisSaati { get; set; }

    [Required(ErrorMessage = "{0} zorunludur.")]
    [DataType(DataType.Time)]
    [Display(Name = "Kapanış Saati")]
    public TimeOnly? KapanisSaati { get; set; }
}
