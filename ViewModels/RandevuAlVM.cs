using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels;

// Ödev 4: hayvan, hizmet ve veteriner seçilerek randevu alınır
public class RandevuAlVM
{
    public int Id { get; set; }

    [Required(ErrorMessage = "{0} seçiniz.")]
    [Display(Name = "Hayvan")]
    public int? HayvanId { get; set; }

    [Required(ErrorMessage = "{0} seçiniz.")]
    [Display(Name = "Hizmet")]
    public int? HizmetId { get; set; }

    [Required(ErrorMessage = "{0} seçiniz.")]
    [Display(Name = "Veteriner")]
    public int? VeterinerId { get; set; }

    [Required(ErrorMessage = "{0} zorunludur.")]
    [GecmisTarihOlamaz(ErrorMessage = "{0} geçmiş bir gün olamaz.")]
    [DataType(DataType.Date)]
    [Display(Name = "Tarih")]
    public DateOnly? Tarih { get; set; }

    [Required(ErrorMessage = "{0} zorunludur.")]
    [DataType(DataType.Time)]
    [Display(Name = "Saat")]
    public TimeOnly? Saat { get; set; }
}
