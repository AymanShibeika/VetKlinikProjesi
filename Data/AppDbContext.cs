using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Models;

namespace VetKlinik.Data;

// Ödev B: EF Core Code First
public class AppDbContext : IdentityDbContext<Kullanici>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Klinik> Klinikler { get; set; }
    public DbSet<Hizmet> Hizmetler { get; set; }
    public DbSet<Veteriner> Veterinerler { get; set; }
    public DbSet<Musaitlik> Musaitlikler { get; set; }
    public DbSet<EvcilHayvan> EvcilHayvanlar { get; set; }
    public DbSet<AsiKaydi> AsiKayitlari { get; set; }
    public DbSet<Randevu> Randevular { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Kullanici>().HasIndex(k => k.McpToken).IsUnique();

        // Silinen hizmet veya veterinerin eski randevuları kaybolmasın
        builder.Entity<Randevu>().HasOne(r => r.Hizmet).WithMany().OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Randevu>().HasOne(r => r.Veteriner).WithMany().OnDelete(DeleteBehavior.Restrict);
    }
}
