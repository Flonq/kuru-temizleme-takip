using System.ComponentModel.DataAnnotations;
using System.Globalization;
using KuruTemizlemeTakip.Data;
using KuruTemizlemeTakip.Models;
using KuruTemizlemeTakip.Services;

namespace KuruTemizlemeTakip.Views;

public partial class HizmetlerView : UserControl
{
    private readonly IHizmetService _service;
    private int? _duzenlenenId;
    private bool _hazir;
    private sealed record BirimSecenegi(HizmetBirimi Deger, string Ad)
    {
        public override string ToString() => Ad;
    }

    public HizmetlerView() : this(new HizmetService(UygulamaDosyalari.VeritabaniYolu)) { }

    public HizmetlerView(IHizmetService service)
    {
        InitializeComponent();
        _service = service;
        hizmetlerGrid.SiraSutununuAyarla(siraColumn);
        bildirim.DurumDegisti += (_, _) => durumLabel.Visible = !bildirim.Acik;
        birimComboBox.Items.AddRange([new BirimSecenegi(HizmetBirimi.Parca, "Parça"),
            new BirimSecenegi(HizmetBirimi.Kilogram, "Kilogram")]);
        birimComboBox.SelectedIndex = 0;
        fiyatColumn.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("tr-TR");
    }

    public IButtonControl KaydetDugmesi => kaydetButton;

    public UI.ClayNotice Bildirim => bildirim;

    private void HizmetlerView_Load(object? sender, EventArgs e)
    {
        if (_hazir) return;
        IslemYap(() =>
        {
            _service.VeritabaniniHazirla();
            ListeyiYenile();
            _hazir = true;
        });
        kaydetButton.Enabled = yeniButton.Enabled = aramaTextBox.Enabled = sadeceAktiflerCheckBox.Enabled = _hazir;
        adTextBox.Focus();
    }

    private void ListeyiYenile()
    {
        var hizmetler = _service.Listele(aramaTextBox.Text, sadeceAktiflerCheckBox.Checked);
        hizmetlerGrid.EmptyText = "Hizmet bulunamadı.\nYeni hizmet ekleyebilir veya aramanızı değiştirebilirsiniz.";
        hizmetlerGrid.DataSource = hizmetler;
        hizmetlerGrid.ClearSelection();
        durumLabel.Text = $"{hizmetler.Count} hizmet listeleniyor.";
    }

    private void FiltreDegisti(object? sender, EventArgs e) { if (_hazir) IslemYap(ListeyiYenile); }

    private void KaydetButton_Click(object? sender, EventArgs e)
    {
        IslemYap(() =>
        {
            if (birimComboBox.SelectedItem is not BirimSecenegi secim)
                throw new ValidationException("Hizmet birimini seçin.");
            if (!decimal.TryParse(fiyatTextBox.Text.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out decimal fiyat))
                throw new ValidationException("Fiyatı binlik ayırıcı kullanmadan yazın. Örnek: 150,00.");

            bool guncelleme = _duzenlenenId.HasValue;
            _service.Kaydet(_duzenlenenId, adTextBox.Text, secim.Deger, fiyat);
            aramaTextBox.Clear();
            ListeyiYenile();
            FormuTemizle();
            durumLabel.Text += guncelleme ? " Hizmet güncellendi." : " Hizmet eklendi.";
        });
    }

    private void FormuTemizle()
    {
        _duzenlenenId = null;
        editorCard.Text = "Yeni hizmet";
        kaydetButton.Text = "Hizmeti ekle";
        adTextBox.Clear();
        fiyatTextBox.Clear();
        birimComboBox.SelectedIndex = 0;
        hizmetlerGrid.ClearSelection();
        adTextBox.Focus();
    }

    private void YeniButton_Click(object? sender, EventArgs e) => FormuTemizle();

    private Hizmet? SeciliHizmet => hizmetlerGrid.SelectedRows.Count > 0
        ? hizmetlerGrid.SelectedRows[0].DataBoundItem as Hizmet : null;

    private void SecimDegisti(object? sender, EventArgs e)
    {
        duzenleButton.Enabled = aktiflikButton.Enabled = SeciliHizmet is not null;
        aktiflikButton.Text = SeciliHizmet?.AktifMi == false ? "Aktifleştir" : "Pasife al";
    }

    private void DuzenleButton_Click(object? sender, EventArgs e) => SecileniDuzenle();

    private void Grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) SecileniDuzenle();
    }

    private void SecileniDuzenle()
    {
        if (SeciliHizmet is not { } hizmet) return;
        _duzenlenenId = hizmet.Id;
        editorCard.Text = "Hizmeti düzenle";
        kaydetButton.Text = "Değişiklikleri kaydet";
        adTextBox.Text = hizmet.Ad;
        birimComboBox.SelectedIndex = hizmet.Birim == HizmetBirimi.Parca ? 0 : 1;
        fiyatTextBox.Text = hizmet.BirimFiyat.ToString("F2", CultureInfo.GetCultureInfo("tr-TR"));
        adTextBox.Focus();
    }

    private void AktiflikButton_Click(object? sender, EventArgs e)
    {
        if (SeciliHizmet is not { } hizmet) return;
        IslemYap(() =>
        {
            bool aktif = !hizmet.AktifMi;
            _service.AktifligiDegistir(hizmet.Id, aktif);
            ListeyiYenile();
            if (_duzenlenenId == hizmet.Id) FormuTemizle();
            durumLabel.Text += aktif ? " Hizmet aktifleştirildi." : " Hizmet pasife alındı.";
        });
    }

    private void IslemYap(Action islem)
    {
        try { UseWaitCursor = true; bildirim.Kapat(); islem(); }
        catch (ValidationException ex)
        {
            bildirim.Goster("Bilgileri kontrol edin", ex.Message);
        }
        catch (Exception ex)
        {
            UygulamaDosyalari.HatayiKaydet(ex);
            durumLabel.Text = "İşlem tamamlanamadı.";
            bildirim.Goster("İşlem tamamlanamadı", "Hizmet işlemini tekrar deneyin. Sorun sürerse uygulamayı yeniden açın.", hata: true);
        }
        finally { UseWaitCursor = false; }
    }
}
