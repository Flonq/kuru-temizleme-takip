using System.ComponentModel.DataAnnotations;

namespace KuruTemizlemeTakip.Models;

public enum SiparisDurumu { Alindi = 1, Temizleniyor, Hazir, TeslimEdildi }

public sealed class Siparis
{
    private readonly List<SiparisKalemi> _kalemler = [];

    private Siparis() { }

    public Siparis(int musteriId, DateOnly teslimTarihi, string not, IEnumerable<SiparisKalemi> kalemler)
    {
        AlinmaTarihi = DateOnly.FromDateTime(DateTime.Now);
        Duzenle(musteriId, teslimTarihi, not, kalemler);
    }

    public int Id { get; private set; }
    public int MusteriId { get; private set; }
    public Musteri Musteri { get; private set; } = null!;
    public DateOnly AlinmaTarihi { get; private set; }
    public DateOnly TeslimTarihi { get; private set; }
    public string Not { get; private set; } = string.Empty;
    public SiparisDurumu Durum { get; private set; } = SiparisDurumu.Alindi;
    public IReadOnlyList<SiparisKalemi> Kalemler => _kalemler.AsReadOnly();
    public decimal Toplam => _kalemler.Sum(kalem => kalem.Tutar);
    public string DurumAdi => Durum switch
    {
        SiparisDurumu.Alindi => "Alındı",
        SiparisDurumu.Temizleniyor => "Temizleniyor",
        SiparisDurumu.Hazir => "Hazır",
        SiparisDurumu.TeslimEdildi => "Teslim edildi",
        _ => throw new InvalidOperationException("Bilinmeyen sipariş durumu.")
    };

    public void Duzenle(int musteriId, DateOnly teslimTarihi, string not, IEnumerable<SiparisKalemi> kalemler)
    {
        if (Durum == SiparisDurumu.TeslimEdildi)
            throw new ValidationException("Teslim edilmiş sipariş düzenlenemez.");
        if (musteriId <= 0) throw new ValidationException("Müşteri seçin.");
        if (teslimTarihi < AlinmaTarihi)
            throw new ValidationException("Planlanan teslim tarihi, alım tarihinden önce olamaz.");
        string temizNot = not.Trim();
        if (temizNot.Length > 500) throw new ValidationException("Not en fazla 500 karakter olabilir.");
        var guncelKalemler = kalemler.ToList();
        if (guncelKalemler.Count is 0 or > 100)
            throw new ValidationException("Siparişte 1 ile 100 arasında hizmet satırı olmalıdır.");

        MusteriId = musteriId;
        TeslimTarihi = teslimTarihi;
        Not = temizNot;
        _kalemler.Clear();
        _kalemler.AddRange(guncelKalemler);
    }

    public void SonrakiDurumaGec()
    {
        Durum = Durum switch
        {
            SiparisDurumu.Alindi => SiparisDurumu.Temizleniyor,
            SiparisDurumu.Temizleniyor => SiparisDurumu.Hazir,
            SiparisDurumu.Hazir => SiparisDurumu.TeslimEdildi,
            _ => throw new ValidationException("Sipariş zaten teslim edildi.")
        };
    }
}
