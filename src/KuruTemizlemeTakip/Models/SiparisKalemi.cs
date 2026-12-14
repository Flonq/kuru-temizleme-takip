using System.ComponentModel.DataAnnotations;

namespace KuruTemizlemeTakip.Models;

public sealed class SiparisKalemi
{
    private SiparisKalemi() { }

    public SiparisKalemi(Hizmet hizmet, decimal miktar)
    {
        if (!hizmet.AktifMi) throw new ValidationException("Pasif hizmet siparişe eklenemez.");
        HizmetId = hizmet.Id;
        HizmetAdi = hizmet.Ad;
        Birim = hizmet.Birim;
        BirimFiyat = hizmet.BirimFiyat;
        MiktariDegistir(miktar);
    }

    public int Id { get; private set; }
    public int SiparisId { get; private set; }
    public int HizmetId { get; private set; }
    public string HizmetAdi { get; private set; } = string.Empty;
    public HizmetBirimi Birim { get; private set; }
    public decimal BirimFiyat { get; private set; }
    public decimal Miktar { get; private set; }
    public decimal Tutar => decimal.Round(BirimFiyat * Miktar, 2, MidpointRounding.AwayFromZero);

    internal void MiktariDegistir(decimal miktar)
    {
        MiktariDogrula(Birim, miktar);
        Miktar = miktar;
    }

    internal static void MiktariDogrula(HizmetBirimi birim, decimal miktar)
    {
        if (miktar <= 0 || miktar > 9999 || decimal.Round(miktar, 3) != miktar)
            throw new ValidationException("Miktar 0,001 ile 9.999 arasında ve en fazla üç ondalık basamaklı olmalıdır.");
        if (birim == HizmetBirimi.Parca && decimal.Truncate(miktar) != miktar)
            throw new ValidationException("Parça miktarı tam sayı olmalıdır.");
    }
}
