# Tasarım kuralları

Ana içerik ve eylemler aynı ekrana sığar. Açılış ekranı sipariş listesidir.
Sol menü bölüm geçişlerini, sağ panel seçili kaydın ayrıntı ve düzenleme eylemlerini taşır.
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
- Ölçek değişikliklerinde kontroller yeniden düzenlenir. Mevcut ekranlar %100 ve
  %125 Windows ölçeklerinde doğrulandı; yeni hedef ölçekler aynı kontrollerden geçirilir.

`ScreenFitChecks`, bu kuralları müşteri ve hizmet sayfalarında ayrı bir deneme
veritabanıyla kontrol eder. `NavigationChecks` sipariş listesini ve sağ paneli de kapsar.
