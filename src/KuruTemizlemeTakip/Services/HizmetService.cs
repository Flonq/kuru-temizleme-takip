using System.ComponentModel.DataAnnotations;
using System.Globalization;
using KuruTemizlemeTakip.Data;
using KuruTemizlemeTakip.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace KuruTemizlemeTakip.Services;

public sealed class HizmetService(string veritabaniYolu) : IHizmetService
{
    private readonly DbContextOptions<TakipDbContext> _ayarlar = TakipDbContext.AyarlariOlustur(veritabaniYolu);

    public void VeritabaniniHazirla()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(veritabaniYolu))!);
        using var db = new TakipDbContext(_ayarlar);
        db.Database.Migrate();
    }

    public List<Hizmet> Listele(string arama = "", bool sadeceAktifler = false)
    {
        using var db = new TakipDbContext(_ayarlar);
        var turkce = CultureInfo.GetCultureInfo("tr-TR");
        string metin = arama.Trim();
        return db.Hizmetler.AsNoTracking().Where(h => !sadeceAktifler || h.AktifMi).ToList()
            .Where(h => metin.Length == 0 || turkce.CompareInfo.IndexOf(h.Ad, metin, CompareOptions.IgnoreCase) >= 0)
            .OrderByDescending(h => h.AktifMi)
            .ThenBy(h => h.Ad, StringComparer.Create(turkce, true)).ThenBy(h => h.Birim)
            .ToList();
    }

    public void Kaydet(int? id, string ad, HizmetBirimi birim, decimal birimFiyat)
    {
        var dogrulanmis = new Hizmet(ad, birim, birimFiyat);
        using var db = new TakipDbContext(_ayarlar);
        if (db.Hizmetler.Any(h => h.NormalizeAd == dogrulanmis.NormalizeAd && h.Birim == birim
            && (!id.HasValue || h.Id != id.Value)))
            throw new ValidationException("Bu ad ve birimle kayıtlı bir hizmet zaten var. Mevcut kaydı düzenleyebilirsiniz.");

        if (id.HasValue)
        {
            var hizmet = db.Hizmetler.Find(id.Value)
                ?? throw new ValidationException("Hizmet kaydı bulunamadı. Ekranı yeniden açın.");
            hizmet.BilgileriGuncelle(dogrulanmis.Ad, birim, birimFiyat);
        }
        else db.Hizmetler.Add(dogrulanmis);

        try { db.SaveChanges(); }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
        {
            throw new ValidationException("Bu ad ve birimle kayıtlı bir hizmet zaten var.", ex);
        }
    }

    public void AktifligiDegistir(int id, bool aktifMi)
    {
        using var db = new TakipDbContext(_ayarlar);
        var hizmet = db.Hizmetler.Find(id)
            ?? throw new ValidationException("Hizmet kaydı bulunamadı. Ekranı yeniden açın.");
        hizmet.AktifligiDegistir(aktifMi);
        db.SaveChanges();
    }
}
