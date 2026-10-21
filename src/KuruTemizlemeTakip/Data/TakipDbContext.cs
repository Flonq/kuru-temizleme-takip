using KuruTemizlemeTakip.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace KuruTemizlemeTakip.Data;

public sealed class TakipDbContext(DbContextOptions<TakipDbContext> options) : DbContext(options)
{
    public DbSet<Musteri> Musteriler => Set<Musteri>();
    public DbSet<Hizmet> Hizmetler => Set<Hizmet>();

    public static DbContextOptions<TakipDbContext> AyarlariOlustur(string veritabaniYolu)
    {
        var baglanti = new SqliteConnectionStringBuilder { DataSource = veritabaniYolu };
        return new DbContextOptionsBuilder<TakipDbContext>()
            .UseSqlite(baglanti.ConnectionString)
            .Options;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var musteri = modelBuilder.Entity<Musteri>();
        musteri.ToTable("Musteriler");
        musteri.HasKey(m => m.Id);
        musteri.Property(m => m.AdSoyad).HasMaxLength(100).IsRequired();
        musteri.Property(m => m.Telefon).HasMaxLength(11).IsRequired();
        musteri.Property(m => m.Aciklama).HasMaxLength(500).IsRequired();
        musteri.HasIndex(m => m.Telefon).IsUnique();

        var hizmet = modelBuilder.Entity<Hizmet>();
        hizmet.ToTable("Hizmetler", table =>
        {
            table.HasCheckConstraint("CK_Hizmetler_Fiyat", "BirimFiyatKurus > 0 AND BirimFiyatKurus <= 99999999");
            table.HasCheckConstraint("CK_Hizmetler_Birim", "Birim IN (1, 2)");
        });
        hizmet.HasKey(h => h.Id);
        hizmet.Property(h => h.Ad).HasMaxLength(100).IsRequired();
        hizmet.Property(h => h.NormalizeAd).HasMaxLength(100).IsRequired();
        // Para SQLite'ta tam sayı kuruş olarak tutulur; ondalık kaybı oluşmaz.
        hizmet.Property(h => h.BirimFiyat).HasColumnName("BirimFiyatKurus")
            .HasConversion(fiyat => (long)(fiyat * 100m), kurus => kurus / 100m);
        hizmet.HasIndex(h => new { h.NormalizeAd, h.Birim }).IsUnique();
        hizmet.Ignore(h => h.BirimAdi);
        hizmet.Ignore(h => h.DurumAdi);
    }
}
