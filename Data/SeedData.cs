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

        // Ödev 2: iki örnek veteriner, hizmetleri ve hafta içi müsaitlikleri
        if (!db.Veterinerler.Any())
        {
            var hafta = new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday };

            var k1 = await KullaniciOlustur(userManager, "ayse@vetklinik.com", "Dr. Ayşe Yılmaz", "Veteriner");
            db.Veterinerler.Add(new Veteriner
            {
                AdSoyad = "Dr. Ayşe Yılmaz",
                Uzmanlik = "Küçük hayvan",
                KullaniciId = k1.Id,
                Hizmetler = db.Hizmetler.Where(h => h.Ad == "Muayene" || h.Ad == "Aşı" || h.Ad == "Diş temizliği").ToList(),
                Musaitlikler = hafta.Select(g => new Musaitlik { Gun = g, Baslangic = new TimeOnly(9, 0), Bitis = new TimeOnly(17, 0) }).ToList()
            });

            var k2 = await KullaniciOlustur(userManager, "mehmet@vetklinik.com", "Dr. Mehmet Kaya", "Veteriner");
            db.Veterinerler.Add(new Veteriner
            {
                AdSoyad = "Dr. Mehmet Kaya",
                Uzmanlik = "Cerrahi",
                KullaniciId = k2.Id,
                Hizmetler = db.Hizmetler.Where(h => h.Ad == "Muayene" || h.Ad == "Kısırlaştırma" || h.Ad == "Tıraş ve bakım").ToList(),
                Musaitlikler = hafta.Select(g => new Musaitlik { Gun = g, Baslangic = new TimeOnly(12, 0), Bitis = new TimeOnly(18, 0) }).ToList()
            });

            await db.SaveChangesAsync();
        }

        // Ödev 3: örnek hayvan sahibi, kedisi Pamuk ve iki aşı kaydı (biri yaklaşan doz)
        if (!db.EvcilHayvanlar.Any())
        {
            var uye = await KullaniciOlustur(userManager, "uye@vetklinik.com", "Ali Demir", "Uye");
            var bugun = DateOnly.FromDateTime(DateTime.Today);
            db.EvcilHayvanlar.Add(new EvcilHayvan
            {
                Ad = "Pamuk",
                Tur = "Kedi",
                Irk = "Tekir",
                DogumTarihi = new DateOnly(2022, 3, 10),
                Kilo = 4.2m,
                SahipId = uye.Id,
                Asilar = new List<AsiKaydi>
                {
                    new AsiKaydi { AsiAdi = "Karma aşı", YapildigiTarih = bugun.AddDays(-400) },
                    new AsiKaydi { AsiAdi = "Kuduz aşısı", YapildigiTarih = bugun.AddDays(-335), SonrakiDozTarihi = bugun.AddDays(30) }
                }
            });
            await db.SaveChangesAsync();
        }
    }

    private static async Task<Kullanici> KullaniciOlustur(UserManager<Kullanici> userManager, string email, string adSoyad, string rol)
    {
        var kullanici = new Kullanici { UserName = email, Email = email, AdSoyad = adSoyad };
        await userManager.CreateAsync(kullanici, "sau");
        await userManager.AddToRoleAsync(kullanici, rol);
        return kullanici;
    }
}
