using System.ComponentModel.DataAnnotations;
using KuruTemizlemeTakip.Data;
using KuruTemizlemeTakip.Models;
using KuruTemizlemeTakip.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

if (args.Contains("--system-dpi"))
{
    Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
    Application.EnableVisualStyles();
    Application.SetCompatibleTextRenderingDefault(false);
}

string testKlasoru = Path.Combine(Path.GetTempPath(), "KuruTemizlemeTakipTests", Guid.NewGuid().ToString("N"));
string testDb = Path.Combine(testKlasoru, "test.db");
int kontrol = 0;

void Dogrula(bool kosul, string ad)
{
    if (!kosul) throw new Exception("BAŞARISIZ: " + ad);
    Console.WriteLine("GEÇTİ: " + ad);
    kontrol++;
}

void Reddedilmeli(Action islem, string ad)
{
    bool reddedildi = false;
    try { islem(); }
    catch (ValidationException) { reddedildi = true; }
    Dogrula(reddedildi, ad);
}

try
{
    var service = new MusteriService(testDb);
    service.VeritabaniniHazirla();
    Dogrula(File.Exists(testDb), "SQLite dosyası oluşturulur");
    service.VeritabaniniHazirla();
    Dogrula(service.Listele().Count == 0, "Migration tekrar uygulanınca boş veritabanı korunur");
    service.Kaydet(null, "  Işıl   İnce  ", "+90 (532) 123-45-67", "  Askıda teslim  ");
    var musteri = service.Listele().Single();
    Dogrula(musteri.Id > 0 && musteri.AdSoyad == "Işıl İnce", "Müşteri kaydedilir ve gereksiz boşluklar temizlenir");
    Dogrula(musteri.Telefon == "05321234567" && musteri.Aciklama == "Askıda teslim", "Telefon ve not düzenlenir");
    var yeniService = new MusteriService(testDb);
    yeniService.VeritabaniniHazirla();
    Dogrula(yeniService.Listele().Single().Id == musteri.Id, "Yeni servis ve bağlantıda kayıt kalıcıdır");
    Dogrula(service.Listele("IŞIL").Count == 1 && service.Listele("ince").Count == 1,
        "Türkçe I/ı ve İ/i harfleriyle arama çalışır");
    Dogrula(service.Listele("0532 123").Count == 1 && service.Listele("+90 532 123 45 67").Count == 1,
        "Biçimlendirilmiş telefonla arama çalışır");
    Dogrula(service.Listele("Bulunmayan").Count == 0, "Sonuçsuz arama boş liste verir");
    Reddedilmeli(() => service.Kaydet(null, "Ayşe", "5321234567", ""), "Aynı numaranın farklı yazımı çift kayıt oluşturmaz");
    Reddedilmeli(() => service.Kaydet(null, "Ayşe", "+90 555 555 55 55", ""), "Tek rakamdan oluşan numara uluslararası biçimde de reddedilir");
    Reddedilmeli(() => service.Kaydet(null, "Ayşe", "05555555555", ""), "Tek rakamdan oluşan numara yerel biçimde de reddedilir");
    Reddedilmeli(() => service.Kaydet(null, "Ayşe", "+532 111 22 33", ""), "Artı işareti kullanılan numarada ülke kodu aranır");
    Dogrula(Musteri.TelefonuDuzenle("+90 532 555 55 55") == "05325555555",
        "Alan kodu farklı olan tekrarlı abone numarası kabul edilir");
    Reddedilmeli(() => service.Kaydet(null, " ", "05321112233", ""), "Boş ad reddedilir");
    Reddedilmeli(() => service.Kaydet(null, new string('a', 101), "05321112233", ""), "Uzun ad reddedilir");
    Reddedilmeli(() => service.Kaydet(null, "Ayşe", "123", ""), "Eksik telefon reddedilir");
    Reddedilmeli(() => service.Kaydet(null, "Ayşe", "0532abc1234567", ""), "Telefon alanındaki harfler reddedilir");
    Reddedilmeli(() => service.Kaydet(null, "Ayşe", "05321112233", new string('a', 501)), "Uzun açıklama reddedilir");
    Dogrula(service.Listele().Count == 1, "Başarısız eklemeler veri oluşturmaz");
    service.Kaydet(musteri.Id, "Işıl Yılmaz", "05321234567", "Güncellendi");
    Dogrula(service.Listele().Single().AdSoyad == "Işıl Yılmaz", "Kendi telefonunu koruyarak kayıt güncellenir");
    service.Kaydet(null, "İpek Kaya", "05321112233", "");
    Reddedilmeli(() => service.Kaydet(musteri.Id, "Bozulmamalı", "05321112233", ""), "Güncellemede başka müşterinin numarası reddedilir");
    Reddedilmeli(() => service.Kaydet(musteri.Id, "", "05321234567", ""), "Geçersiz güncelleme reddedilir");
    Reddedilmeli(() => service.Kaydet(musteri.Id, "Bozulmamalı", "5555555555", ""), "Tek rakamdan oluşan numarayla güncelleme reddedilir");
    Dogrula(service.Listele().Single(m => m.Id == musteri.Id).AdSoyad == "Işıl Yılmaz", "Geçersiz güncellemeler eski kaydı bozmaz");
    Reddedilmeli(() => service.Kaydet(int.MaxValue, "Bulunmayan", "05324445566", ""), "Olmayan kayıt güncellenmez");
    using (var db = new TakipDbContext(TakipDbContext.AyarlariOlustur(testDb)))
    {
        bool engellendi = false;
        try
        {
            db.Database.ExecuteSqlRaw("INSERT INTO Musteriler (AdSoyad, Telefon, Aciklama) VALUES ('Test', '05321234567', '')");
        }
        catch (SqliteException ex) when (ex.SqliteExtendedErrorCode == 2067) { engellendi = true; }
        Dogrula(engellendi, "Veritabanı da telefon tekilliğini korur");
        Dogrula(db.Database.GetAppliedMigrations().Count() == 3, "Müşteri, hizmet ve sipariş migration'ları izlenir");
    }
    service.Sil(musteri.Id);
    Dogrula(new MusteriService(testDb).Listele().All(m => m.Id != musteri.Id), "Silme yeni bağlantıda da kalıcıdır");
    Reddedilmeli(() => service.Sil(musteri.Id), "Silinmiş kayıt tekrar silinemez");
    Dogrula(service.Listele().Single().AdSoyad == "İpek Kaya", "Silme diğer müşteriyi etkilemez");
    HizmetChecks.Run(testKlasoru, Dogrula);
    SiparisChecks.Run(testKlasoru, Dogrula);
    BildirimTaslagiChecks.Run(Dogrula);
    ClayRenderingChecks.Run(Dogrula);
    NavigationChecks.Run(testKlasoru, Dogrula);
    UiPolishChecks.Run(testKlasoru, Dogrula);
    ScreenFitChecks.Run(testKlasoru, Dogrula);
    Console.WriteLine($"\n{kontrol} kontrol geçti. Test veritabanı: {testDb}");
    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine(ex);
    return 1;
}
finally
{
    SqliteConnection.ClearAllPools();
}
