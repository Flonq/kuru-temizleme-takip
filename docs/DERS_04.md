# Ders 4: Hizmetler ve fiyatlar

Bu aşamada müşteri kayıtlarına ek olarak hizmet kataloğu eklendi.
Hizmet adı, parça/kilogram birimi, birim fiyat ve aktiflik durumu saklanır.

## İlk deneme

1. Açık uygulamayı **Shift+F5** ile durdur.
2. Dışarıdan değişiklik bildirimi varsa **Tümünü yeniden yükle** seç.
3. **F5** ile çalıştır ve ana ekranda **Hizmetler ve fiyatlar** düğmesine bas.
4. Aşağıdaki örnek hizmetleri tek tek girip **Hizmeti ekle** düğmesine bas.

| Hizmet adı | Birim | Örnek birim fiyat (TL) |
|---|---|---:|
| Ceket kuru temizleme | Parça | 250,00 |
| Gömlek ütüleme | Parça | 75,50 |
| Çamaşır yıkama | Kilogram | 100,00 |

Bunlar uygulamayı denemek için belirlenmiş örnek fiyatlardır.
Her eklemeden sonra alanlar temizlenir ve yeni hizmet sağdaki listeye gelir.

## Güncelleme ve arama

1. Arama alanına `Gömlek` yaz; ilgili hizmet görünmeli.
2. Kaydı seçip **Seçileni düzenle** düğmesine bas.
3. Fiyatı `80,75` yapıp **Değişiklikleri kaydet** düğmesine bas.
4. Arama temizlenir; güncel fiyat listede görünür.
5. Uygulamayı kapatıp yeniden açınca hizmetler ve fiyatları korunmalı.

Fiyat yazarken `125,50` veya `125.50` kullanılabilir. Binlik ayırıcı kullanma.
Ücret pozitif ve en fazla iki ondalık basamaklı olmalıdır.

## Aktif ve pasif hizmetler

1. Listeden bir hizmeti seçip **Pasife al** düğmesine bas.
2. Durumu **Pasif** olur; kayıt silinmez.
3. **Yalnızca aktif hizmetler** kutusunu işaretleyince pasif hizmet görünmez.
4. Kutunun işaretini kaldır; hizmeti seçip **Aktifleştir** düğmesine bas.

Bir hizmeti pasife almak yerine aynı adı ve aynı birimi tekrar eklemek mümkün değildir.
Aynı hizmetin fiyatını değiştirmek için mevcut kaydı düzenle.
Aynı adın parça ve kilogram birimleriyle ayrı tanımlanmasına izin verilir.

## Kodda ne öğrendik?

- `Hizmet` sınıfı, hizmet bilgisini ve ad/fiyat doğrulamasını kapsüller.
- `HizmetBirimi` bir `enum` örneğidir; geçerli birimler Parça ve Kilogram ile sınırlanır.
- `IHizmetService` ekranın ihtiyaç duyduğu işlemleri tanımlar.
- `HizmetService`, veritabanı kayıtlarını ve çift kayıt kontrolünü yönetir.
- `HizmetlerForm`, giriş alanlarını bu servise bağlar.
- `ClayComboBox`, mevcut tasarıma uygun bir seçim alanıdır.

Para C# tarafında `decimal` ile, SQLite'ta tam sayı kuruş olarak saklanır.
Örneğin `125,50 TL`, veritabanında `12550` olarak tutulur ve ekranda tekrar `125,50` gösterilir.

## Veritabanı güncellemesi

İkinci migration yalnızca `Hizmetler` tablosunu ekler. Eski müşteri tablosu silinmez.
Eski şemada oluşturulmuş bir müşteri kaydının bu güncellemeden sonra korunduğu otomatik testle doğrulandı.

## Sonraki aşama

GitHub hesabı hazır; uzak repo henüz oluşturulmadı. Bir sonraki adımda yerel commit geçmişi
GitHub'a taşınacak. Ardından müşteriye hizmet kalemleri ekleyerek sipariş oluşturmayı geliştireceğiz.
