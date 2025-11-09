using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Options;
using OtoServisSatis.Entities;


namespace OtoSatisServis.Data
{

    public class DatabaseContext:DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Warning'i suppress et
                optionsBuilder.ConfigureWarnings(warnings => 
                    warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
            }
        }
       
        public DbSet<Arac> Araclar { get; set; }
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Marka> Markalar{ get; set; }
        public DbSet<Musteri> Musteriler { get; set; }
        public DbSet<Rol> Roller { get; set; }
        public DbSet<Satis> Satislar { get; set; }
        public DbSet<Servis>  Servisler { get; set; }
        public DbSet <Slider>  Slider { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Fluent Apı
           modelBuilder.Entity<Marka>().Property(Marka => Marka.Adi).IsRequired().HasColumnType("nvarchar(50)");
           modelBuilder.Entity<Rol>().Property(Rol => Rol.Adi).IsRequired().HasColumnType("nvarchar(50)");

            // Arac configuration
            modelBuilder.Entity<Arac>(entity =>
            {
                entity.Property(a => a.Fiyati).HasColumnType("decimal(18,2)");
                entity.Property(a => a.Renk).HasMaxLength(50).IsRequired();
                entity.Property(a => a.Modeli).HasMaxLength(50).IsRequired();
                entity.Property(a => a.KasaTipi).HasMaxLength(50).IsRequired();
                entity.Property(a => a.Notlar).HasColumnType("nvarchar(max)").IsRequired();
                entity
                    .HasOne(a => a.Marka)
                    .WithMany()
                    .HasForeignKey(a => a.MarkaId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            // Decimal precisions for other entities
            modelBuilder.Entity<Satis>(entity =>
            {
                entity.Property(s => s.SatisFiyati).HasColumnType("decimal(18,2)");
            });
            modelBuilder.Entity<Servis>(entity =>
            {
                entity.Property(s => s.ServisUcreti).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<Rol>().HasData(new Rol
            {
                Id = 1,
                Adi = "Admin"
            });

            modelBuilder.Entity<Kullanici>().HasData(new Kullanici
            {
                Id = 1,
                Adi = "Admin",
                Soyadi = "User",
                Sifre = "123",
                RolId = 1,
                AktifMi = true,
                EklemeTarihi = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                Email="a@a.com",
                KullaniciAdi = "admin",
                Telefon = "05458763447"


            });
            base.OnModelCreating(modelBuilder); 
        }


    }
}
