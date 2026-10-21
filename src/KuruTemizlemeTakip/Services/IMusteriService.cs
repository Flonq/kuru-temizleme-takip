using KuruTemizlemeTakip.Models;

namespace KuruTemizlemeTakip.Services;

public interface IMusteriService
{
    void VeritabaniniHazirla();
    List<Musteri> Listele(string arama = "");
    void Kaydet(int? id, string adSoyad, string telefon, string aciklama);
    void Sil(int id);
}
