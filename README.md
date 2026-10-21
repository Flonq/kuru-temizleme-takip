# Kuru Temizleme Takip

Nesne Tabanlı Programlama dersi bireysel dönem projesi.

Hedef: müşterileri, hizmetleri ve siparişlerin teslim sürecini izleyen;
yapay zekâ ile müşteri bilgilendirme taslağı üreten bir masaüstü uygulaması.

## Şu an çalışan bölüm

- C# ve .NET 10 ile Windows Forms proje iskeleti.
- Ana pencere ve çalışan bir deneme düğmesi.
- Visual Studio tasarımcısına uygun `AnaForm.cs` ve `AnaForm.Designer.cs` ayrımı.

Bu ilk öğrenme adımında standart Windows Forms kontrolleri kullanılıyor.
Teslim sürümüne DevExpress, SQLite / EF Core ve gerçek yapay zekâ entegrasyonu eklenecek.
Müşteri ve sipariş kayıtları henüz uygulanmadı.

## Gereksinimler

- Windows.
- Visual Studio Community 2026, .NET masaüstü geliştirme iş yükü.
- .NET 10 SDK.

## Visual Studio ile çalıştırma

1. `KuruTemizlemeTakip.sln` dosyasını açın.
2. Çözümün yüklenmesini bekleyin.
3. `F5` tuşuna basın veya yeşil Başlat düğmesini kullanın.
4. Açılan pencerede **Uygulamayı dene** düğmesine basın.
5. **İlk deneme başarılı** ileti kutusunu ve pencerenin altındaki durum yazısını kontrol edin.
6. Pencereyi kapatarak veya Visual Studio'da `Shift+F5` ile çalışmayı durdurun.

## Komut satırı

Proje kök klasöründe:

```powershell
dotnet build KuruTemizlemeTakip.sln
dotnet run --project src/KuruTemizlemeTakip/KuruTemizlemeTakip.csproj
```

## Dosyalar

- `Program.cs`: uygulamanın başladığı yer.
- `AnaForm.cs`: pencerenin davranışı ve düğme olayları.
- `AnaForm.Designer.cs`: pencere üzerindeki kontroller ve yerleşim.
- `docs/DERS_01.md`: ilk çalıştırma adımları ve kısa C# açıklamaları.

## Geliştirme sırası

1. İlk pencereyi çalıştırma ve GitHub başlangıcı.
2. Müşteri sınıfı, veritabanı ve müşteri kayıt işlemleri.
3. Hizmetler, siparişler, ücret hesabı ve durum takibi.
4. DevExpress ekranları ve ana ekran özetleri.
5. Yapay zekâ ile bilgilendirme taslağı.
6. Doğrulama, rapor ve canlı demo.

