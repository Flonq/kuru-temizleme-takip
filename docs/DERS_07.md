# Ders 7: Ortak kontroller ve sayfa içi bildirimler

Ana sayfadaki iki içerik düğmesi kaldırıldı. Sayfalara üst menüden geçilir.
Başlık, açıklama ve askı çizimi boşalan alana göre yeniden yerleştirildi.

## Yeni görünümü deneme

1. Eski uygulamayı **Shift+F5** ile durdur. Değişiklik bildirimi gelirse yeniden yükle.
2. **F5** ile aç. Ana sayfada yalnızca üst menüdeki gezinme düğmeleri bulunmalı.
3. Menü düğmeleri, müşteri tablosu ve aktif hizmet filtresine tıkla.
   Noktalı çerçeveler görünmemeli. Tab ile dolaşırken düğmelerde yumuşak bir lila sınır görülür.
4. Hizmetlerde fiyatlandırma birimini aç. Parça ve Kilogram, pastel renkli ve yuvarlatılmış
   bir listede görünür. Ok tuşları, Enter ve Escape ile de kullanabilirsin.
5. Boş veya hatalı fiyatla kaydetmeyi dene. Açıklama, sayfanın içindeki bir bildirim kartında görünmeli.
   **Anladım**, Enter veya Escape kartı kapatır; uygulama açık kalır ve giriş taslağı korunur.
6. Bir deneme müşterisini seçip silmeyi dene. Onay sayfanın içinde açılır.
   Enter ve Escape varsayılan olarak vazgeçer. Silmek için **Evet, sil** düğmesini açıkça seçmelisin.
7. Pencereyi küçültüp aynı adımları dene. Bildirim açıkken de girişler üst üste binmemeli;
   tüm alanlara ve eylemlere sayfayı kaydırmadan ulaşabilmelisin.

Silme denemesinde yalnızca deneme kaydını kullan.

## Ortak bileşenler

- `ClayButton`: noktalı odak dikdörtgeni yerine yuvarlatılmış, düz renkli klavye odağı.
- `ClayDataGridView`: seçili satırı pastel renkle belirtir; hücre içindeki noktalı çerçeveyi çizmez.
- `ClayCheckBox`: aktif hizmet filtresinin ortak görsel dile uygun çizimi.
- `ClayComboBox`: alanı ve seçenekleri uygulama içinde çizer; klasik açılır Windows listesi kullanmaz.
  Dışarı tıklama, Escape, sayfa değişimi ve pencerenin kapanması seçenek listesini kapatır.
- `ClayNotice`: doğrulama, işlem hataları ve silme onayı için aynı sayfa içinde gösterilen kart.
  Bildirim, açıklama satırının yerini kullanır. Sayfanın yüksekliğini değiştirmez.

114 otomatik kontrol geçti. Yeni kontroller ayrı deneme veritabanıyla çalışır;
gerçek müşteri veritabanını değiştirmez.
