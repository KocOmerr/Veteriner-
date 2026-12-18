using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VeterinerUygulamasi.Models;

namespace VeterinerUygulamasi.Data
{
    public class VeritabaniContext : IdentityDbContext<Kullanici>
    {
        public VeritabaniContext(
            DbContextOptions<VeritabaniContext> options)
            : base(options)
        {
        }

        public DbSet<Klinik> Klinikler { get; set; }
        public DbSet<Hizmet> Hizmetler { get; set; }
        public DbSet<Veteriner> Veterinerler { get; set; }

        public DbSet<VeterinerHizmet> VeterinerHizmetleri { get; set; }

        public DbSet<VeterinerMusaitlik> VeterinerMusaitlikleri { get; set; }

        public DbSet<EvcilHayvan> EvcilHayvanlar { get; set; }
        public DbSet<AsiKaydi> AsiKayitlari { get; set; }
        public DbSet<Randevu> Randevular { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<VeterinerHizmet>()
                .HasIndex(x => new { x.VeterinerId, x.HizmetId })
                .IsUnique();

            modelBuilder.Entity<Veteriner>()
                .HasIndex(x => x.KullaniciId)
                .IsUnique();

            modelBuilder.Entity<Hizmet>()
                .Property(x => x.Ucret)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Randevu>()
                .Property(x => x.Ucret)
                .HasPrecision(18, 2);

            modelBuilder.Entity<EvcilHayvan>()
                .Property(x => x.Kilo)
                .HasPrecision(10, 3);

            modelBuilder.Entity<Randevu>()
                .HasIndex(x => new
                {
                    x.VeterinerId,
                    x.BaslangicTarihi
                });

            foreach (var varlik in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var yabanciAnahtar in varlik.GetForeignKeys())
                {
                    yabanciAnahtar.DeleteBehavior = DeleteBehavior.Restrict;
                }
            }
        }
    }
}