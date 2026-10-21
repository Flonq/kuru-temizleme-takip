using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;

namespace KuruTemizlemeTakip.Models;

public enum HizmetBirimi { Parca = 1, Kilogram = 2 }

public sealed class Hizmet
{
    public int Id { get; private set; }
    public string Ad { get; private set; } = string.Empty;
    public string NormalizeAd { get; private set; } = string.Empty;
    public HizmetBirimi Birim { get; private set; }
    public decimal BirimFiyat { get; private set; }
    public bool AktifMi { get; private set; } = true;
    public string BirimAdi => Birim == HizmetBirimi.Parca ? "Parça" : "Kilogram";
    public string DurumAdi => AktifMi ? "Aktif" : "Pasif";

    private Hizmet() { }

    public Hizmet(string ad, HizmetBirimi birim, decimal birimFiyat) => BilgileriGuncelle(ad, birim, birimFiyat);

    public void BilgileriGuncelle(string ad, HizmetBirimi birim, decimal birimFiyat)
    {
        string duzenliAd = string.Join(" ", (ad ?? string.Empty)
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)).Normalize(NormalizationForm.FormC);
        if (duzenliAd.Length < 2 || duzenliAd.Length > 100)
            throw new ValidationException("Hizmet adı 2 ile 100 karakter arasında olmalıdır.");
        if (!Enum.IsDefined(birim)) throw new ValidationException("Hizmet birimini seçin.");
        if (birimFiyat <= 0 || birimFiyat > 999999.99m)
            throw new ValidationException("Birim fiyat 0,01 ile 999.999,99 TL arasında olmalıdır.");
        if (decimal.Round(birimFiyat, 2) != birimFiyat)
            throw new ValidationException("Birim fiyat en fazla iki ondalık basamak içerebilir.");

        Ad = duzenliAd;
        NormalizeAd = duzenliAd.ToUpper(CultureInfo.GetCultureInfo("tr-TR"));
        Birim = birim;
        BirimFiyat = birimFiyat;
    }

    public void AktifligiDegistir(bool aktifMi) => AktifMi = aktifMi;
}
