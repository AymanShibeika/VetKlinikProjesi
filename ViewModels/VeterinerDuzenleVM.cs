using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels;

public class VeterinerDuzenleVM
{
    public int Id { get; set; }

    [Required(ErrorMessage = "{0} zorunludur.")]
    [StringLength(100, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = "";

    [Required(ErrorMessage = "{0} zorunludur.")]
    [StringLength(100, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Uzmanlık")]
    public string Uzmanlik { get; set; } = "";

    [Display(Name = "Verdiği Hizmetler")]
    public List<int> SeciliHizmetIdler { get; set; } = new();
}
