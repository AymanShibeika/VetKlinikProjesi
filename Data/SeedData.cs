using Microsoft.EntityFrameworkCore;
using VetKlinik.Models;

namespace VetKlinik.Data;

public static class SeedData
{
    public static async Task Baslat(IServiceProvider services)
    {
        var db = services.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();

        // Ödev 1: tek klinik kaydı
        if (!db.Klinikler.Any())
        {
            db.Klinikler.Add(new Klinik
            {
                Ad = "VetKlinik Sakarya",
                AcilisSaati = new TimeOnly(9, 0),
                KapanisSaati = new TimeOnly(18, 0)
            });
        }

        if (!db.Hizmetler.Any())
        {
            db.Hizmetler.AddRange(
                new Hizmet { Ad = "Muayene", SureDakika = 30, Ucret = 500 },
                new Hizmet { Ad = "Aşı", SureDakika = 15, Ucret = 300 },
                new Hizmet { Ad = "Kısırlaştırma", SureDakika = 90, Ucret = 3000 },
                new Hizmet { Ad = "Diş temizliği", SureDakika = 60, Ucret = 1500 },
                new Hizmet { Ad = "Tıraş ve bakım", SureDakika = 45, Ucret = 600 });
        }

        await db.SaveChangesAsync();
    }
}
