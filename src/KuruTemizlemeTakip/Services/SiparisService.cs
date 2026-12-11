using System.ComponentModel.DataAnnotations;
using KuruTemizlemeTakip.Data;
using KuruTemizlemeTakip.Models;
using Microsoft.EntityFrameworkCore;

namespace KuruTemizlemeTakip.Services;

public sealed class SiparisService(string veritabaniYolu) : ISiparisService
{
    private readonly DbContextOptions<TakipDbContext> _ayarlar =
        TakipDbContext.AyarlariOlustur(veritabaniYolu);

    public List<Siparis> Listele()
    {
        using var db = new TakipDbContext(_ayarlar);
        return db.Siparisler.AsNoTracking().Include(s => s.Musteri).Include(s => s.Kalemler)
            .OrderByDescending(s => s.Id).ToList();
    }

    public int Kaydet(int? id, int musteriId, DateOnly teslimTarihi, string not,
        IReadOnlyList<SiparisKalemiGirdisi> kalemler)
    {
        using var db = new TakipDbContext(_ayarlar);
        using var islem = db.Database.BeginTransaction();
        if (!db.Musteriler.Any(m => m.Id == musteriId))
            throw new ValidationException("Seçilen müşteri bulunamadı.");

        Siparis? siparis = id.HasValue ? SiparisiBul(db, id.Value) : null;
        var eskiKalemler = siparis?.Kalemler.ToDictionary(k => k.Id) ?? [];
        var hizmetIds = kalemler.Where(k => k.KalemId is null).Select(k => k.HizmetId).Distinct().ToList();
        var hizmetler = db.Hizmetler.Where(h => hizmetIds.Contains(h.Id)).ToDictionary(h => h.Id);
        var guncelKalemler = new List<SiparisKalemi>();
        foreach (var girdi in kalemler)
        {
            if (girdi.KalemId is int kalemId)
            {
                if (!eskiKalemler.Remove(kalemId, out var eskiKalem) || eskiKalem.HizmetId != girdi.HizmetId)
                    throw new ValidationException("Sipariş kalemleri değişmiş. Listeyi yenileyin.");
                eskiKalem.MiktariDegistir(girdi.Miktar);
                guncelKalemler.Add(eskiKalem);
            }
            else
            {
                if (!hizmetler.TryGetValue(girdi.HizmetId, out var hizmet))
                    throw new ValidationException("Seçilen hizmet bulunamadı.");
                guncelKalemler.Add(new SiparisKalemi(hizmet, girdi.Miktar));
            }
        }

        if (siparis is null)
        {
            siparis = new Siparis(musteriId, teslimTarihi, not, guncelKalemler);
            db.Siparisler.Add(siparis);
        }
        else
        {
            siparis.Duzenle(musteriId, teslimTarihi, not, guncelKalemler);
        }
        db.SaveChanges();
        islem.Commit();
        return siparis.Id;
    }

    public void SonrakiDurumaGec(int id, SiparisDurumu beklenenDurum)
    {
        using var db = new TakipDbContext(_ayarlar);
        using var islem = db.Database.BeginTransaction();
        var siparis = SiparisiBul(db, id);
        if (siparis.Durum != beklenenDurum)
            throw new ValidationException("Sipariş durumu değişmiş. Listeyi yenileyin.");
        siparis.SonrakiDurumaGec();
        db.SaveChanges();
        islem.Commit();
    }

    public void Sil(int id)
    {
        using var db = new TakipDbContext(_ayarlar);
        using var islem = db.Database.BeginTransaction();
        var siparis = SiparisiBul(db, id);
        if (siparis.Durum == SiparisDurumu.TeslimEdildi)
            throw new ValidationException("Teslim edilmiş sipariş silinemez.");
        db.Siparisler.Remove(siparis);
        db.SaveChanges();
        islem.Commit();
    }

    private static Siparis SiparisiBul(TakipDbContext db, int id)
        => db.Siparisler.Include(s => s.Kalemler).SingleOrDefault(s => s.Id == id)
            ?? throw new ValidationException("Sipariş bulunamadı. Listeyi yenileyin.");
}
