# Ders 5: GitHub ve commit geçmişi

Repo: https://github.com/Flonq/kuru-temizleme-takip

Repo başlangıçta **Private** olarak oluşturuldu. Bu nedenle sayfayı kendi hesabınla
giriş yaparak görüntüleyebilirsin. Teslimden önce hocanın GitHub hesabına erişim verilmesi
veya dersin istediği görünürlüğün ayarlanması gerekecek.

## İki temel kavram

**Git**, bilgisayardaki dosyaların sürüm geçmişini tutar. Her anlamlı geliştirme
`commit` olarak kaydedilir. Projemizde ilk pencere, müşteri kayıtları, tasarım,
tasarım düzeltmesi ve hizmet yönetimi ayrı commit'lerdir.

**GitHub**, bu Git deposunun çevrimiçi kopyasını barındırır. `Push`, yerel commit'leri
GitHub'a gönderir. Kaynak kodları web sayfasından tek tek yüklemek yerine bu yöntem kullanılır;
böylece geliştirme geçmişi korunur.

`main`, şu an çalıştığımız dalın adıdır. `origin`, GitHub reposuna verdiğimiz kısa addır.

## GitHub'da kontrol

1. Repo bağlantısını aç.
2. **Code** sekmesinde `src`, `tests`, `docs`, çözüm dosyası ve README görünmeli.
3. Commit bağlantısından geliştirme geçmişini incele.
4. README'deki çalıştırma ve test yönergelerine göz at.

Müşteri veritabanı, Visual Studio kullanıcı ayarları, `bin` ve `obj` klasörleri
`.gitignore` sayesinde kaynak kodlara eklenmez. GitHub kaynak kodun ve sürüm geçmişinin
kopyasıdır; uygulamadaki müşteri kayıtlarının yedeği değildir.

## Sonraki geliştirmeleri gönderme

Bu işlemleri Visual Studio üzerinden yapabilirsin:

1. **Görünüm > Git Değişiklikleri** penceresini aç.
2. Değişen dosyaları incele.
3. Yapılan işi anlatan kısa bir commit mesajı yaz.
4. Değişiklikleri commit et, ardından **Gönder / Push** işlemini kullan.

Commit için örnek mesaj: `Siparişe hizmet kalemi eklemeyi uygula`.
Mesaj, gerçekten tamamlanan değişikliği anlatmalı.

## Sonraki aşama

Müşteri ve hizmet kataloglarını kullanarak sipariş oluşturacağız. Siparişin içinde
birden fazla hizmet kalemi, miktar, kayıt anındaki birim fiyat ve teslim tarihi olacak.
