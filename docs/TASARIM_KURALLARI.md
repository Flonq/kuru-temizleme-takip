# Tasarım kuralları

Ana içerik ve eylemler aynı ekrana sığar. Açılış ekranı **Ana sayfa**dır. Bu sayfa
sipariş sayılarını durum bazında gösterir. **Yeni sipariş** kayıt formunu,
**Siparişleri gör** sipariş listesini açar.
Sol menü bölümler arasında geçiş sağlar. **Siparişler** listesinden bir kayıt seçildiğinde
sağ detay paneli sipariş bilgilerini ve duruma uygun eylemleri gösterir.
Sayfalarda ortak kenar boşlukları, açık yüzeyler, ince sınırlar ve petrol mavisi birincil eylemler kullanılır.

- Ana pencerenin desteklenen en küçük boyutunda form alanları, arama, liste ve eylem
  düğmeleri görünür kalır. Sayfanın kendisine yatay veya dikey kaydırma eklenmez.
- Çok sayıdaki kayıt için yalnızca tablonun kendi içinde; uzun not için yalnızca
  metin alanının içinde kaydırma kullanılabilir. Bunlar tüm sayfayı hareket ettirmez.
- Uyarı ve silme onayı kayıt sayısının yerini alır. Sayfanın yüksekliğini artırmaz,
  form alanlarının üstünü kapatmaz ve ayrı bir pencere açmaz.
- Düğmeler ve girişler kompakt ama okunabilir tutulur. Eylemler mümkün olduğunda
  tek sırada; ilişkili kısa alanlar yan yana yerleştirilir.
- Klavye odağı, Tab sırası, Enter ve Escape davranışları korunur. Silme onayında
  varsayılan eylem vazgeçmektir.
- Her yeni ekran normal ve en küçük pencere boyutunda; normal durum, uyarı ve onay
  açıkken kontrol edilir. Kontrollerin yalnızca pencere içinde olması yetmez:
  kapsayıcıları tarafından kırpılmaması ve mesajın tamamının okunması da doğrulanır.
- Ölçek değişikliklerinde kontroller yeniden düzenlenir. Yeni hedef ölçekleri de aynı
  kontrollerden geçirin.

`ScreenFitChecks`, bu kuralları müşteri ve hizmet sayfalarında ayrı bir deneme
veritabanıyla kontrol eder. `NavigationChecks` sipariş listesini ve sağ paneli de kapsar.

## Ölçek ve pencere doğrulaması

- 13 Aralık 2026 tarihinde Ana sayfa ve Siparişler akışları Windows %100 (`96 DPI`) ve
  %125 (`120 DPI`) oturumlarında incelendi. Fiziksel `1280 × 800` normal pencere %100'de
  ölçüldü. %125'te normal boyut `1600 × 1000`, minimum boyut `1375 × 850` idi.
- 14 Aralık 2026 tarihinde Müşteriler ve Hizmetler ekranları %125 (`120 DPI`) ölçekte
  normal, minimum ve tam ekran boyutlarında incelendi. Minimum boyut uygulama koduyla
  ayarlandı. Pencere kenarını fareyle sürükleyerek minimum boyuta ulaşma ve uzun tablo
  hücrelerinde araç ipucu davranışı doğrulanmadı.
- Hizmetler boş liste ve sonuçsuz arama metni %125'te normal boyutta, Siparişler detayında
  sipariş numarası sığması %125'te normal ve minimum boyutta yeniden doğrulandı. Bu
  düzeltmeler fiziksel Windows %100 ölçeğinde yeniden ölçülmedi. Müşteriler ve Hizmetler
  ekranlarındaki altı görsel tutarlılık ve okunabilirlik bulgusu (B02–B07) açık.
