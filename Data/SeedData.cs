using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Models;

namespace VetKlinik.Data;

public static class SeedData
{
    // Öğrenci numarası buraya yazılacak
    public const string AdminEmail = "OGRENCINUMARASI@sakarya.edu.tr";
    public const string AdminSifre = "sau";

    public static async Task Baslat(IServiceProvider services)
    {
        var db = services.GetRequiredService<AppDbContext>();
        var userManager = services.GetRequiredService<UserManager<Kullanici>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        await db.Database.MigrateAsync();

        // Ödev B: üç rol
        foreach (var rol in new[] { "Admin", "Veteriner", "Uye" })
        {
            if (!await roleManager.RoleExistsAsync(rol))
                await roleManager.CreateAsync(new IdentityRole(rol));
        }

        // Ödev B: admin hesabı (ogrencino@sakarya.edu.tr / sau)
        if (await userManager.FindByEmailAsync(AdminEmail) == null)
        {
            var admin = new Kullanici { UserName = AdminEmail, Email = AdminEmail, AdSoyad = "Yönetici" };
            await userManager.CreateAsync(admin, AdminSifre);
            await userManager.AddToRoleAsync(admin, "Admin");
        }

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
