using KuruTemizlemeTakip.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace KuruTemizlemeTakip.Data;

public sealed class TakipDbContext(DbContextOptions<TakipDbContext> options) : DbContext(options)
{
    public DbSet<Musteri> Musteriler => Set<Musteri>();
    public DbSet<Hizmet> Hizmetler => Set<Hizmet>();
    public DbSet<Siparis> Siparisler => Set<Siparis>();

    public static DbContextOptions<TakipDbContext> AyarlariOlustur(string veritabaniYolu)
    {
        var baglanti = new SqliteConnectionStringBuilder { DataSource = veritabaniYolu, ForeignKeys = true };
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

        var siparis = modelBuilder.Entity<Siparis>();
        siparis.ToTable("Siparisler", table =>
            table.HasCheckConstraint("CK_Siparisler_Durum", "Durum BETWEEN 1 AND 4"));
        siparis.Property(s => s.Not).HasMaxLength(500).IsRequired();
        siparis.Ignore(s => s.Toplam);
        siparis.Ignore(s => s.DurumAdi);
        siparis.HasOne(s => s.Musteri).WithMany().HasForeignKey(s => s.MusteriId)
            .OnDelete(DeleteBehavior.Restrict);
        siparis.HasMany(s => s.Kalemler).WithOne().HasForeignKey(k => k.SiparisId)
            .OnDelete(DeleteBehavior.Cascade);
        siparis.Navigation(s => s.Kalemler).UsePropertyAccessMode(PropertyAccessMode.Field);

        var kalem = modelBuilder.Entity<SiparisKalemi>();
        kalem.ToTable("SiparisKalemleri", table =>
        {
            table.HasCheckConstraint("CK_SiparisKalemleri_Miktar", "MiktarBinde BETWEEN 1 AND 9999000");
            table.HasCheckConstraint("CK_SiparisKalemleri_Fiyat", "BirimFiyatKurus BETWEEN 1 AND 99999999");
            table.HasCheckConstraint("CK_SiparisKalemleri_Birim",
                "Birim = 2 OR (Birim = 1 AND MiktarBinde % 1000 = 0)");
        });
        kalem.Property(k => k.HizmetAdi).HasMaxLength(100).IsRequired();
        kalem.Property(k => k.BirimFiyat).HasColumnName("BirimFiyatKurus")
            .HasConversion(fiyat => (long)(fiyat * 100m), kurus => kurus / 100m);
        kalem.Property(k => k.Miktar).HasColumnName("MiktarBinde")
            .HasConversion(miktar => (long)(miktar * 1000m), binde => binde / 1000m);
        kalem.HasOne<Hizmet>().WithMany().HasForeignKey(k => k.HizmetId)
            .OnDelete(DeleteBehavior.Restrict);
        kalem.Ignore(k => k.Tutar);
    }
}
