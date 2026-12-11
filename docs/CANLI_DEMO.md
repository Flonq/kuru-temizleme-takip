# Kuru Temizleme Takip canlı demo akışı

## Hazırlık

- Visual Studio'dan DevExpress etkin sürümü açın. **Siparişler** sayfasında tabloyu ve eylem düğmelerini kontrol edin.
- LM Studio'da yerel sohbet modelini ve 1234 portundaki sunucuyu başlatın. Hazır durumdaki bir siparişle bir taslak üretin.
- Demo için örnek müşteri ve hizmetler kullanın. Öğretim elemanının özel GitHub reposuna erişebildiğini doğrulayın.

## Gösterim

| Adım | Uygulamada yapılacak işlem | Ekranda görülecek sonuç |
|---|---|---|
| Müşteri | Demo müşteri ekleyin ve adla arayın. Aynı telefonu farklı biçimde bir kez daha kaydetmeyi deneyin. | Müşteri listelenir ve yinelenen telefon için sayfa içinde uyarı çıkar. |
| Hizmet | Gömlek ütülemeyi 85 TL/adet, yıkamayı 120 TL/kg olarak kaydedin. | Fiyat ve birimler katalogda görünür. |
| Sipariş | **Yeni sipariş** ile formu açın. Aynı müşteriye 2 adet ütü ve 1,25 kg yıkama ekleyip kaydedin. | Toplam 320 TL ve ilk durum Alındı görünür. |
| Durum | Listeden siparişi seçin. Sağ panelde **Temizliğe al** ve **Hazır işaretle** düğmelerini kullanın. | Liste ve detay paneli yeni durumu yansıtır. |
| Yapay zekâ | Hazır siparişin detayında **Mesaj taslağı** düğmesine basın. | Yerel model düzenlenebilir Türkçe müşteri mesajı üretir. |
| Kalıcılık | Uygulamayı kapatıp açın. Siparişi bulup teslim edildi durumuna geçirin. | Kayıt dosyada korunur ve teslim sonrası ayrıntılar okunabilir. |

## Teknik anlatım

Arayüz, servis ve veri katmanını bir sipariş üzerinden anlatın. `SiparislerView`
formdaki girdileri `ISiparisService` üzerinden iletir. `Siparis` durum geçişini,
`SiparisKalemi` miktar ve satır tutarını yönetir. `TakipDbContext` dört tabloyu
ve bunların yabancı anahtarlarını SQLite'a eşler. Hizmet fiyatını sonradan
değiştirerek önceki sipariş tutarının neden değişmediğini gösterin.

Modelin gönderdiği taslak yerel uygulamaya döner. Model çağrısı sipariş numarası,
durum ve planlanan tarih ile yapılır. Müşteri bilgilerini ve mesaj gönderimini
uygulamanın ekranından açıklayın.
