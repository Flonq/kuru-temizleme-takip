using System.ComponentModel.DataAnnotations;
using System.Globalization;
using KuruTemizlemeTakip.Data;
using KuruTemizlemeTakip.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace KuruTemizlemeTakip.Services;

public sealed class MusteriService(string veritabaniYolu) : IMusteriService
{
    private readonly DbContextOptions<TakipDbContext> _ayarlar =
        TakipDbContext.AyarlariOlustur(veritabaniYolu);

    public void VeritabaniniHazirla()
    {
        string? klasor = Path.GetDirectoryName(Path.GetFullPath(veritabaniYolu));
        if (klasor is not null) Directory.CreateDirectory(klasor);
        using var db = new TakipDbContext(_ayarlar);
        db.Database.Migrate();
    }

    public List<Musteri> Listele(string arama = "")
    {
        using var db = new TakipDbContext(_ayarlar);
        string metin = arama.Trim();
        var turkce = CultureInfo.GetCultureInfo("tr-TR");
        string numara = metin.All(c => char.IsAsciiDigit(c) || c is ' ' or '+' or '(' or ')' or '-')
            ? new string(metin.Where(char.IsAsciiDigit).ToArray()) : metin;
        if (numara.Length == 12 && numara.StartsWith("90")) numara = "0" + numara[2..];

        // Küçük müşteri listesinde Türkçe I/İ/ı/i aramasını doğru yapmak için
        // metin eşleştirmesi Türkçe karşılaştırma kurallarıyla uygulanır.
        return db.Musteriler.AsNoTracking().ToList()
            .Where(m => metin.Length == 0
                || turkce.CompareInfo.IndexOf(m.AdSoyad, metin, CompareOptions.IgnoreCase) >= 0
                || (numara.Length > 0 && m.Telefon.Contains(numara, StringComparison.Ordinal)))
            .OrderBy(m => m.AdSoyad, StringComparer.Create(turkce, true))
            .ToList();
    }

    public void Kaydet(int? id, string adSoyad, string telefon, string aciklama)
    {
        // Önce doğrulama yapılır; geçersiz girişle mevcut kayıt değişmez.
        var dogrulanmis = new Musteri(adSoyad, telefon, aciklama);
        using var db = new TakipDbContext(_ayarlar);
        if (db.Musteriler.Any(m => m.Telefon == dogrulanmis.Telefon && (!id.HasValue || m.Id != id.Value)))
            throw new ValidationException("Bu telefon numarasıyla kayıtlı bir müşteri zaten var.");

        if (id.HasValue)
        {
            var musteri = db.Musteriler.Find(id.Value)
                ?? throw new ValidationException("Müşteri kaydı bulunamadı. Listeyi yenileyin.");
            musteri.BilgileriGuncelle(dogrulanmis.AdSoyad, dogrulanmis.Telefon, dogrulanmis.Aciklama);
        }
        else
        {
            db.Musteriler.Add(dogrulanmis);
        }

        try { db.SaveChanges(); }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
        {
            throw new ValidationException("Bu telefon numarasıyla kayıtlı bir müşteri zaten var.", ex);
        }
    }

    public void Sil(int id)
    {
        using var db = new TakipDbContext(_ayarlar);
        var musteri = db.Musteriler.Find(id)
            ?? throw new ValidationException("Müşteri kaydı bulunamadı. Listeyi yenileyin.");
        if (db.Siparisler.Any(s => s.MusteriId == id))
            throw new ValidationException("Sipariş geçmişi olan bir müşteri silinemez.");
        db.Musteriler.Remove(musteri);
        try { db.SaveChanges(); }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteErrorCode: 19 })
        {
            throw new ValidationException("Sipariş geçmişi olan bir müşteri silinemez.", ex);
        }
    }
}
