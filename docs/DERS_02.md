# Ders 2: Müşteri kaydını deneme

Hedef: kayıt ekleme, arama, düzenleme, silme ve kalıcılığı görmek.
Ek bir veritabanı programı kurman gerekmiyor; SQLite dosyası otomatik hazırlanır.

## Çalıştırma

1. Önceki uygulama hâlâ açıksa kapat veya Visual Studio'da **Shift+F5** kullan.
2. Visual Studio dışarıdan değişen çözümü yeniden yüklemeyi sorarsa **Yeniden yükle** seç.
3. Üstte çalıştırılacak projenin **KuruTemizlemeTakip** olduğuna bak.
   Yanlışsa Çözüm Gezgini'ndeki aynı adlı projeye sağ tıklayıp **Başlangıç Projesi Olarak Ayarla** seç.
4. **F5** ile çalıştır. İlk seferde paket geri yüklemesinin bitmesini bekle.
5. Ana penceredeki **Müşterileri yönet** düğmesine bas.

## Deneme sırası

1. Alanlar boşken **Müşteriyi ekle** düğmesine bas. Uyarı gösterilmeli ve kayıt oluşmamalı.
2. Ad soyad: `Cansu Deneme`, telefon: `0532 000 00 01`, açıklama: `İlk deneme kaydı` yaz.
3. **Müşteriyi ekle** düğmesine bas. Kayıt sağdaki listede görünmeli.
4. Uygulamayı tamamen kapatıp yeniden **F5** ile aç. Müşteri ekranında kayıt hâlâ görünmeli.
5. Arama kutusuna `Cansu` yaz; müşteri bulunmalı. Sonra aramayı temizle.
6. Listede müşteriyi seçip **Seçileni düzenle** düğmesine bas. Bilgiler sola gelmeli.
7. Açıklamayı `Güncellendi` yapıp **Değişiklikleri kaydet** düğmesine bas.
8. **Yeni kayıt / formu temizle** düğmesine bas. Farklı bir ad ve aynı telefonu
   `+90 532 000 00 01` biçiminde yaz. Ekleme çift kayıt uyarısıyla durmalı.
9. Listeden deneme müşterisini seçip **Seçileni sil** düğmesine bas.
   **Hayır** seçtiğinde kayıt korunmalı; tekrar deneyip **Evet** seçtiğinde silinmeli.

Silme işlemi kayıtları kalıcı kaldırır. Bu denemede kendi oluşturduğun deneme kaydını kullan.

## Kodun düzeni

| Parça | Görevi |
|---|---|
| `Models/Musteri.cs` | Müşteri bilgisini ve geçerli veri kurallarını tanımlar. |
| `Data/TakipDbContext.cs` | Sınıfların veritabanı tablolarına eşlenmesini tanımlar. |
| `Services/IMusteriService.cs` | Müşteri ekranının kullanacağı işlemleri tanımlar. |
| `Services/MusteriService.cs` | Kayıt, arama, güncelleme ve silme işlemlerini gerçekleştirir. |
| `Views/MusterilerView.cs` | Ekran olaylarını karşılar ve servisi çağırır. |

Bu yollar uygulama projesinin içindedir.

## Öğrenilecek üç kavram

**Kapsülleme:** `Musteri.AdSoyad` gibi property'lerin `private set` olması,
değerlerin dışarıdan gelişigüzel değiştirilmesini önler. Bilgiler `BilgileriGuncelle`
metodundaki kurallardan geçerek değiştirilir.

**Arayüz (interface):** `IMusteriService`, ekrana gereken işlemleri tanımlar.
Ekran, kayıt işlemlerinin ayrıntılarını bu arayüzün arkasındaki sınıfa bırakır.

**Veri erişimi:** EF Core, C# sınıflarıyla SQLite tabloları arasında çalışır.
Her işlemde kısa ömürlü bir veritabanı bağlantısı kullanılır; kayıtları bellekte tutmakla yetinilmez.

## Telefon kuralı

Türkiye telefonları kabul edilir; başında sıfır olan 11 rakamla saklanır.
Boşluk, parantez ve tire kullanılabilir; +90 ile yazılan numaralar da düzenlenir.
Bu sürümde aynı telefon iki farklı müşteriye verilemez.

## Veritabanını koruma

Kayıt dosyası Windows kullanıcı verileri klasöründedir:
`%LOCALAPPDATA%\KuruTemizlemeTakip\takip.db`.
Derleme, bu dosyayı silmez. İleride ekleyeceğimiz hizmet ve sipariş tabloları
EF Core migration'larıyla mevcut veritabanına eklenecek.
