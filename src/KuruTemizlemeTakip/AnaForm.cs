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
        => SayfayiGoster(anaYerlesim, anaSayfaMenuButton, denemeButton);

    private void MusterilerButton_Click(object? sender, EventArgs e)
    {
        _musterilerView ??= new MusterilerView(_musteriService);
        SayfayiGoster(_musterilerView, musterilerMenuButton, _musterilerView.KaydetDugmesi);
    }

    private void HizmetlerButton_Click(object? sender, EventArgs e)
    {
        _hizmetlerView ??= new HizmetlerView(_hizmetService);
        SayfayiGoster(_hizmetlerView, hizmetlerMenuButton, _hizmetlerView.KaydetDugmesi);
    }

    private void SayfayiGoster(Control sayfa, ClayButton menuDugmesi, IButtonControl varsayilanDugme)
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
            AcceptButton = varsayilanDugme;
            foreach (var dugme in new[] { anaSayfaMenuButton, musterilerMenuButton, hizmetlerMenuButton })
                dugme.Tone = dugme == menuDugmesi ? ClayButtonTone.Primary : ClayButtonTone.Neutral;
        }
        finally { icerikPanel.ResumeLayout(true); }
        sayfa.SelectNextControl(null, true, true, true, false);
    }

    private void IcerikPanel_Resize(object? sender, EventArgs e) => SayfayiBoyutlandir();

    private void SayfayiBoyutlandir()
    {
        if (_aktifSayfa is not null)
            _aktifSayfa.Height = Math.Max(icerikPanel.ClientSize.Height, _aktifSayfa.MinimumSize.Height);
    }
}
