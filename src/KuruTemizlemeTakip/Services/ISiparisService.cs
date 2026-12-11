using KuruTemizlemeTakip.Models;

namespace KuruTemizlemeTakip.Services;

public sealed record SiparisKalemiGirdisi(int HizmetId, decimal Miktar, int? KalemId = null);

public interface ISiparisService
{
    List<Siparis> Listele();
    int Kaydet(int? id, int musteriId, DateOnly teslimTarihi, string not,
        IReadOnlyList<SiparisKalemiGirdisi> kalemler);
    void SonrakiDurumaGec(int id, SiparisDurumu beklenenDurum);
    void Sil(int id);
}
