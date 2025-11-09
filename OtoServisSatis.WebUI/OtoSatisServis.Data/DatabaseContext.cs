using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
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
       
        public DbSet<Arac> Araclar { get; set; }
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Marka> Markalar{ get; set; }
        public DbSet<Musteri> Musteriler { get; set; }
        public DbSet<Rol> Roller { get; set; }
        public DbSet<Satis> Satislar { get; set; }
        public DbSet<Servis>  Servisler { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Fluent Apı
           modelBuilder.Entity<Marka>().Property(Marka => Marka.Adi).IsRequired().HasColumnType("nvarchar(50)");
           modelBuilder.Entity<Rol>().Property(Rol => Rol.Adi).IsRequired().HasColumnType("nvarchar(50)");

            // Seed Rol data
            modelBuilder.Entity<Rol>().HasData(new Rol
            {
                Id = 1,
                Adi = "Admin"
            });

            // Seed Kullanici data
            modelBuilder.Entity<Kullanici>().HasData(new Kullanici
            {
                Id = 1,
                Adi = "Admin",
                Soyadi = "User",
                Sifre = "123",
                RolId = 1,
                AktifMi = true,
                EklemeTarihi = DateTime.Now,
                Email="a@a.com",
                KullaniciAdi = "admin",
                Telefon = "05458763447"
            });
            base.OnModelCreating(modelBuilder); 
        }


    }
}
