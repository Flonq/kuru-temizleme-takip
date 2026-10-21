using KuruTemizlemeTakip.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace KuruTemizlemeTakip.Data;

public sealed class TakipDbContext(DbContextOptions<TakipDbContext> options) : DbContext(options)
{
    public DbSet<Musteri> Musteriler => Set<Musteri>();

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
    }
}
