using System.ComponentModel.DataAnnotations;
using KuruTemizlemeTakip.Data;
using KuruTemizlemeTakip.Models;
using KuruTemizlemeTakip.Services;

namespace KuruTemizlemeTakip.Views;

public partial class MusterilerView : UserControl
{
    private readonly IMusteriService _service;
    private int? _duzenlenenId;
    private bool _hazir;

    public MusterilerView() : this(new MusteriService(UygulamaDosyalari.VeritabaniYolu)) { }

    public MusterilerView(IMusteriService service)
    {
        InitializeComponent();
        _service = service;
        musterilerGrid.SiraSutununuAyarla(siraColumn);
        bildirim.DurumDegisti += (_, _) => durumLabel.Visible = !bildirim.Acik;
    }

    public IButtonControl KaydetDugmesi => kaydetButton;

    public UI.ClayNotice Bildirim => bildirim;

    private void MusterilerView_Load(object? sender, EventArgs e)
    {
        if (_hazir) return;
        IslemYap(() =>
        {
            _service.VeritabaniniHazirla();
            ListeyiYenile();
            _hazir = true;
        });
        kaydetButton.Enabled = yeniButton.Enabled = aramaTextBox.Enabled = _hazir;
        adSoyadTextBox.Focus();
    }

    private void ListeyiYenile()
    {
        var musteriler = _service.Listele(aramaTextBox.Text);
        musterilerGrid.EmptyText = string.IsNullOrWhiteSpace(aramaTextBox.Text)
            ? "Henüz müşteri yok.\nİlk kaydı sağdaki formdan ekleyin."
            : "Aramanızla eşleşen müşteri bulunamadı.\nFarklı bir ad veya telefon deneyin.";
        musterilerGrid.DataSource = musteriler;
        musterilerGrid.ClearSelection();
        durumLabel.Text = $"{musteriler.Count} müşteri listeleniyor.";
    }

    private void AramaTextBox_TextChanged(object? sender, EventArgs e)
    {
        if (_hazir) IslemYap(ListeyiYenile);
    }

    private void KaydetButton_Click(object? sender, EventArgs e)
    {
        IslemYap(() =>
        {
            bool guncelleme = _duzenlenenId.HasValue;
            _service.Kaydet(_duzenlenenId, adSoyadTextBox.Text, telefonTextBox.Text, aciklamaTextBox.Text);
            aramaTextBox.Clear();
            ListeyiYenile();
            FormuTemizle();
            durumLabel.Text += guncelleme ? " Müşteri güncellendi." : " Müşteri eklendi.";
        });
    }

    private void YeniButton_Click(object? sender, EventArgs e) => FormuTemizle();

    private void FormuTemizle()
    {
        _duzenlenenId = null;
        editorGroup.Text = "Yeni müşteri";
        kaydetButton.Text = "Müşteriyi ekle";
        adSoyadTextBox.Clear();
        telefonTextBox.Clear();
        aciklamaTextBox.Clear();
        musterilerGrid.ClearSelection();
        adSoyadTextBox.Focus();
    }

    private Musteri? SeciliMusteri => musterilerGrid.SelectedRows.Count > 0
        ? musterilerGrid.SelectedRows[0].DataBoundItem as Musteri : null;

    private void SecimDegisti(object? sender, EventArgs e)
    {
        duzenleButton.Enabled = silButton.Enabled = SeciliMusteri is not null;
    }

    private void DuzenleButton_Click(object? sender, EventArgs e) => SecileniDuzenle();

    private void Grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) SecileniDuzenle();
    }

    private void SecileniDuzenle()
    {
        if (SeciliMusteri is not { } musteri) return;
        _duzenlenenId = musteri.Id;
        editorGroup.Text = "Müşteriyi düzenle";
        kaydetButton.Text = "Değişiklikleri kaydet";
        adSoyadTextBox.Text = musteri.AdSoyad;
        telefonTextBox.Text = musteri.Telefon;
        aciklamaTextBox.Text = musteri.Aciklama;
        adSoyadTextBox.Focus();
    }

    private void SilButton_Click(object? sender, EventArgs e)
    {
        if (SeciliMusteri is not { } musteri) return;
        bildirim.OnayIste("Müşteriyi sil", $"{musteri.AdSoyad} adlı müşteri silinsin mi? Bu işlem geri alınamaz.",
            () => IslemYap(() =>
        {
            _service.Sil(musteri.Id);
            ListeyiYenile();
            if (_duzenlenenId == musteri.Id) FormuTemizle();
            durumLabel.Text += " Müşteri silindi.";
        }));
    }

    private void IslemYap(Action islem)
    {
        try
        {
            UseWaitCursor = true;
            bildirim.Kapat();
            islem();
        }
        catch (ValidationException ex)
        {
            bildirim.Goster("Bilgileri kontrol edin", ex.Message);
        }
        catch (Exception ex)
        {
            UygulamaDosyalari.HatayiKaydet(ex);
            durumLabel.Text = "İşlem tamamlanamadı.";
            bildirim.Goster("İşlem tamamlanamadı", "Müşteri işlemini tekrar deneyin. Sorun sürerse uygulamayı yeniden açın.", hata: true);
        }
        finally { UseWaitCursor = false; }
    }
}
