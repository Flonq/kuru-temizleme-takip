using System.ComponentModel.DataAnnotations;
using KuruTemizlemeTakip.Data;
using KuruTemizlemeTakip.Models;
using KuruTemizlemeTakip.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

internal static class SiparisChecks
{
    public static void Run(string klasor, Action<bool, string> dogrula)
    {
        string dosya = Path.Combine(klasor, "siparis.db");
        using (var eski = new TakipDbContext(TakipDbContext.AyarlariOlustur(dosya)))
        {
            eski.GetService<IMigrator>().Migrate("20261021103619_HizmetTablosu");
            eski.Database.ExecuteSqlRaw("INSERT INTO Musteriler (AdSoyad, Telefon, Aciklama) VALUES ('İpek Kaya', '05320001122', '')");
            eski.Database.ExecuteSqlRaw("INSERT INTO Hizmetler (Ad, NormalizeAd, Birim, BirimFiyatKurus, AktifMi) VALUES ('Ütü', 'ÜTÜ', 1, 5025, 1)");
        }
        var musteriler = new MusteriService(dosya);
        musteriler.VeritabaniniHazirla();
        var hizmetler = new HizmetService(dosya);
        var siparisler = new SiparisService(dosya);
        int musteri = musteriler.Listele().Single().Id;
        var utu = hizmetler.Listele().Single();
        dogrula(musteri > 0 && utu.BirimFiyat == 50.25m && siparisler.Listele().Count == 0,
            "Üçüncü migration önceki müşteri ve hizmet kayıtlarını korur");
        hizmetler.Kaydet(null, "Yıkama", HizmetBirimi.Kilogram, 11.11m);
        var yikama = hizmetler.Listele().Single(h => h.Birim == HizmetBirimi.Kilogram);
        DateOnly teslim = DateOnly.FromDateTime(DateTime.Today.AddDays(2));
        dogrula(Reddedildi(() => siparisler.Kaydet(null, musteri, teslim, "", [])), "Kalemsiz sipariş reddedilir");
        dogrula(Reddedildi(() => siparisler.Kaydet(null, musteri, teslim, "", [new(utu.Id, 1.5m)])),
            "Adetle ölçülen hizmette kesirli miktar reddedilir");
        dogrula(Reddedildi(() => siparisler.Kaydet(null, musteri, teslim.AddDays(-3), "", [new(utu.Id, 1m)])),
            "Alım tarihinden önceki teslim tarihi reddedilir");
        dogrula(siparisler.Listele().Count == 0, "Başarısız siparişler veritabanına yazılmaz");

        int id = siparisler.Kaydet(null, musteri, teslim, "  Askıda teslim  ",
            [new(utu.Id, 2m), new(yikama.Id, 1.5m)]);
        var siparis = new SiparisService(dosya).Listele().Single();
        dogrula(siparis.Id == id && siparis.Kalemler.Count == 2 && siparis.Toplam == 117.17m &&
            siparis.Not == "Askıda teslim" && siparis.Musteri.Id == musteri &&
            siparis.Durum == SiparisDurumu.Alindi, "Çok kalemli sipariş, ilişkiler ve toplam kalıcıdır");

        hizmetler.Kaydet(utu.Id, "Buharlı ütü", HizmetBirimi.Parca, 80m);
        hizmetler.AktifligiDegistir(utu.Id, false);
        var eskiKalem = siparis.Kalemler.Single(k => k.HizmetId == utu.Id);
        dogrula(Reddedildi(() => siparisler.Kaydet(null, musteri, teslim, "", [new(utu.Id, 1m)])),
            "Pasif hizmet yeni siparişe eklenemez");
        dogrula(Reddedildi(() => siparisler.Kaydet(id, musteri, teslim, "",
            [new(utu.Id, 3m, eskiKalem.Id), new(yikama.Id, -1m)])), "Geçersiz düzenleme reddedilir");
        dogrula(siparisler.Listele().Single().Toplam == 117.17m,
            "Başarısız düzenleme mevcut miktar ve toplamı korur");
        siparisler.Kaydet(id, musteri, teslim.AddDays(1), "Not değişti", [new(utu.Id, 3m, eskiKalem.Id)]);
        siparis = siparisler.Listele().Single();
        dogrula(siparis.Kalemler.Single().HizmetAdi == "Ütü" && siparis.Toplam == 150.75m &&
            siparis.TeslimTarihi == teslim.AddDays(1), "Düzenleme eski fiyatı korur ve çıkarılan kalemi siler");
        dogrula(Reddedildi(() => musteriler.Sil(musteri)), "Sipariş geçmişi olan müşteri silinemez");

        siparisler.SonrakiDurumaGec(id, SiparisDurumu.Alindi);
        dogrula(Reddedildi(() => siparisler.SonrakiDurumaGec(id, SiparisDurumu.Alindi)),
            "Eski durumla gelen ikinci tıklama siparişi tekrar ilerletmez");
        siparisler.SonrakiDurumaGec(id, SiparisDurumu.Temizleniyor);
        siparisler.SonrakiDurumaGec(id, SiparisDurumu.Hazir);
        dogrula(siparisler.Listele().Single().Durum == SiparisDurumu.TeslimEdildi &&
            Reddedildi(() => siparisler.Sil(id)), "Teslim edilen sipariş geçmişte korunur");

        int silinecek = siparisler.Kaydet(null, musteri, teslim, "", [new(yikama.Id, 2m)]);
        siparisler.Sil(silinecek);
        using var guncel = new TakipDbContext(TakipDbContext.AyarlariOlustur(dosya));
        dogrula(siparisler.Listele().Single().Id == id &&
            !guncel.Set<SiparisKalemi>().Any(k => k.SiparisId == silinecek),
            "Sipariş silindiğinde yalnızca kendi kalemleri temizlenir");
    }

    private static bool Reddedildi(Action islem)
    {
        try { islem(); return false; }
        catch (ValidationException) { return true; }
    }
}
