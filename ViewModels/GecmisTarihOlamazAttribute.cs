using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels;

// Ödev B: özel doğrulama, randevu tarihi geçmişte olamaz
public class GecmisTarihOlamazAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value == null) return true;

        var tarih = (DateOnly)value;
        return tarih >= DateOnly.FromDateTime(DateTime.Today);
    }
}
