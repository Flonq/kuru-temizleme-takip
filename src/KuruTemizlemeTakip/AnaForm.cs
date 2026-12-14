using KuruTemizlemeTakip.Data;
using KuruTemizlemeTakip.Models;
using KuruTemizlemeTakip.Services;
using KuruTemizlemeTakip.UI;
using KuruTemizlemeTakip.Views;

namespace KuruTemizlemeTakip;

public partial class AnaForm : Form
{
    private const int WmNcHitTest = 0x0084;
    private const int HtLeft = 10;
    private const int HtRight = 11;
    private const int HtTop = 12;
    private const int HtTopLeft = 13;
    private const int HtTopRight = 14;
    private const int HtBottom = 15;
    private const int HtBottomLeft = 16;
    private const int HtBottomRight = 17;

    private readonly IMusteriService _musteriService;
    private readonly IHizmetService _hizmetService;
    private readonly ISiparisService _siparisService;
    private readonly ToolTip _pencereIpuclari = new();
    private MusterilerView? _musterilerView;
    private HizmetlerView? _hizmetlerView;
    private SiparislerView? _siparislerView;
    private Control? _aktifSayfa;
    private bool _veritabaniHazir;
    private bool _tamEkran;
    private Rectangle _oncekiSinirlar;
    private bool _surukleniyor;
    private Point _suruklemeEkranBaslangici;
    private Point _suruklemePencereKonumu;

    public AnaForm() : this(new MusteriService(UygulamaDosyalari.VeritabaniYolu),
        new HizmetService(UygulamaDosyalari.VeritabaniYolu)) { }

    public AnaForm(IMusteriService musteriService, IHizmetService hizmetService, ISiparisService? siparisService = null)
    {
        InitializeComponent();
        _musteriService = musteriService;
        _hizmetService = hizmetService;
        _siparisService = siparisService ?? new SiparisService(UygulamaDosyalari.VeritabaniYolu);
        _pencereIpuclari.SetToolTip(pencereKucultButton, "Simge durumuna küçült");
        _pencereIpuclari.SetToolTip(tamEkranButton, "Tam ekran (F11)");
        _pencereIpuclari.SetToolTip(pencereKapatButton, "Kapat");
        Disposed += (_, _) => _pencereIpuclari.Dispose();
        Load += AnaForm_Load;
    }

    public bool TamEkran => _tamEkran;

    private void AnaForm_Load(object? sender, EventArgs e)
    {
        if (StartPosition == FormStartPosition.CenterScreen)
        {
            Rectangle calismaAlani = Screen.FromControl(this).WorkingArea;
            int genislik = Math.Min(Width, calismaAlani.Width);
            int yukseklik = Math.Min(Height, calismaAlani.Height);
            SetBounds(
                calismaAlani.Left + (calismaAlani.Width - genislik) / 2,
                calismaAlani.Top + (calismaAlani.Height - yukseklik) / 2,
                genislik,
                yukseklik);
        }
        AnaSayfaButton_Click(sender, e);
    }

    public void TamEkraniDegistir()
    {
        _surukleniyor = false;
        if (!_tamEkran)
        {
            _oncekiSinirlar = Bounds;
            Rectangle ekran = Screen.FromControl(this).Bounds;
            _tamEkran = true;
            Bounds = ekran;
            tamEkranButton.Text = "❐";
            tamEkranButton.AccessibleName = "Pencereye dön";
            _pencereIpuclari.SetToolTip(tamEkranButton, "Pencereye dön (F11)");
        }
        else
        {
            _tamEkran = false;
            if (_oncekiSinirlar.Width > 0 && _oncekiSinirlar.Height > 0)
                Bounds = _oncekiSinirlar;
            tamEkranButton.Text = "□";
            tamEkranButton.AccessibleName = "Tam ekran";
            _pencereIpuclari.SetToolTip(tamEkranButton, "Tam ekran (F11)");
        }
        SayfayiBoyutlandir();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.F11)
        {
            TamEkraniDegistir();
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    protected override void WndProc(ref Message m)
    {
        base.WndProc(ref m);
        if (m.Msg != WmNcHitTest || _tamEkran || WindowState != FormWindowState.Normal) return;
        Point nokta = PointToClient(new Point((short)(m.LParam.ToInt64() & 0xFFFF), (short)((m.LParam.ToInt64() >> 16) & 0xFFFF)));
        const int kenar = 6;
        bool sol = nokta.X < kenar;
        bool sag = nokta.X >= ClientSize.Width - kenar;
        bool ust = nokta.Y < kenar;
        bool alt = nokta.Y >= ClientSize.Height - kenar;
        if (ust && sol) m.Result = HtTopLeft;
        else if (ust && sag) m.Result = HtTopRight;
        else if (alt && sol) m.Result = HtBottomLeft;
        else if (alt && sag) m.Result = HtBottomRight;
        else if (sol) m.Result = HtLeft;
        else if (sag) m.Result = HtRight;
        else if (ust) m.Result = HtTop;
        else if (alt) m.Result = HtBottom;
    }

    private void SuruklemeBagla(Control kontrol)
    {
        kontrol.MouseDown += (s, e) =>
        {
            if (e.Button != MouseButtons.Left || _tamEkran) return;
            _surukleniyor = true;
            _suruklemeEkranBaslangici = ((Control)s!).PointToScreen(e.Location);
            _suruklemePencereKonumu = Location;
        };
        kontrol.MouseMove += (s, e) =>
        {
            if (!_surukleniyor || _tamEkran) return;
            Point ekran = ((Control)s!).PointToScreen(e.Location);
            Location = new Point(
                _suruklemePencereKonumu.X + (ekran.X - _suruklemeEkranBaslangici.X),
                _suruklemePencereKonumu.Y + (ekran.Y - _suruklemeEkranBaslangici.Y));
        };
        kontrol.MouseUp += (_, _) => _surukleniyor = false;
        kontrol.DoubleClick += (_, _) => TamEkraniDegistir();
    }

    private void AnaSayfaButton_Click(object? sender, EventArgs e)
    {
        SayfayiGoster(anaYerlesim, anaSayfaMenuButton);
        OzetSayilariniGuncelle();
    }

    private void OzetSayilariniGuncelle()
    {
        try
        {
            if (!_veritabaniHazir)
            {
                _musteriService.VeritabaniniHazirla();
                _veritabaniHazir = true;
            }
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

    private void AnaYeniSiparisButton_Click(object? sender, EventArgs e)
    {
        SiparislerButton_Click(sender, e);
        _siparislerView?.YeniSiparisiAc();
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
            foreach (var dugme in new[] { anaSayfaMenuButton, siparislerMenuButton, musterilerMenuButton, hizmetlerMenuButton })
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
