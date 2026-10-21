using KuruTemizlemeTakip.Models;

namespace KuruTemizlemeTakip.Services;

public interface IHizmetService
{
    void VeritabaniniHazirla();
    List<Hizmet> Listele(string arama = "", bool sadeceAktifler = false);
    void Kaydet(int? id, string ad, HizmetBirimi birim, decimal birimFiyat);
    void AktifligiDegistir(int id, bool aktifMi);
}
