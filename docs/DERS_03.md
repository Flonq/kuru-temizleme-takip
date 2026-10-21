# Ders 3: Claymorphism tasarımı

Kullanıcı tercihi: ana pencere, müşteri ekranı ve sonraki ekranlar claymorphism görsel diliyle geliştirilecek.

## Görünüm

- Açık, hafif lila zemin ve koyu metinler.
- Büyük yuvarlatılmış kartlar, yumuşak alt gölge ve açık üst kenarlar.
- Ana işlemlerde lila, silme işleminde şeftali tonları.
- İçeri gömülü görünümde giriş alanları; odaktaki alanda belirgin lila çerçeve.
- Ana ekranda askı ve köpükleri temsil eden, kodla çizilmiş görsel.
- Müşteri tablosunda hafif satır ayrımı ve seçili satır için lila vurgu.

## Çizim düzeltmesi

Canlı pencerede düğmelerin çevresinde siyah dikdörtgenler ve bazı düğmelerin arkasında
başka alanlardan kalan yazılar görüldü. WinForms'un iç içe şeffaf kontrolleri için
arka plan çizimine güvenmek yerine her kontrolün bulunduğu kart yüzeyi açıkça çiziliyor.
Kart başlıkları, alt kontrollere arka plan olarak kopyalanmıyor. Metinler kendi çizim
sınırları içinde tutuluyor. Bu durumlar için 7 otomatik çizim kontrolü eklendi.

## Yeni sürümü açma

1. Çalışan uygulamayı kapat veya Visual Studio'da **Shift+F5** kullan.
2. Dışarıdan değişiklik bildirimi varsa **Tümünü yeniden yükle** seç.
3. **F5** ile çalıştır. Ana pencere artık claymorphism görünümündedir.
4. **Müşterileri yönet** düğmesiyle müşteri ekranını aç.
5. Önceden eklediğin kaydın listede bulunduğunu kontrol et.
6. Kayıt seçip **Seçileni düzenle** düğmesiyle bilgileri forma getir.
7. **Yeni kayıt / formu temizle** düğmesiyle ekleme durumuna dön.

## OOP ile bağlantısı

`ClayButton : Button` ve `ClayCard : Panel` gibi sınıflar, hazır Windows Forms
kontrollerinden kalıtım alır. Mevcut tıklama, etkinlik ve klavye davranışlarını kullanırken
`OnPaint` metodunu geçersiz kılarak kendi görünümlerini çizerler.

`ClayTextBox` ise bir yerel `TextBox` kontrolünü kapsar. Bu, **bileşim** örneğidir:
giriş davranışını hazır kontrolden alır ve dış görünümünü ayrı olarak yönetir.
Metin değişince arama gibi ekran olaylarına haber vermeye devam eder.

Tasarım kodu `UI/` klasöründe; müşteri kuralları `Models/` ve `Services/` klasörlerinde kalır.
Sonraki ekranlarda aynı bileşenler yeniden kullanılacak.

## DevExpress aşaması

Bu sürüm ortak görsel dili kurar. Föyde istenen DevExpress kontrolleri,
deneme takvimine göre sonraki aşamada eklenecek; pastel palet ve kart düzeni korunacak.
