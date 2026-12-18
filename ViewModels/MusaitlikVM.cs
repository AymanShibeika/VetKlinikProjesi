using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels;

public class MusaitlikVM
{
    public int VeterinerId { get; set; }

    [Required(ErrorMessage = "{0} zorunludur.")]
    [Display(Name = "Gün")]
    public DayOfWeek? Gun { get; set; }

    [Required(ErrorMessage = "{0} zorunludur.")]
    [DataType(DataType.Time)]
    [Display(Name = "Başlangıç")]
    public TimeOnly? Baslangic { get; set; }

    [Required(ErrorMessage = "{0} zorunludur.")]
    [DataType(DataType.Time)]
    [Display(Name = "Bitiş")]
    public TimeOnly? Bitis { get; set; }
}
