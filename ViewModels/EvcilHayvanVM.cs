using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels;

public class EvcilHayvanVM
{
    public int Id { get; set; }

    [Required(ErrorMessage = "{0} zorunludur.")]
    [StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Adı")]
    public string Ad { get; set; } = "";

    [Required(ErrorMessage = "{0} zorunludur.")]
    [StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Tür")]
    public string Tur { get; set; } = "";

    [Required(ErrorMessage = "{0} zorunludur.")]
    [StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Irk")]
    public string Irk { get; set; } = "";

    [Required(ErrorMessage = "{0} zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Doğum Tarihi")]
    public DateOnly? DogumTarihi { get; set; }

    [Required(ErrorMessage = "{0} zorunludur.")]
    [Range(0.1, 200, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
    [Display(Name = "Kilo (kg)")]
    public decimal? Kilo { get; set; }
}
