# Kuru Temizleme Takip canlı demo akışı

## Hazırlık

- Prova için gerçek müşteri verilerinden ayrı bir Windows kullanıcı profili kullanın.
  Uygulama SQLite dosyasını o profilin `%LOCALAPPDATA%\KuruTemizlemeTakip` klasöründe açar.
  Demo kayıtlarında sentetik müşteri, telefon ve hizmet bilgileri kullanın.
- Visual Studio'dan DevExpress etkin sürümü açın. **Ana sayfa** ve sipariş özetinin
  göründüğünü kontrol edin. **Siparişleri gör** ile listeyi ilk açışta DevExpress deneme
  bildirimi çıkabilir. Bildirim çıkarsa kapatıp tablo ve eylemlerin erişilebilir olduğunu kontrol edin.
- LM Studio'da yerel sohbet modelini yükleyip sunucuyu `127.0.0.1:1234` adresinde başlatın.
  Canlı denemede `google/gemma-4-e4b` kullanıldı. Kurulum için [README](../README.md#yerel-yapay-zekâ) bölümüne bakın.
- Prova öncesi öğretim elemanının özel GitHub deposuna erişimini kontrol edin.

## Gösterim

| Adım | Uygulamada yapılacak işlem | Ekranda görülecek sonuç |
|---|---|---|
| Açılış | **Ana sayfa**daki sipariş özetine bakıp **Siparişleri gör** düğmesine basın. | Özet durum bazında sayıları, düğme sipariş listesini gösterir. |
| Müşteri | Demo müşteri ekleyin ve adla arayın. Aynı telefonu farklı biçimde bir kez daha kaydetmeyi deneyin. | Müşteri listelenir ve yinelenen telefon için sayfa içinde uyarı çıkar. |
| Hizmet | Gömlek ütülemeyi 85 TL/adet, yıkamayı 120 TL/kg olarak kaydedin. | Fiyat ve birimler katalogda görünür. |
| Sipariş | **Ana sayfa → Yeni sipariş** ile formu açın. Planlanan teslim tarihini seçip aynı müşteriye 2 adet ütü ve 1,25 kg yıkama ekleyin. **Kaydet** düğmesine basıp sipariş numarasını not edin. | Toplam 320 TL ve ilk durum Alındı görünür. |
| Temizleniyor taslağı | Sipariş detayında **Temizliğe al**, ardından **Mesaj taslağı** düğmesine basın. | Türkçe taslak doğru sipariş numarasını, Temizleniyor durumunu ve seçilen tarihi planlanan teslim tarihi olarak gösterir. |
| Hazır taslağı | **Siparişe dön**, **Hazır işaretle** ve **Mesaj taslağı** düğmelerini kullanın. Taslağı düzenleyip **Kopyala**ya basın. Panodaki metni geçici bir metin alanına yapıştırıp karşılaştırın. | Hazır durumu doğru görünür. Panoda düzenlenen metin bulunur. |
| Kalıcılık | Uygulamayı kapatıp aynı demo profiliyle yeniden açın. **Ana sayfa → Siparişleri gör** yolunu izleyip not ettiğiniz numarayla siparişi bulun. Durum ve toplamı kontrol ettikten sonra **Teslim et** düğmesine basın. | Sipariş, Hazır durumu ve 320 TL toplam korunur. Teslim sonrası ayrıntılar okunabilir. |

## Teknik anlatım

Arayüz, servis ve veri katmanını bir sipariş üzerinden anlatın. `SiparislerView`
formdaki girdileri `ISiparisService` üzerinden iletir. `Siparis` durum geçişini,
`SiparisKalemi` miktar ve satır tutarını yönetir. `TakipDbContext` dört tabloyu
ve bunların yabancı anahtarlarını SQLite'a eşler. Hizmet fiyatını sonradan
değiştirerek önceki sipariş tutarının neden değişmediğini gösterin.

Modele siparişle ilgili yalnızca sipariş numarası, durum ve planlanan teslim tarihi gönderilir.
Müşteri adı, telefon ve not alanları isteğe eklenmez. Modelin yanıtı uygulamada düzenlenebilir
bir taslak olarak açılır. **Kopyala** yalnızca düzenlenen metni panoya alır.
