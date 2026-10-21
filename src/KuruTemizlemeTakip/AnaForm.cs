using KuruTemizlemeTakip.Data;
using KuruTemizlemeTakip.Services;
using KuruTemizlemeTakip.UI;
using KuruTemizlemeTakip.Views;

namespace KuruTemizlemeTakip;

public partial class AnaForm : Form
{
    private readonly IMusteriService _musteriService;
    private readonly IHizmetService _hizmetService;
    private MusterilerView? _musterilerView;
    private HizmetlerView? _hizmetlerView;
    private Control? _aktifSayfa;

    public AnaForm() : this(new MusteriService(UygulamaDosyalari.VeritabaniYolu),
        new HizmetService(UygulamaDosyalari.VeritabaniYolu)) { }

    public AnaForm(IMusteriService musteriService, IHizmetService hizmetService)
    {
        InitializeComponent();
        _musteriService = musteriService;
        _hizmetService = hizmetService;
        AnaSayfaButton_Click(this, EventArgs.Empty);
    }

    private void AnaSayfaButton_Click(object? sender, EventArgs e)
        => SayfayiGoster(anaYerlesim, anaSayfaMenuButton);

    private void MusterilerButton_Click(object? sender, EventArgs e)
    {
        if (_musterilerView is null)
        {
            _musterilerView = new MusterilerView(_musteriService);
            _musterilerView.Bildirim.DurumDegisti += Bildirim_DurumDegisti;
        }
        SayfayiGoster(_musterilerView, musterilerMenuButton);
    }

    private void HizmetlerButton_Click(object? sender, EventArgs e)
    {
        if (_hizmetlerView is null)
        {
            _hizmetlerView = new HizmetlerView(_hizmetService);
            _hizmetlerView.Bildirim.DurumDegisti += Bildirim_DurumDegisti;
        }
        SayfayiGoster(_hizmetlerView, hizmetlerMenuButton);
    }

    private void SayfayiGoster(Control sayfa, ClayButton menuDugmesi)
    {
        if (_aktifSayfa == sayfa) return;
        icerikPanel.SuspendLayout();
        try
        {
            _aktifSayfa?.Hide();
            sayfa.Dock = DockStyle.Top;
            sayfa.Margin = Padding.Empty;
            if (sayfa.Parent != icerikPanel) icerikPanel.Controls.Add(sayfa);
            _aktifSayfa = sayfa;
            icerikPanel.AutoScrollPosition = Point.Empty;
            SayfayiBoyutlandir();
            sayfa.Show();
            sayfa.BringToFront();
            VarsayilanDugmeyiAyarla();
            foreach (var dugme in new[] { anaSayfaMenuButton, musterilerMenuButton, hizmetlerMenuButton })
                dugme.Tone = dugme == menuDugmesi ? ClayButtonTone.Primary : ClayButtonTone.Neutral;
        }
        finally { icerikPanel.ResumeLayout(true); }
        sayfa.SelectNextControl(null, true, true, true, false);
    }

    private void Bildirim_DurumDegisti(object? sender, EventArgs e)
    {
        SayfayiBoyutlandir();
        VarsayilanDugmeyiAyarla();
    }

    private void VarsayilanDugmeyiAyarla()
    {
        var bildirim = _aktifSayfa switch
        {
            MusterilerView musteriler => musteriler.Bildirim,
            HizmetlerView hizmetler => hizmetler.Bildirim,
            _ => null
        };
        IButtonControl? kaydet = _aktifSayfa switch
        {
            MusterilerView musteriler => musteriler.KaydetDugmesi,
            HizmetlerView hizmetler => hizmetler.KaydetDugmesi,
            _ => null
        };
        AcceptButton = bildirim?.Visible == true ? bildirim.VarsayilanDugme : kaydet;
        CancelButton = bildirim?.Visible == true ? bildirim.VarsayilanDugme : null;
        if (CancelButton is Button kapatDugmesi) kapatDugmesi.DialogResult = DialogResult.None;
    }

    private void IcerikPanel_Resize(object? sender, EventArgs e) => SayfayiBoyutlandir();

    private void SayfayiBoyutlandir()
    {
        if (_aktifSayfa is not null)
        {
            _aktifSayfa.Height = Math.Max(icerikPanel.ClientSize.Height, _aktifSayfa.MinimumSize.Height);
            _aktifSayfa.PerformLayout();
            // Bildirim yüksekliği değişince tablo panelinin önbellekteki satır ölçülerini de yenile.
            foreach (Control icerik in _aktifSayfa.Controls) icerik.PerformLayout(icerik, nameof(Size));
        }
    }
}
