using System.ComponentModel.DataAnnotations;

namespace KuruTemizlemeTakip.Models;

public sealed class Musteri
{
    public int Id { get; private set; }
    public string AdSoyad { get; private set; } = string.Empty;
    public string Telefon { get; private set; } = string.Empty;
    public string Aciklama { get; private set; } = string.Empty;

    // Entity Framework kayıtları okurken bu kurucuyu kullanır.
    private Musteri() { }

    public Musteri(string adSoyad, string telefon, string? aciklama = null)
    {
        BilgileriGuncelle(adSoyad, telefon, aciklama);
    }

    public void BilgileriGuncelle(string adSoyad, string telefon, string? aciklama)
    {
        string ad = string.Join(" ", (adSoyad ?? string.Empty)
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        string numara = TelefonuDuzenle(telefon);
        string not = (aciklama ?? string.Empty).Trim();

        if (ad.Length < 2 || ad.Length > 100)
            throw new ValidationException("Ad soyad 2 ile 100 karakter arasında olmalıdır.");
        if (not.Length > 500)
            throw new ValidationException("Açıklama en fazla 500 karakter olabilir.");

        AdSoyad = ad;
        Telefon = numara;
        Aciklama = not;
    }

    public static string TelefonuDuzenle(string? telefon)
    {
        string giris = (telefon ?? string.Empty).Trim();
        if (giris.Any(c => !char.IsAsciiDigit(c) && c is not (' ' or '(' or ')' or '-' or '+'))
            || giris.Count(c => c == '+') > 1 || (giris.Contains('+') && !giris.StartsWith('+')))
            throw new ValidationException("Telefon numarasına yalnızca rakam ve telefon ayraçları yazın.");

        string rakamlar = new(giris.Where(char.IsAsciiDigit).ToArray());
        if (giris.StartsWith('+') && (rakamlar.Length != 12 || !rakamlar.StartsWith("90")))
            throw new ValidationException("Uluslararası biçimde +90 ile başlayıp 10 rakam yazın.");
        if (rakamlar.Length == 12 && rakamlar.StartsWith("90"))
            rakamlar = "0" + rakamlar[2..];
        else if (rakamlar.Length == 10)
            rakamlar = "0" + rakamlar;

        if (rakamlar.Length != 11 || !rakamlar.StartsWith('0') || rakamlar[1] == '0')
            throw new ValidationException("Geçerli bir Türkiye telefon numarası yazın. Örnek: 0532 123 45 67.");
        if (rakamlar.AsSpan(1).IndexOfAnyExcept(rakamlar[1]) < 0)
            throw new ValidationException("Alan kodu dahil 10 rakamın tamamı aynı olamaz.");

        return rakamlar;
    }
}
