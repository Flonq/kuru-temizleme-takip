using System.ComponentModel.DataAnnotations;
using KuruTemizlemeTakip.Data;
using KuruTemizlemeTakip.Models;
using KuruTemizlemeTakip.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

internal static class HizmetChecks
{
    public static void Run(string folder, Action<bool, string> dogrula)
    {
        string path = Path.Combine(folder, "hizmet-test.db");
        var options = TakipDbContext.AyarlariOlustur(path);
        using (var oldDb = new TakipDbContext(options))
        {
            string ilkMigration = oldDb.Database.GetMigrations().First();
            oldDb.GetService<IMigrator>().Migrate(ilkMigration);
            oldDb.Musteriler.Add(new Musteri("Korunacak Müşteri", "05321112233"));
            oldDb.SaveChanges();
        }

        var service = new HizmetService(path);
        service.VeritabaniniHazirla();
        dogrula(new MusteriService(path).Listele().Single().AdSoyad == "Korunacak Müşteri",
            "Hizmet migration'ı mevcut müşteri kaydını korur");
        dogrula(service.Listele().Count == 0, "Yeni hizmet tablosu boş ve kullanıma hazırdır");
        service.VeritabaniniHazirla();
        service.Kaydet(null, "  Ceket   kuru temizleme ", HizmetBirimi.Parca, 125.50m);
        var hizmet = new HizmetService(path).Listele().Single();
        dogrula(hizmet.Id > 0 && hizmet.Ad == "Ceket kuru temizleme" && hizmet.AktifMi,
            "Hizmet adı temizlenir ve yeni kayıt aktif oluşturulur");
        dogrula(hizmet.BirimFiyat == 125.50m && hizmet.BirimAdi == "Parça",
            "Kuruşlu fiyat ve parça birimi yeni bağlantıda korunur");
        using (var db = new TakipDbContext(options))
        {
            db.Database.OpenConnection();
            using var command = db.Database.GetDbConnection().CreateCommand();
            command.CommandText = "SELECT BirimFiyatKurus, typeof(BirimFiyatKurus) FROM Hizmetler LIMIT 1";
            using var reader = command.ExecuteReader();
            reader.Read();
            dogrula(reader.GetInt64(0) == 12550 && reader.GetString(1) == "integer",
                "125,50 TL veritabanında tam sayı 12550 kuruştur");
        }

        void Reddedilmeli(Action action, string name)
        {
            bool rejected = false;
            try { action(); } catch (ValidationException) { rejected = true; }
            dogrula(rejected, name);
        }

        Reddedilmeli(() => service.Kaydet(null, "CEKET KURU TEMİZLEME", HizmetBirimi.Parca, 200m),
            "Aynı hizmet adı ve birim büyük/küçük harfle tekrar eklenmez");
        service.Kaydet(null, "Ceket kuru temizleme", HizmetBirimi.Kilogram, 80.25m);
        dogrula(service.Listele().Count == 2, "Aynı ad farklı fiyatlandırma birimiyle tanımlanabilir");
        service.Kaydet(null, "Ütü", HizmetBirimi.Parca, .01m);
        dogrula(service.Listele("ÜTÜ").Single().BirimFiyat == .01m,
            "Türkçe hizmet araması ve bir kuruşluk fiyat çalışır");
        Reddedilmeli(() => service.Kaydet(null, "ütü", HizmetBirimi.Parca, 15m),
            "Türkçe harfli hizmet adında çift kayıt engellenir");
        Reddedilmeli(() => service.Kaydet(null, " ", HizmetBirimi.Parca, 10m), "Boş hizmet adı reddedilir");
        Reddedilmeli(() => service.Kaydet(null, new string('a', 101), HizmetBirimi.Parca, 10m), "Uzun hizmet adı reddedilir");
        Reddedilmeli(() => service.Kaydet(null, "Geçersiz", (HizmetBirimi)9, 10m), "Tanımsız fiyatlandırma birimi reddedilir");
        Reddedilmeli(() => service.Kaydet(null, "Sıfır", HizmetBirimi.Parca, 0), "Sıfır hizmet fiyatı reddedilir");
        Reddedilmeli(() => service.Kaydet(null, "Negatif", HizmetBirimi.Parca, -1m), "Negatif hizmet fiyatı reddedilir");
        Reddedilmeli(() => service.Kaydet(null, "Hassas", HizmetBirimi.Parca, 10.123m), "İkiden fazla ondalık basamak reddedilir");
        Reddedilmeli(() => service.Kaydet(null, "Yüksek", HizmetBirimi.Parca, 1000000m), "Fiyat üst sınırı korunur");
        dogrula(service.Listele().Count == 3, "Geçersiz eklemeler hizmet tablosunu değiştirmez");

        service.Kaydet(hizmet.Id, hizmet.Ad, HizmetBirimi.Parca, 150.75m);
        dogrula(service.Listele().Single(h => h.Id == hizmet.Id).BirimFiyat == 150.75m,
            "Hizmet fiyatı kuruş kaybı olmadan güncellenir");
        Reddedilmeli(() => service.Kaydet(hizmet.Id, "Ütü", HizmetBirimi.Parca, 50m),
            "Güncelleme başka hizmetle aynı ad ve birimi oluşturmaz");
        Reddedilmeli(() => service.Kaydet(hizmet.Id, "Bozulmamalı", HizmetBirimi.Parca, -10m),
            "Geçersiz hizmet güncellemesi reddedilir");
        dogrula(service.Listele().Single(h => h.Id == hizmet.Id).BirimFiyat == 150.75m,
            "Başarısız hizmet güncellemesi eski fiyatı korur");

        service.AktifligiDegistir(hizmet.Id, false);
        dogrula(!new HizmetService(path).Listele().Single(h => h.Id == hizmet.Id).AktifMi,
            "Hizmetin pasife alınması kalıcıdır");
        dogrula(service.Listele(sadeceAktifler: true).Count == 2 && service.Listele().Count == 3,
            "Aktif hizmet filtresi pasif kayıtları silmeden gizler");
        service.Kaydet(hizmet.Id, hizmet.Ad, HizmetBirimi.Parca, 160m);
        dogrula(!service.Listele().Single(h => h.Id == hizmet.Id).AktifMi,
            "Fiyat düzenlemek pasif hizmeti kendiliğinden aktifleştirmez");
        Reddedilmeli(() => service.Kaydet(null, hizmet.Ad, HizmetBirimi.Parca, 160m),
            "Pasif hizmetin de kopyası oluşturulmaz");
        service.AktifligiDegistir(hizmet.Id, true);
        dogrula(service.Listele(sadeceAktifler: true).Count == 3, "Pasif hizmet yeniden aktifleştirilebilir");
        Reddedilmeli(() => service.Kaydet(int.MaxValue, "Eksik", HizmetBirimi.Parca, 1m), "Olmayan hizmet güncellenmez");
        Reddedilmeli(() => service.AktifligiDegistir(int.MaxValue, false), "Olmayan hizmetin durumu değiştirilmez");

        using var finalDb = new TakipDbContext(options);
        bool duplicateRejected = false;
        try
        {
            finalDb.Database.ExecuteSqlRaw("INSERT INTO Hizmetler (Ad, NormalizeAd, Birim, BirimFiyatKurus, AktifMi) "
                + "VALUES ('Ütü', 'ÜTÜ', 1, 100, 1)");
        }
        catch (SqliteException ex) when (ex.SqliteExtendedErrorCode == 2067) { duplicateRejected = true; }
        dogrula(duplicateRejected, "Veritabanı hizmet adı ve birim tekilliğini de korur");
        bool negativeRejected = false;
        try
        {
            finalDb.Database.ExecuteSqlRaw("INSERT INTO Hizmetler (Ad, NormalizeAd, Birim, BirimFiyatKurus, AktifMi) "
                + "VALUES ('Negatif', 'NEGATİF', 1, -10, 1)");
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19) { negativeRejected = true; }
        dogrula(negativeRejected, "Veritabanı negatif fiyatı doğrudan da reddeder");
    }
}
