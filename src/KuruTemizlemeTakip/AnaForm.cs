using KuruTemizlemeTakip.Data;
using KuruTemizlemeTakip.Models;
using KuruTemizlemeTakip.Services;
using KuruTemizlemeTakip.UI;
using KuruTemizlemeTakip.Views;

namespace KuruTemizlemeTakip;

public partial class AnaForm : Form
{
    private readonly IMusteriService _musteriService;
    private readonly IHizmetService _hizmetService;
    private readonly ISiparisService _siparisService;
    private MusterilerView? _musterilerView;
    private HizmetlerView? _hizmetlerView;
    private SiparislerView? _siparislerView;
    private Control? _aktifSayfa;

    public AnaForm() : this(new MusteriService(UygulamaDosyalari.VeritabaniYolu),
        new HizmetService(UygulamaDosyalari.VeritabaniYolu)) { }

    public AnaForm(IMusteriService musteriService, IHizmetService hizmetService, ISiparisService? siparisService = null)
    {
        InitializeComponent();
        _musteriService = musteriService;
        _hizmetService = hizmetService;
        _siparisService = siparisService ?? new SiparisService(UygulamaDosyalari.VeritabaniYolu);
        Load += SiparislerButton_Click;
    }

    private void AnaSayfaButton_Click(object? sender, EventArgs e)
    {
        SayfayiGoster(anaYerlesim, anaSayfaMenuButton);
        try
        {
            var sayilar = _siparisService.Listele().CountBy(s => s.Durum).ToDictionary();
            for (int i = 0; i < ozetDegerleri.Length; i++)
                ozetDegerleri[i].Text = sayilar.GetValueOrDefault((SiparisDurumu)(i + 1)).ToString();
        }
        catch (Exception ex)
        {
            UygulamaDosyalari.HatayiKaydet(ex);
            foreach (Label deger in ozetDegerleri) deger.Text = "—";
        }
    }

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

    private void SiparislerButton_Click(object? sender, EventArgs e)
    {
        if (_siparislerView is null)
        {
            _siparislerView = new SiparislerView(_musteriService, _hizmetService, _siparisService,
                new BildirimTaslagiService());
            _siparislerView.Bildirim.DurumDegisti += Bildirim_DurumDegisti;
            _siparislerView.VarsayilanDugmeDegisti += Bildirim_DurumDegisti;
        }
        SayfayiGoster(_siparislerView, siparislerMenuButton);
        _siparislerView.Yenile();
    }

    private void SayfayiGoster(Control sayfa, ClayButton menuDugmesi)
    {
        if (_aktifSayfa == sayfa) return;
        icerikPanel.SuspendLayout();
        try
        {
            _aktifSayfa?.Hide();
            sayfa.Dock = DockStyle.Fill;
            sayfa.Margin = Padding.Empty;
            if (sayfa.Parent != icerikPanel) icerikPanel.Controls.Add(sayfa);
            _aktifSayfa = sayfa;
            icerikPanel.AutoScrollPosition = Point.Empty;
            SayfayiBoyutlandir();
            sayfa.Show();
            sayfa.BringToFront();
            VarsayilanDugmeyiAyarla();
            foreach (var dugme in new[] { anaSayfaMenuButton, musterilerMenuButton, hizmetlerMenuButton, siparislerMenuButton })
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
            SiparislerView siparisler => siparisler.Bildirim,
            _ => null
        };
        IButtonControl? kaydet = _aktifSayfa switch
        {
            MusterilerView musteriler => musteriler.KaydetDugmesi,
            HizmetlerView hizmetler => hizmetler.KaydetDugmesi,
            SiparislerView siparisler => siparisler.KaydetDugmesi,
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
            _aktifSayfa.Size = icerikPanel.ClientSize;
            _aktifSayfa.PerformLayout();
            // Pencere boyutu değişince tablo panelinin satır ölçülerini de yenile.
            foreach (Control icerik in _aktifSayfa.Controls) icerik.PerformLayout(icerik, nameof(Size));
        }
    }
}
