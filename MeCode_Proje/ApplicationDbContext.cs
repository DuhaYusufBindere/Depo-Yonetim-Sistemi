using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MeCode_Proje.Models;

namespace MeCode_Proje.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Hesap tablosu
        public DbSet<Hesap> Hesap { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Hesap tablosu konfigürasyonu
            modelBuilder.Entity<Hesap>(entity =>
            {
                entity.HasKey(e => e.hesapID);
                entity.Property(e => e.hesapMail).IsRequired().HasMaxLength(255);
                entity.Property(e => e.hesapAd).IsRequired().HasMaxLength(100);
                entity.Property(e => e.hesapSoyad).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => e.hesapMail).IsUnique(); // Email benzersiz olsun
            });
        }
    }
}