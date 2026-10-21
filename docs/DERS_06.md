# Ders 6: Tek pencere içinde sayfa geçişi

Ana sayfa, müşteriler ve hizmetler artık aynı pencerenin içinde gösterilir.
Üstteki menü her sayfada görünür; açık sayfanın düğmesi lila renkle vurgulanır.
Gezinme üst menü üzerinden yapılır; ana sayfada ek gezinme düğmesi bulunmaz.

## Güncel sürümü açma

1. Visual Studio'da **Shift+F5** ile eski çalışmayı durdur.
2. Dosyaların değiştiği bildirilirse **Tümünü yeniden yükle** seç.
3. **F5** ile yeniden çalıştır.
4. **Müşteriler**, **Hizmetler ve fiyatlar**, **Ana sayfa** menülerini sırayla dene.
   Görev çubuğunda ve masaüstünde tek uygulama penceresi bulunmalı.
5. Müşteri adı alanına bir taslak yaz. Hizmetlere geçip müşterilere dön;
   yazdığın taslak ve arama koşulu korunmalı. Taslak, kaydet düğmesine basmadan veritabanına yazılmaz.
6. Hizmet sayfasında da aynı geçişi dene. Aktif hizmet filtresi korunmalı.
7. Pencereyi küçült. İçerik sığmazsa sağdaki kaydırma çubuğuyla aşağı in;
   üst menü yerinde kalırken kayıt düğmelerine ulaşabilmelisin.

## Kodda ne değişti?

- `AnaForm`, uygulamanın tek ana penceresidir. Kalıcı menüyü ve içerik alanını barındırır.
- `Views/MusterilerView` ve `Views/HizmetlerView`, `UserControl` sınıfından türetilir.
  Bunlar bağımsız pencere açmak yerine ana pencerenin içine yerleşir.
- Her sayfa ilk kullanımda oluşturulur. Geçişlerde aynı nesne gizlenip gösterilir;
  böylece taslaklar ve aramalar uygulama açıkken korunur.
- `AcceptButton`, açık sayfanın kaydet düğmesine bağlanır. Ana sayfada varsayılan bir Enter işlemi yoktur.
- Ana pencere kapatıldığında içerdiği sayfalar da kapatılır ve kaynakları serbest bırakılır.

Bu düzenleme veritabanı şemasını veya mevcut müşteri ve hizmet kayıtlarını değiştirmez.
Uygulama kapanınca kaydedilmemiş taslaklar kaybolur; kaydedilen kayıtlar korunur.

## Doğrulama

75 otomatik kontrol geçti. Bunların 13'ü tek pencere, menü geçişleri, Enter ile kayıt,
taslakların korunması, küçük pencerede kaydırma ve kapanış davranışını kontrol eder.
Bu kontroller ayrı bir deneme veritabanı kullanır.
