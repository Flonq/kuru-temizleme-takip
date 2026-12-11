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
3. `F5` tuşuna basın veya yeşil Başlat düğmesini kullanın.
4. **Müşteriler** ve **Hizmetler ve fiyatlar** sayfalarından birer demo kaydı oluşturun.
5. **Siparişler** sayfasında müşteri, planlanan tarih, hizmet ve miktarı seçin.
   **Ekle** ile kalemi siparişe katın ve **Kaydet** ile tamamlayın.
6. Listeden siparişi açın, **Durumu ilerlet** ile iş akışını deneyin.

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
3. Sipariş listesinden bir kayıt seçip **AI mesaj taslağı** düğmesine basın.
   Taslağı ekranda düzenleyebilir ve panoya kopyalayabilirsiniz.

Uygulama yerel modele sipariş numarası, durum ve planlanan teslim tarihini gönderir.
Müşteri adı, telefon ve not alanı model isteğine eklenmez. Mesajı kullanıcı manuel iletir.
[LM Studio API belgesi](https://lmstudio.ai/docs/developer/openai-compat)

### DevExpress paketleri çevrimdışı olduğunda

DevExpress'siz geliştirme derlemesi, SQLite ve ekran akışlarını çevrimdışı doğrulamak içindir.
Föyün arayüz koşulu için varsayılan, DevExpress etkin derlemeyi kullanın.

```powershell
dotnet run -p:DevExpressEtkin=false --project src/KuruTemizlemeTakip
dotnet run -p:DevExpressEtkin=false --project tests/KuruTemizlemeTakip.Tests
```

## Veri saklama

İlk kayıt ekranı açıldığında veritabanı otomatik hazırlanır.

```text
%LOCALAPPDATA%\KuruTemizlemeTakip\takip.db
```

Kayıtlar uygulama kapanınca ve proje yeniden derlenince korunur.
Telefonlar Türkiye numarası olarak, başında sıfır bulunan 11 rakamla saklanır.
Örneğin `0532 123 45 67`, `5321234567` ve `+90 532 123 45 67` aynı numaradır.
Bu ilk sürümde her telefon bir müşteriye aittir.
Beklenmeyen hatalar aynı klasörde `hatalar.log` dosyasına kaydedilir.

Hizmetler **Hizmetler ve fiyatlar** ekranından yönetilir. Fiyatlar `125,50` veya `125.50`
biçiminde, binlik ayırıcı olmadan girilir; veritabanında kuruş olarak tam sayıyla tutulur.
Aynı ad ve birimle iki hizmet oluşturulamaz. Kullanılmayan hizmetler pasife alınır;
aktif hizmet filtresi bu kayıtları gizler. Fiyat düzenlemek aktiflik durumunu değiştirmez.

Sipariş kalemlerinde miktar binlik ölçekle, fiyat kuruş üzerinden tam sayı olarak saklanır.
Kalem tutarı iki ondalığa yuvarlanır, sipariş toplamı bu tutarlardan hesaplanır. Müşterinin
sipariş geçmişi varsa müşteri silinemez. Teslim edilen sipariş ayrıntıları okunabilir,
değişiklik ve silme yalnızca açık siparişlere uygulanır.

## Tasarım

`UI/` klasöründeki ortak bileşenler, Windows Forms üzerinde çizilen claymorphism görünümünü sağlar:

- `ClayTheme`: renk paleti, yuvarlatılmış çizim yolları, gölge ve hacim çizimi.
- `ClayCard`: içerik kartları.
- `ClayButton`: fare, klavye odağı, basılma ve devre dışı durumları bulunan düğmeler.
- `ClayTextBox`: yerel metin kutusunu saran yuvarlatılmış giriş alanları.
- `ClayComboBox`: aynı pencere içinde çizilen, klavyeyle de kullanılan parça/kilogram listesi.
- `ClayCheckBox`: aktif hizmet filtresi için pastel seçim kutusu.
- `ClayNotice`: açıklama satırının yerini alan kompakt uyarı ve silme onayı alanı; sayfayı büyütmez.
- `ClayDataGridView`: müşteri tablosu ve boş sonuç mesajı.
- `ClayMark`: ana ekranda pencereyle ölçeklenen askı çizimi.

Arayüz DPI ölçeğine göre boyutlanır. Kayıt iş mantığı ve veritabanı modeli tasarımdan ayrıdır.
DevExpress sipariş tablosu aynı pastel renk paletini kullanır. Tasarım kararları `docs/DERS_03.md` içindedir.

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

Tek pencere düzenine geçildikten sonra toplam 75 kontrol geçti. Müşteri ve hizmet ekranları
`UserControl` sayfalarına dönüştürüldü; üst menüyle aynı pencere içinde açılıyor.

Ana sayfanın içerik düğmeleri kaldırıldı; menü tek gezinme noktasıdır. Noktalı odak çerçeveleri
yumuşak vurgularla değiştirildi. Birim listesi, uyarılar ve silme onayı uygulamanın içinde
çizilir. Son doğrulamada 114 kontrol geçti; derleme sıfır hata ve sıfır uyarıdır.

Uyarı ve onaylar açıklama alanının yerinde gösterilir; ana sayfa kaydırma gerektirmez.
Normal ve minimum pencere boyutlarında, %100 ve %125 ölçekle önceki ekranların, mesajların
ve düğmelerin kırpılmadan sığdığı kontrol edildi. Kayıt tabloları ve uzun not alanları
gerektiğinde kendi içlerinde kaydırılır.

11 Aralık 2026: sipariş akışı ve model API'sini taklit eden istemci testi, DevExpress'siz
geliştirme derlemesinde doğrulandı. Gerçek DevExpress paketleriyle derleme ve yerel sohbet
modeliyle canlı mesaj üretimi teslim öncesi doğrulanacak.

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

