# Ders 1: İlk pencereyi çalıştırma

Bu ders ilk sürümü anlatır ve kullanıcı tarafından tamamlandı.
Güncel sürümde deneme düğmesinin yerine **Müşterileri yönet** düğmesi bulunur.
Yeni adımlar için `DERS_02.md` dosyasına geç.

## Yapılacaklar

1. Visual Studio başlangıç ekranında **Proje veya çözüm aç** seçeneğine tıkla.
2. Bu projenin kökündeki `KuruTemizlemeTakip.sln` dosyasını seç.
3. Yükleme bitince **F5** tuşuna bas. Gerekirse **Fn+F5** veya yeşil Başlat düğmesini kullan.
4. **Kuru Temizleme Takip** başlıklı pencere açılmalı.
5. **Uygulamayı dene** düğmesine bas.
6. **İlk deneme başarılı** başlıklı ileti kutusunu görmeli, **Tamam** düğmesine basınca
   ana pencerenin altındaki durum yazısının değiştiğini görmelisin.
7. Ana pencereyi kapat. Visual Studio'ya dön.

## Bu adımda üç kavram

### Sınıf

`AnaForm`, ana pencerenin nasıl görüneceğini ve nasıl davranacağını tanımlar.
`public partial class AnaForm : Form` satırındaki `: Form`, Windows Forms'un
hazır pencere özelliklerini kalıtımla aldığımızı gösterir.

### Nesne

`Program.cs` içindeki `new AnaForm()`, bu sınıftan gerçek bir pencere nesnesi oluşturur.
`Application.Run(...)`, pencereyi gösterir ve kullanıcı etkileşimlerini dinlemeye başlar.

### Olay ve metot

Düğmenin `Click` olayı, tıklama olduğunda haber verir.
`DenemeButton_Click`, bu olaya bağlanan metottur. Durum yazısını değiştirir ve bir ileti gösterir.

## Kodu görmek

Visual Studio'da **Görünüm > Çözüm Gezgini** menüsünü aç.
`src > KuruTemizlemeTakip` altında `Program.cs` ve `AnaForm.cs` dosyalarını bul.
`AnaForm.cs` seçiliyken **F7**, kodu; **Shift+F7**, görsel tasarımcıyı açar.
Dosyanın altındaki `AnaForm.Designer.cs`, görsel kontrollerin yerleşimini içerir.

Sonraki derste `Musteri` sınıfını ve müşterilerin nasıl saklanacağını ele alacağız.
