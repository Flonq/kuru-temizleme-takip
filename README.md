# Kuru Temizleme Takip

Nesne Tabanlı Programlama dersi bireysel dönem projesi.

GitHub: [Flonq/kuru-temizleme-takip](https://github.com/Flonq/kuru-temizleme-takip)

Repo geliştirme sırasında Private olarak tutulur. Ders tesliminde hocaya erişim sağlanacaktır.

Hedef: müşterileri, hizmetleri ve siparişlerin teslim sürecini izleyen;
yapay zekâ ile müşteri bilgilendirme taslağı üreten bir masaüstü uygulaması.

## Uygulama özellikleri

- Müşteri kaydı, Türkçe ad veya telefonla arama, düzenleme ve onayla silme.
- Parça veya kilogram üzerinden fiyatlandırılan hizmet kataloğu ve aktiflik yönetimi.
- Birden fazla hizmet içeren siparişler, otomatik ücret hesabı ve planlanan teslim tarihi.
- Sipariş listesinde durum ve müşteri filtresi. Durum akışı Alındı → Temizleniyor → Hazır → Teslim edildi.
- Sipariş kaydedilirken hizmet adı, birim ve fiyatın kalemlerde saklanması.
- Sipariş listesindeki DevExpress `GridControl` ve `SimpleButton` bileşenleri.
- LM Studio'da çalışan sohbet modeliyle düzenlenebilir Türkçe müşteri mesajı taslağı.
- SQLite ve Entity Framework Core 10.0.13 ile kalıcı kayıtlar ve sürümlü veritabanı şeması.

## Gereksinimler

- Windows.
- Visual Studio Community 2026, .NET masaüstü geliştirme iş yükü.
- .NET 10 SDK.
- DevExpress WinForms 26.1.6 ve geçerli deneme veya ürün lisansı.
  Unified Installer veya NuGet üzerinde kullanılabilen lisans kurulum adımları için
  [DevExpress kurulum belgesine](https://docs.devexpress.com/GeneralInformation/116042/installation/install-products) bakın.
- İlk NuGet paket geri yüklemesi için internet veya yerel paket kaynağı.
- Yapay zekâ demosu için LM Studio ve yerel bir sohbet modeli.

## Visual Studio ile çalıştırma

1. `KuruTemizlemeTakip.sln` dosyasını açın.
2. Çözümün yüklenmesini bekleyin.
3. `F5` tuşuna basın veya yeşil Başlat düğmesini kullanın. Uygulama **Ana sayfa** ile açılır.
4. Sol menüdeki **Müşteriler** ve **Hizmetler** sayfalarından birer demo kaydı oluşturun.
5. Sol menüden **Ana sayfa**ya dönüp **Yeni sipariş** düğmesiyle formu açın.
   Müşteri, planlanan teslim tarihi, hizmet ve miktarı seçin. **Ekle** ile kalemi siparişe
   katın ve **Kaydet** ile tamamlayın.
6. Listeden sipariş seçin. Sağ panelde **Temizliğe al**, **Hazır işaretle** ve **Teslim et** işlemlerini deneyin.

## Komut satırı

Proje kök klasöründe:

```powershell
dotnet build KuruTemizlemeTakip.sln
dotnet run --project src/KuruTemizlemeTakip/KuruTemizlemeTakip.csproj
```

### Yerel yapay zekâ

1. LM Studio'da Türkçe yanıt üretebilen bir sohbet modeli yükleyin.
2. Developer bölümünde sunucuyu `127.0.0.1:1234` adresinde başlatın.
   Tek bir sohbet modeli listeleniyorsa uygulama onu otomatik seçer.
   Birden çok model varsa `KURU_TEMIZLEME_AI_MODEL` ortam değişkenini
   LM Studio'daki model kimliğine ayarlayın ve uygulamayı yeniden başlatın.
3. Sipariş listesinden bir kayıt seçip sağ paneldeki **Mesaj taslağı** düğmesine basın.
   Taslağı ekranda düzenleyin ve **Kopyala** düğmesiyle panoya alın.

Uygulama yerel modele sipariş numarası, durum ve planlanan teslim tarihini gönderir.
Müşteri adı, telefon ve not alanı model isteğine eklenmez. Mesajı kullanıcı manuel iletir.
14 Aralık 2026 tarihli canlı WinForms denemesinde `google/gemma-4-e4b` modeli **Hazır** ve
**Temizleniyor** durumları için Türkçe taslak üretti. Temizleniyor taslağında planlanan teslim
tarihi doğru gösterildi. Düzenlenen Hazır taslağı **Kopyala** ile panoya birebir aktarıldı.
**Alındı** ve **Teslim edildi** durumlarında canlı taslak denemesi yapılmadı.

[LM Studio API belgesi](https://lmstudio.ai/docs/developer/openai-compat)

### DevExpress paketleri çevrimdışı olduğunda

DevExpress'siz geliştirme derlemesi, SQLite ve ekran akışlarını çevrimdışı doğrulamak içindir.
Föyün arayüz koşulu için varsayılan, DevExpress etkin derlemeyi kullanın.

```powershell
dotnet run -p:DevExpressEtkin=false --project src/KuruTemizlemeTakip
dotnet run -p:DevExpressEtkin=false --project tests/KuruTemizlemeTakip.Tests
```

## Veri saklama

Uygulama açılırken Ana sayfadaki sipariş özeti için veritabanı otomatik hazırlanır.

```text
%LOCALAPPDATA%\KuruTemizlemeTakip\takip.db
```

Kayıtlar uygulama kapanınca ve proje yeniden derlenince korunur.
Telefonlar Türkiye numarası olarak, başında sıfır bulunan 11 rakamla saklanır.
Uluslararası girişte +90 biçimi kullanılır. Baştaki 0 ve ülke kodu çıkarıldığında
10 rakamın tamamı aynı olan numaralar yeni kayıt ve güncellemelerde reddedilir.
Örneğin `0532 123 45 67`, `5321234567` ve `+90 532 123 45 67` aynı numaradır.
Bu ilk sürümde her telefon bir müşteriye aittir.
Müşteri ve hizmet tablolarındaki **Sıra** sütunu görünür satırları 1'den başlatır.
Sipariş numaraları kayıtların kalıcı referansıdır.
Beklenmeyen hatalar aynı klasörde `hatalar.log` dosyasına kaydedilir.

Hizmetler **Hizmetler** ekranından yönetilir. Fiyatlar `125,50` veya `125.50`
biçiminde, binlik ayırıcı olmadan girilir; veritabanında kuruş olarak tam sayıyla tutulur.
Aynı ad ve birimle iki hizmet oluşturulamaz. Kullanılmayan hizmetler pasife alınır;
aktif hizmet filtresi bu kayıtları gizler. Fiyat düzenlemek aktiflik durumunu değiştirmez.

Sipariş kalemlerinde miktar binlik ölçekle, fiyat kuruş üzerinden tam sayı olarak saklanır.
Kalem tutarı iki ondalığa yuvarlanır, sipariş toplamı bu tutarlardan hesaplanır. Müşterinin
sipariş geçmişi varsa müşteri silinemez. Teslim edilen sipariş ayrıntıları okunabilir,
değişiklik ve silme yalnızca açık siparişlere uygulanır.

## Tasarım

Uygulama **Ana sayfa** ile açılır. Özet kartları **Alındı**, **Temizleniyor**, **Hazır** ve
**Teslim edildi** durumlarındaki sipariş sayılarını gösterir. Ana sayfaya dönüldüğünde
sayılar yenilenir. **Yeni sipariş** Siparişler sayfasındaki kayıt formunu, **Siparişleri gör**
sipariş listesini açar. Sol menüden Müşteriler ve Hizmetler sayfalarına da geçilebilir.
Siparişler sayfasında bir kayıt seçildiğinde sağ panel ayrıntıları ve ilgili eylemleri gösterir.
Müşteri ve hizmet sayfalarında liste sol, kayıt alanı sağ taraftadır.

Tam ekrana geçmek veya önceki pencere boyutuna ve konumuna dönmek için `F11` tuşunu
ya da başlık çubuğundaki **Tam ekran** / **Pencereye dön** düğmesini kullanın.

`UI/` klasöründeki ortak bileşenler düz yüzeyleri, ince sınırları, klavye odağını ve
satır içi durum görünümlerini yönetir. Arayüz Windows DPI ölçeğine göre boyutlanır.
Güncel kurallar `docs/TASARIM_KURALLARI.md` içindedir.

## Otomatik kontroller

```powershell
dotnet run --project tests/KuruTemizlemeTakip.Tests/KuruTemizlemeTakip.Tests.csproj
```

Bu, bağımsız konsol kontrol projesidir; `dotnet test` yerine yukarıdaki komutla çalışır.
Windows geçici klasöründe ayrı bir SQLite dosyası kullanır; gerçek müşteri veritabanına dokunmaz.
Migration, kalıcılık, Türkçe arama, telefon normalleştirme, çift kayıt engeli,
geçersiz ekleme/güncelleme ve silme kontrol edilir. Başarısızlıkta sıfırdan farklı çıkış kodu döner.
Ayrıca başlangıçta siyah boyanan tamponlarda düğmelerin normal, devre dışı, üzerine gelme
ve basılma durumları; panel arka planları ve kısmi çizimin sınırları doğrulanır.
Hizmet kontrolleri fiyat hassasiyetini, doğrulamayı, ad/birim tekilliğini, aktifliği
ve ilk şemadan ikinci şemaya geçerken müşteri verilerinin korunmasını kapsar.
Sayfa geçişleri, taslakların korunması, Enter ile kayıt, küçük pencerede ekrana sığma
ve ana pencere kapanınca sayfaların serbest bırakılması ayrıca kontrol edilir.
Sipariş kontrolleri çok kalemli kayıt, yuvarlama, eski fiyatı koruma, durum geçişi ve silmeyi
kapsar. Yapay zekâ istemcisinin istek ve yanıtı yerel model API'sini temsil eden deneme
yanıtıyla kontrol edilir.

## Dosyalar

- `Program.cs`: uygulamanın başladığı yer.
- `AnaForm.cs`: kalıcı menü, sayfa geçişleri ve Enter tuşunun açık sayfaya yönlendirilmesi.
- `AnaForm.Designer.cs`: pencere üzerindeki kontroller ve yerleşim.
- `docs/DERS_01.md`: ilk çalıştırma adımları ve kısa C# açıklamaları.
- `Models/Musteri.cs`: müşteri sınıfı ve geçerli veri kuralları.
- `Data/`: EF Core veritabanı modeli, dosya konumları ve migration'lar.
- `Services/`: müşteri işlemlerini ekranlardan ayıran arayüz ve iş mantığı.
- `Views/MusterilerView.cs`: müşteri ekranının davranışı.
- `docs/DERS_02.md`: müşteri ekranını deneme adımları ve OOP açıklamaları.
- `Models/Hizmet.cs`: hizmet modeli ve fiyatlandırma birimi.
- `Views/HizmetlerView.cs`: hizmet ve fiyat yönetimi ekranı.
- `Models/Siparis.cs` ve `Models/SiparisKalemi.cs`: sipariş, durum kuralları ve fiyat bilgileri.
- `Views/SiparislerView.cs`: sipariş formu, arama/filtreleme ve mesaj taslağı.
- `Services/BildirimTaslagiService.cs`: LM Studio'ya bağlanan yapay zekâ istemcisi.
- `docs/DERS_04.md`: hizmet ekleme, düzenleme ve aktiflik denemeleri.
- `docs/DERS_05.md`: Git, GitHub, commit ve push akışı.
- `docs/DERS_06.md`: tek pencere içinde sayfa geçişlerini deneme ve UserControl açıklaması.
- `docs/DERS_07.md`: odak görünümü, özel birim listesi ve sayfa içi bildirimleri deneme.
- `docs/TASARIM_KURALLARI.md`: yeni ekranlarda da uygulanacak ekrana sığma ve bildirim kuralları.

`Models`, `Data`, `Services` ve `Views` klasörleri `src/KuruTemizlemeTakip` altındadır.

## Doğrulama durumu

21 Ekim 2026: ilk müşteri kaydı ve uygulama yeniden açılınca korunması kullanıcı tarafından doğrulandı.
Claymorphism sürümü sıfır hata ve sıfır uyarıyla derlendi; 25 SQLite kontrolü geçti.
Kullanıcının canlı pencerede bildirdiği siyah düğme zeminleri ve düğmelerin arkasında kalan
yazılar, ortak arka plan çizimi ve GDI metin kırpma sınırları düzeltilerek giderildi.
Toplam 32 otomatik kontrol geçti: 25 veritabanı ve 7 çizim kontrolü.
Hizmet kataloğu eklendikten sonra toplam 62 kontrol geçti; derleme sıfır hata ve sıfır uyarıdır.
Hizmet ekranında ekleme, virgüllü/noktalı fiyat güncelleme, arama, pasife alma ve
yeniden aktifleştirme ayrı bir deneme veritabanında kontrol edildi.
Normal ve minimum pencere boyutlarının görüntüleri uygulama kontrollerinden render edilerek incelendi.
Yeni giriş alanları ve düğmelerle ekleme, arama ve güncelleme, ayrı bir deneme veritabanında kontrol edildi.
Önizlemelerde kullanılan örnek müşteri kayıtları kullanıcının gerçek veritabanına eklenmedi.

Tek pencere düzenine geçildiğinde 75 kontrol geçti. Müşteri ve hizmet ekranları
`UserControl` sayfalarına dönüştürüldü. Birim listesi, uyarılar ve silme onayı uygulama
penceresinde gösterilecek biçimde güncellendiğinde kontrol sayısı 114'e çıktı.

14 Aralık 2026 tarihinde DevExpress etkin çözüm derlemesi 0 hata ve 1 `DX1000` deneme
uyarısıyla tamamlandı. Aynı doğrulamada aşağıdaki `--system-dpi` koşusu **158/158** geçti
ve çıkış kodu `0` oldu.

```powershell
dotnet run --no-build --project tests/KuruTemizlemeTakip.Tests -- --system-dpi
```

Hizmetler boş liste ve sonuçsuz arama metni ile Siparişler detayındaki sipariş numarası
sığması Windows %125 (`DeviceDpi = 120`) ölçeğinde kontrol edildi. Bu düzeltmeler için
fiziksel Windows %100 ölçeği yeniden ölçülmedi. Canlı model denemesinin kapsamı
[Yerel yapay zekâ](#yerel-yapay-zekâ) bölümünde yer alıyor.

## Teknik kaynaklar

- [Microsoft EF Core SQLite sağlayıcısı](https://learn.microsoft.com/en-us/ef/core/providers/sqlite)
- [Microsoft EF Core migration belgeleri](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/)
- [WinForms özel çizilen düğmelerde şeffaf arka plan sorunu](https://github.com/dotnet/winforms/issues/13496)
- [DevExpress WinForms GridControl](https://docs.devexpress.com/WindowsForms/DevExpress.XtraGrid.GridControl)

## Geliştirme sırası

1. İlk pencere ve yerel commit geçmişi tamamlandı; GitHub reposu oluşturuldu.
2. Müşteri sınıfı, veritabanı ve müşteri kayıt işlemleri.
3. Hizmet kataloğu, fiyat ve aktiflik yönetimi.
4. Siparişler, kalem fiyatlandırması, teslim durumu ve veritabanı güncellemesi.
5. DevExpress sipariş bileşenleri ve yerel yapay zekâ istemcisi.

Canlı anlatım ve kabul senaryosu için [demo akışına](docs/CANLI_DEMO.md) bakın.

