using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using KuruTemizlemeTakip.Data;
using KuruTemizlemeTakip.Models;
using KuruTemizlemeTakip.Services;
using KuruTemizlemeTakip.UI;

namespace KuruTemizlemeTakip.Views;

internal sealed class SiparislerView : UserControl
{
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");
    private static readonly Font DugmeFontu = new("Segoe UI", 9F, FontStyle.Bold);
    private static readonly Font FiltreFontu = new("Segoe UI", 8.5F, FontStyle.Bold);
    private static readonly Font BaslikKucukFontu = new("Segoe UI", 13F, FontStyle.Bold);
    private static readonly Font ToplamFontu = new("Segoe UI", 13.5F, FontStyle.Bold);
    private static readonly string[] DurumFiltreleri = ["Tümü", "Alındı", "Temizleniyor", "Hazır", "Teslim edildi"];

    private readonly IMusteriService _musteriler;
    private readonly IHizmetService _hizmetler;
    private readonly ISiparisService _siparisler;
    private readonly IBildirimTaslagiService _taslaklar;
    private readonly SiparisTablosu _tablo = new() { Dock = DockStyle.Fill, Name = "siparisTablosu", TabIndex = 3 };
    private readonly ComboBox _musteri = SecimAlani("Müşteri");
    private readonly ComboBox _hizmet = SecimAlani("Hizmet");
    private readonly ClayButton[] _durumDugmeleri = new ClayButton[DurumFiltreleri.Length];
    private readonly ClayTextBox _arama = new()
    {
        Name = "siparisArama",
        Dock = DockStyle.Fill,
        AccessibleName = "Sipariş numarası veya müşteri adı",
        PlaceholderText = "Örn: #0005 veya Ayşe Yılmaz",
        Margin = Padding.Empty,
        TabIndex = 0
    };
    private readonly Label _seciliHizmetBilgi = new()
    {
        Name = "seciliHizmetBilgiLabel",
        Dock = DockStyle.Fill,
        ForeColor = ClayTheme.Muted,
        Font = FiltreFontu,
        AutoEllipsis = true,
        TextAlign = ContentAlignment.MiddleLeft,
        Margin = new Padding(2, 0, 0, 2)
    };
    private readonly DateTimePicker _teslim = new()
    {
        Dock = DockStyle.Fill,
        Format = DateTimePickerFormat.Short,
        AccessibleName = "Planlanan teslim"
    };
    private readonly MiktarKutusu _miktar = new()
    {
        Dock = DockStyle.Fill,
        DecimalPlaces = 0,
        Minimum = 1m,
        Maximum = 9999m,
        Increment = 1m,
        Value = 1m,
        BorderStyle = BorderStyle.None,
        AccessibleName = "Miktar"
    };
    private readonly TextBox _not = new()
    {
        Dock = DockStyle.Fill,
        MaxLength = 500,
        BorderStyle = BorderStyle.None,
        AccessibleName = "Sipariş notu"
    };
    private readonly ListBox _kalemListesi = new()
    {
        Dock = DockStyle.Fill,
        AccessibleName = "Sipariş kalemleri",
        IntegralHeight = false,
        BorderStyle = BorderStyle.None
    };
    private readonly Label _toplam = new()
    {
        AutoSize = true,
        ForeColor = ClayTheme.Ink,
        Font = DugmeFontu,
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft
    };
    private readonly Label _bilgi = new()
    {
        Dock = DockStyle.Fill,
        ForeColor = ClayTheme.Muted,
        Font = new Font("Segoe UI", 9F),
        TextAlign = ContentAlignment.MiddleLeft,
        Margin = new Padding(0, 0, 0, 2)
    };
    private readonly ClayCard _editor = YanKart("siparisFormu", "Yeni sipariş");
    private readonly ClayCard _detay = new()
    {
        Name = "siparisDetayi",
        Text = string.Empty,
        Dock = DockStyle.Top,
        Padding = new Padding(16, 14, 16, 14),
        Visible = false
    };
    private readonly ClayCard _taslakPaneli = YanKart("mesajTaslagi", "Mesaj taslağı");
    private readonly TableLayoutPanel _govde = new()
    {
        Dock = DockStyle.Fill,
        ColumnCount = 2,
        RowCount = 1,
        Margin = Padding.Empty
    };
    private readonly Panel _yanPanel = new() { Dock = DockStyle.Fill, Margin = Padding.Empty, Visible = false };
    private readonly ClayTableLayoutPanel _detayYerlesimi = new() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 10 };
    private readonly ColumnStyle _detayNoSutunu = new(SizeType.Absolute, 58);
    private readonly Label _detayMusteri = new()
    {
        Dock = DockStyle.Fill,
        Font = BaslikKucukFontu,
        ForeColor = ClayTheme.Ink,
        AutoEllipsis = true,
        TextAlign = ContentAlignment.MiddleLeft,
        Margin = Padding.Empty
    };
    private readonly Label _detayNo = new()
    {
        AutoSize = true,
        Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
        ForeColor = ClayTheme.Muted,
        TextAlign = ContentAlignment.MiddleLeft,
        Dock = DockStyle.Fill,
        Margin = new Padding(0, 0, 8, 0)
    };
    private readonly Panel _detayDurumRozeti = new()
    {
        Name = "siparisDetayDurumRozeti",
        Dock = DockStyle.Fill,
        BackColor = ClayTheme.Surface,
        Margin = Padding.Empty
    };
    private readonly Label _detayTeslim = new()
    {
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft,
        ForeColor = ClayTheme.Muted,
        Font = new Font("Segoe UI", 9F),
        Margin = Padding.Empty
    };
    private readonly Label _detayToplam = new()
    {
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleRight,
        ForeColor = ClayTheme.Accent,
        Font = ToplamFontu,
        Margin = Padding.Empty
    };
    private readonly ListBox _detayKalemleri = new()
    {
        Dock = DockStyle.Fill,
        BorderStyle = BorderStyle.None,
        BackColor = ClayTheme.Surface,
        IntegralHeight = false,
        DrawMode = DrawMode.OwnerDrawFixed,
        AccessibleName = "Kayıtlı hizmet kalemleri",
        Margin = Padding.Empty
    };
    private readonly Label _detayNotu = new()
    {
        Dock = DockStyle.Fill,
        ForeColor = ClayTheme.Muted,
        Font = new Font("Segoe UI", 8.5F),
        AutoEllipsis = true,
        TextAlign = ContentAlignment.MiddleLeft,
        Margin = Padding.Empty
    };
    private readonly ToolTip _notIpuclari = new();
    private readonly ClayButton _yeni = Dugme("Yeni sipariş", ClayButtonTone.Primary);
    private readonly TextBox _taslak = new()
    {
        Dock = DockStyle.Fill,
        Multiline = true,
        ScrollBars = ScrollBars.Vertical,
        AccessibleName = "Müşteri mesajı taslağı"
    };
    private readonly ClayTableLayoutPanel _taslakYukleniyorPaneli = new()
    {
        Name = "taslakYukleniyorPaneli",
        Dock = DockStyle.Top,
        Height = 34,
        ColumnCount = 1,
        RowCount = 2,
        Visible = false,
        Margin = new Padding(0, 0, 0, 6)
    };
    private readonly ProgressBar _taslakIlerleme = new()
    {
        Name = "taslakIlerleme",
        Style = ProgressBarStyle.Marquee,
        MarqueeAnimationSpeed = 24,
        Dock = DockStyle.Fill,
        Margin = new Padding(0, 2, 0, 0)
    };
    private readonly Label _taslakYukleniyorEtiketi = new()
    {
        Name = "taslakYukleniyorEtiketi",
        Text = "Taslak hazırlanıyor…",
        ForeColor = ClayTheme.Accent,
        Font = DugmeFontu,
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft,
        Margin = Padding.Empty
    };
    private readonly ClayButton _kaydet = Dugme("Kaydet", ClayButtonTone.Primary);
    private readonly ClayButton _ekle = Dugme("Ekle");
    private readonly ClayButton _miktariGuncelle = Dugme("Miktarı değiştir");
    private readonly ClayButton _cikar = Dugme("Çıkar");
    private readonly ClayButton _duzenle;
    private readonly Control _ilerlet;
    private readonly ClayButton _taslakAl;
    private readonly ClayButton _dahaFazla;
    private readonly ContextMenuStrip _dahaFazlaMenu = new();
    private readonly ToolStripMenuItem _silMenuOgesi;
    private readonly List<KalemSecenegi> _kalemler = [];
    private Control? _acikPanel;
    private List<Siparis> _liste = [];
    private int _seciliDurumFiltresi;
    private SiparisDurumu _detayDurumDegeri = SiparisDurumu.Alindi;
    private string _detayDurumMetni = "Alındı";
    private int? _duzenlenen;
    private bool _hazir;
    private bool _tabloYukleniyor;
    private CancellationTokenSource? _taslakIptal;

    public SiparislerView(IMusteriService musteriler, IHizmetService hizmetler, ISiparisService siparisler,
        IBildirimTaslagiService taslaklar)
    {
        _musteriler = musteriler;
        _hizmetler = hizmetler;
        _siparisler = siparisler;
        _taslaklar = taslaklar;
        Name = "siparislerView";
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96, 96);
        BackColor = ClayTheme.Canvas;

        _duzenle = Dugme("Düzenle");
        _duzenle.Name = "siparisDuzenleButton";
        _duzenle.Click += (_, _) => SecileniAc();

        _ilerlet = DurumDugmesi();
        _ilerlet.Click += (_, _) => DurumuIlerlet();

        _taslakAl = Dugme("Mesaj taslağı");
        _taslakAl.Name = "siparisTaslakButton";
        _taslakAl.Click += async (_, _) => await TaslakOlusturAsync();

        _silMenuOgesi = new ToolStripMenuItem("Siparişi sil")
        {
            Name = "siparisSilMenuItem",
            ForeColor = ClayTheme.Danger
        };
        _silMenuOgesi.Click += (_, _) => SilmeyiOnaylat();
        _dahaFazlaMenu.ShowImageMargin = false;
        _dahaFazlaMenu.BackColor = ClayTheme.Surface;
        _dahaFazlaMenu.Font = new Font("Segoe UI", 9.5F);
        _dahaFazlaMenu.Items.Add(_silMenuOgesi);

        _dahaFazla = new ClayButton
        {
            Name = "siparisDahaFazlaButton",
            Text = "⋯",
            AccessibleName = "Diğer işlemler",
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            Compact = true,
            Dock = DockStyle.Fill,
            MinimumSize = new Size(34, 34),
            Margin = Padding.Empty
        };
        _dahaFazla.Click += (_, _) =>
        {
            if (_tablo.Secili is null) return;
            _dahaFazlaMenu.Show(_dahaFazla, new Point(0, _dahaFazla.Height + 2));
        };

        ArayuzuOlustur();
        _tablo.SecimDegisti += (_, _) =>
        {
            if (!_tabloYukleniyor) SecimiGoster();
        };
        _arama.TextChanged += (_, _) => ListeyiFiltrele();
        _kaydet.Click += (_, _) => IslemYap(SiparisiKaydet);
        _yeni.Click += (_, _) => YeniSiparisiAc();
        Bildirim.DurumDegisti += (_, _) => _bilgi.Visible = !Bildirim.Acik;
        Disposed += (_, _) =>
        {
            _taslakIptal?.Cancel();
            _notIpuclari.Dispose();
            _dahaFazlaMenu.Dispose();
        };
        FormuTemizle();
        EylemleriAyarla();
    }

    public ClayNotice Bildirim { get; } = new() { Dock = DockStyle.Fill };
    public IButtonControl? KaydetDugmesi => _acikPanel == _editor && _kaydet.Enabled ? _kaydet : null;

    public void YeniSiparisiAc()
    {
        _taslakIptal?.Cancel();
        Bildirim.Kapat();
        FormuTemizle();
        PaneliGoster(_editor);
        _musteri.Focus();
    }

    public void Yenile() => IslemYap(() =>
    {
        if (!_hazir)
        {
            _musteriler.VeritabaniniHazirla();
            _hazir = true;
        }
        int? musteriId = (_musteri.SelectedItem as Musteri)?.Id;
        int? hizmetId = (_hizmet.SelectedItem as Hizmet)?.Id;
        _musteri.DataSource = _musteriler.Listele();
        _hizmet.DataSource = _hizmetler.Listele(sadeceAktifler: true);
        _musteri.SelectedValue = musteriId.GetValueOrDefault();
        _hizmet.SelectedValue = hizmetId.GetValueOrDefault();
        HizmetListeGenisliginiAyarla();
        SeciliHizmetBilgisiniGuncelle();
        KayitlariYukle(_tablo.Secili?.Id);
        _kaydet.Enabled = _musteri.Items.Count > 0;
        VarsayilanDugmeDegisti?.Invoke(this, EventArgs.Empty);
        if (_musteri.Items.Count == 0 || _hizmet.Items.Count == 0)
            _bilgi.Text = "Yeni sipariş için önce bir müşteri ve aktif hizmet ekleyin.";
    });

    private void ArayuzuOlustur()
    {
        var ana = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(22, 18, 22, 18),
            ColumnCount = 1,
            RowCount = 3
        };
        ana.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        ana.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        ana.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var baslikAlani = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = Padding.Empty,
            TabIndex = 0
        };
        baslikAlani.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        baslikAlani.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        baslikAlani.Controls.Add(new Label
        {
            Text = "Siparişler",
            AutoSize = true,
            Font = ClayTheme.BaslikFontu,
            ForeColor = ClayTheme.Ink,
            Margin = Padding.Empty
        }, 0, 0);
        _yeni.Name = "yeniSiparisButton";
        _yeni.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _yeni.TabIndex = 0;
        baslikAlani.Controls.Add(_yeni, 1, 0);
        ana.Controls.Add(baslikAlani, 0, 0);

        var bildirimBolumu = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 6), TabIndex = 1 };
        bildirimBolumu.Controls.Add(_bilgi);
        bildirimBolumu.Controls.Add(Bildirim);
        ana.Controls.Add(bildirimBolumu, 0, 1);

        _govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        _govde.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 0));
        _govde.TabIndex = 2;
        _yanPanel.TabIndex = 1;
        _yanPanel.Controls.Add(_detay);
        _yanPanel.Controls.Add(_editor);
        _yanPanel.Controls.Add(_taslakPaneli);
        _govde.Controls.Add(_yanPanel, 1, 0);

        var cerceve = new ClayCard
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(1),
            Margin = Padding.Empty,
            TabIndex = 0
        };
        var liste = new ClayTableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        liste.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        liste.RowStyles.Add(new RowStyle(SizeType.Absolute, 1));
        liste.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var filtre = new ClayTableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(12, 8, 12, 8),
            Margin = Padding.Empty,
            TabIndex = 0
        };
        filtre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        filtre.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        filtre.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        filtre.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        filtre.Controls.Add(new Label
        {
            Name = "siparisAramaEtiketi",
            Text = "Sipariş no veya müşteri adı",
            AutoSize = true,
            Font = FiltreFontu,
            ForeColor = ClayTheme.Muted,
            Margin = new Padding(1, 0, 0, 4)
        }, 0, 0);
        filtre.Controls.Add(_arama, 0, 1);

        var durumSatiri = new ClayFlowLayoutPanel
        {
            Name = "durumFiltreSatiri",
            Dock = DockStyle.Top,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(0, 6, 0, 0),
            TabIndex = 1
        };
        for (int i = 0; i < DurumFiltreleri.Length; i++)
        {
            int indeks = i;
            var dugme = new ClayButton
            {
                Name = $"durumFiltreButton{i}",
                Text = DurumFiltreleri[i],
                FilterPill = true,
                AutoSize = true,
                Font = FiltreFontu,
                MinimumSize = new Size(0, 26),
                Tone = i == 0 ? ClayButtonTone.Primary : ClayButtonTone.Neutral,
                Margin = new Padding(0, 0, i == DurumFiltreleri.Length - 1 ? 0 : 4, 0),
                TabIndex = i
            };
            dugme.Click += (_, _) => DurumFiltresiniSec(indeks);
            _durumDugmeleri[i] = dugme;
            durumSatiri.Controls.Add(dugme);
        }
        filtre.Controls.Add(durumSatiri, 0, 2);

        liste.Controls.Add(filtre, 0, 0);
        liste.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = ClayTheme.Line, Margin = Padding.Empty }, 0, 1);
        _tablo.Margin = new Padding(2, 0, 6, 2);
        liste.Controls.Add(_tablo, 0, 2);
        cerceve.Controls.Add(liste);
        _govde.Controls.Add(cerceve, 0, 0);
        ana.Controls.Add(_govde, 0, 2);
        Controls.Add(ana);

        DetayiOlustur();
        FormuOlustur();
        TaslakPaneliniOlustur();
    }

    private void FormuOlustur()
    {
        _musteri.DisplayMember = nameof(Musteri.AdSoyad);
        _musteri.ValueMember = nameof(Musteri.Id);
        _hizmet.DisplayMember = nameof(Hizmet.Ad);
        _hizmet.ValueMember = nameof(Hizmet.Id);
        _hizmet.Format += (_, e) =>
        {
            if (e.ListItem is Hizmet h) e.Value = HizmetEtiketi(h);
        };
        _hizmet.DropDown += (_, _) => HizmetListeGenisliginiAyarla();
        _hizmet.SelectedIndexChanged += (_, _) =>
        {
            SeciliHizmetBilgisiniGuncelle();
            if (_hizmet.SelectedItem is Hizmet seciliHizmet)
                MiktarBiriminiAyarla(seciliHizmet.Birim);
        };
        var form = new ClayTableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 10 };
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 86));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (int yukseklik in new[] { 39, 39, 39, 39 })
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 39));
        form.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        form.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        form.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        _musteri.TabIndex = 0;
        _teslim.TabIndex = 1;
        _not.TabIndex = 2;
        _hizmet.TabIndex = 3;
        _miktar.TabIndex = 4;
        AlanEkle(form, 0, "Müşteri", _musteri);
        AlanEkle(form, 1, "Teslim tarihi", _teslim);
        AlanEkle(form, 2, "Not", _not);
        AlanEkle(form, 3, "Hizmet", _hizmet);
        form.Controls.Add(_seciliHizmetBilgi, 1, 4);
        AlanEkle(form, 5, "Miktar", _miktar);

        _ekle.TabIndex = 5;
        _miktariGuncelle.TabIndex = 6;
        _cikar.TabIndex = 7;
        _ekle.Click += (_, _) => IslemYap(KalemEkle);
        _miktariGuncelle.Click += (_, _) => IslemYap(() =>
        {
            int indeks = _kalemListesi.SelectedIndex;
            if (indeks < 0) throw new ValidationException("Miktarını değiştireceğiniz kalemi listeden seçin.");
            var kalem = _kalemler[indeks];
            decimal miktar = MiktarDegeriniOku(kalem.Birim);
            SiparisKalemi.MiktariDogrula(kalem.Birim, miktar);
            _kalemler[indeks] = kalem with { Miktar = miktar };
            MiktarBiriminiAyarla(kalem.Birim, miktar);
            KalemleriGoster();
            _kalemListesi.SelectedIndex = indeks;
        });
        _kalemListesi.SelectedIndexChanged += (_, _) =>
        {
            if (_kalemListesi.SelectedIndex >= 0)
            {
                var kalem = _kalemler[_kalemListesi.SelectedIndex];
                MiktarBiriminiAyarla(kalem.Birim, kalem.Miktar);
            }
        };
        _cikar.Click += (_, _) =>
        {
            if (_kalemListesi.SelectedIndex < 0) return;
            _kalemler.RemoveAt(_kalemListesi.SelectedIndex);
            KalemleriGoster();
        };
        TamSatir(form, 6, Dugmeler(_ekle, _miktariGuncelle, _cikar));
        _kalemListesi.TabIndex = 8;
        TamSatir(form, 7, AlanCercevesi(_kalemListesi));
        TamSatir(form, 8, _toplam);

        var vazgec = Dugme("Vazgeç");
        _kaydet.TabIndex = 9;
        vazgec.TabIndex = 10;
        vazgec.Click += (_, _) =>
        {
            FormuTemizle();
            PaneliGoster(_tablo.Secili is null ? null : _detay);
            SecimiGoster();
        };
        TamSatir(form, 9, Dugmeler(_kaydet, vazgec));
        _editor.Controls.Add(form);
    }

    private void TaslakPaneliniOlustur()
    {
        var taslakYerlesim = new ClayTableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4 };
        taslakYerlesim.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        taslakYerlesim.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        taslakYerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        taslakYerlesim.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        taslakYerlesim.Controls.Add(new Label
        {
            Text = "Müşteriye iletmeden önce taslağı kontrol edin.",
            AutoSize = true,
            ForeColor = ClayTheme.Muted,
            Font = new Font("Segoe UI", 9F),
            Margin = new Padding(2, 0, 2, 8)
        }, 0, 0);

        _taslakYukleniyorPaneli.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        _taslakYukleniyorPaneli.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
        _taslakYukleniyorPaneli.RowStyles.Add(new RowStyle(SizeType.Absolute, 10));
        _taslakYukleniyorPaneli.Controls.Add(_taslakYukleniyorEtiketi, 0, 0);
        _taslakYukleniyorPaneli.Controls.Add(_taslakIlerleme, 0, 1);
        taslakYerlesim.Controls.Add(_taslakYukleniyorPaneli, 0, 1);

        _taslak.BorderStyle = BorderStyle.None;
        taslakYerlesim.Controls.Add(AlanCercevesi(_taslak), 0, 2);

        var kopyala = Dugme("Kopyala", ClayButtonTone.Primary);
        kopyala.Click += (_, _) => IslemYap(() =>
        {
            if (string.IsNullOrWhiteSpace(_taslak.Text)) return;
            Clipboard.SetText(_taslak.Text);
            _bilgi.Text = "Mesaj taslağı kopyalandı.";
        });
        var geri = Dugme("Siparişe dön");
        geri.Click += (_, _) =>
        {
            _taslakIptal?.Cancel();
            PaneliGoster(_tablo.Secili is null ? null : _detay);
            SecimiGoster();
        };
        taslakYerlesim.Controls.Add(Dugmeler(kopyala, geri), 0, 3);
        _taslakPaneli.Controls.Add(taslakYerlesim);
    }

    private void DetayiOlustur()
    {
        var yerlesim = _detayYerlesimi;
        _yanPanel.Resize += (_, _) => DetayBoyutunuAyarla();
        foreach (int yukseklik in new[] { 32, 30, 10, 30, 22 })
            yerlesim.RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik));
        yerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        foreach (int yukseklik in new[] { 24, 44, 42, 38 })
            yerlesim.RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik));

        // Top Row 0: Customer name + close button
        var ustSatir = new ClayTableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = Padding.Empty
        };
        ustSatir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        ustSatir.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 30));
        var kapat = new ClayButton
        {
            Name = "siparisDetayKapatButton",
            Text = "×",
            AccessibleName = "Detayı kapat",
            Compact = true,
            AutoSize = false,
            MinimumSize = Size.Empty,
            Size = new Size(28, 28),
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Margin = new Padding(2, 2, 0, 2),
            TabIndex = 5
        };
        kapat.Click += (_, _) =>
        {
            _tablo.SecimiTemizle();
            PaneliGoster(null);
        };
        ustSatir.Controls.Add(_detayMusteri, 0, 0);
        ustSatir.Controls.Add(kapat, 1, 0);
        yerlesim.Controls.Add(ustSatir, 0, 0);

        // Top Row 1: Order number + status pill
        var metaSatir = new ClayTableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = Padding.Empty
        };
        metaSatir.ColumnStyles.Add(_detayNoSutunu);
        metaSatir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        metaSatir.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        _detayNo.AutoSize = false;
        _detayNo.HandleCreated += (_, _) => DetayNoGenisliginiAyarla();
        _detayNo.DpiChangedAfterParent += (_, _) => DetayNoGenisliginiAyarla();
        _detayDurumRozeti.Paint += (_, e) =>
        {
            using (var bg = new SolidBrush(ClayTheme.Surface))
                e.Graphics.FillRectangle(bg, _detayDurumRozeti.ClientRectangle);
            SiparisTablosu.DurumEtiketiniCiz(e.Graphics, _detayDurumRozeti.ClientRectangle,
                _detayDurumDegeri, _detayDurumMetni, Font, DeviceDpi / 96F);
        };
        metaSatir.Controls.Add(_detayNo, 0, 0);
        metaSatir.Controls.Add(_detayDurumRozeti, 1, 0);
        yerlesim.Controls.Add(metaSatir, 0, 1);

        // Row 2: Hairline separator
        yerlesim.Controls.Add(new Panel
        {
            Dock = DockStyle.Top,
            Height = 1,
            BackColor = ClayTheme.Line,
            Margin = new Padding(0, 4, 0, 4)
        }, 0, 2);

        // Middle: Delivery date + line items + note
        yerlesim.Controls.Add(_detayTeslim, 0, 3);
        yerlesim.Controls.Add(new Label
        {
            Text = "Hizmet kalemleri",
            Font = FiltreFontu,
            ForeColor = ClayTheme.Muted,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = Padding.Empty
        }, 0, 4);
        _detayKalemleri.DrawItem += DetayKaleminiCiz;
        _detayKalemleri.HandleCreated += (_, _) => DetaySatirYuksekliginiAyarla();
        _detayKalemleri.DpiChangedAfterParent += (_, _) => DetaySatirYuksekliginiAyarla();
        _detayKalemleri.TabIndex = 0;
        yerlesim.Controls.Add(_detayKalemleri, 0, 5);
        yerlesim.Controls.Add(_detayNotu, 0, 6);

        // Bottom: Total + Dominant Primary Action + Secondary Row (Düzenle, Mesaj taslağı, ⋯)
        var toplamAlan = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = ClayTheme.Header,
            Margin = new Padding(0, 2, 0, 8),
            Padding = new Padding(10, 0, 10, 0)
        };
        toplamAlan.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        toplamAlan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        toplamAlan.Controls.Add(new Label
        {
            Text = "Toplam",
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Font = DugmeFontu,
            ForeColor = ClayTheme.Muted,
            Margin = Padding.Empty
        }, 0, 0);
        toplamAlan.Controls.Add(_detayToplam, 1, 0);
        yerlesim.Controls.Add(toplamAlan, 0, 7);

        _ilerlet.Dock = DockStyle.Fill;
        _ilerlet.Margin = new Padding(0, 0, 0, 6);
        _ilerlet.TabIndex = 1;
        yerlesim.Controls.Add(_ilerlet, 0, 8);

        var ikincilSatir = new ClayTableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            Margin = Padding.Empty
        };
        ikincilSatir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44));
        ikincilSatir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56));
        ikincilSatir.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 38));
        _duzenle.Dock = DockStyle.Fill;
        _duzenle.Margin = new Padding(0, 0, 6, 0);
        _duzenle.TabIndex = 2;
        _taslakAl.Dock = DockStyle.Fill;
        _taslakAl.Margin = new Padding(0, 0, 6, 0);
        _taslakAl.TabIndex = 3;
        _dahaFazla.TabIndex = 4;
        ikincilSatir.Controls.Add(_duzenle, 0, 0);
        ikincilSatir.Controls.Add(_taslakAl, 1, 0);
        ikincilSatir.Controls.Add(_dahaFazla, 2, 0);
        yerlesim.Controls.Add(ikincilSatir, 0, 9);

        _detay.Controls.Add(yerlesim);
    }

    private void DurumFiltresiniSec(int indeks)
    {
        if (_seciliDurumFiltresi == indeks) return;
        _seciliDurumFiltresi = indeks;
        for (int i = 0; i < _durumDugmeleri.Length; i++)
            _durumDugmeleri[i].Tone = i == indeks ? ClayButtonTone.Primary : ClayButtonTone.Neutral;
        ListeyiFiltrele();
    }

    private void DetaySatirYuksekliginiAyarla()
    {
        _detayKalemleri.ItemHeight = (int)Math.Round(38 * _detayKalemleri.DeviceDpi / 96F);
        DetayBoyutunuAyarla();
    }

    private void DetayNoGenisliginiAyarla()
    {
        if (string.IsNullOrEmpty(_detayNo.Text)) return;
        float scale = DeviceDpi / 96F;
        int metin = TextRenderer.MeasureText(_detayNo.Text, _detayNo.Font,
            new Size(int.MaxValue, int.MaxValue), TextFormatFlags.SingleLine).Width;
        int kenar = _detayNo.Margin.Horizontal + (int)Math.Ceiling(6 * scale);
        _detayNoSutunu.Width = Math.Max((int)Math.Ceiling(58 * scale), metin + kenar);
    }

    private void DetayBoyutunuAyarla()
    {
        if (_acikPanel != _detay || _yanPanel.ClientSize.Height <= 0) return;
        int sabitAlan = (int)_detayYerlesimi.RowStyles.Cast<RowStyle>()
            .Where(satir => satir.SizeType == SizeType.Absolute).Sum(satir => satir.Height);
        int kalemAlani = _detayKalemleri.ItemHeight * Math.Clamp(_detayKalemleri.Items.Count, 1, 5);
        _detay.Height = Math.Min(_yanPanel.ClientSize.Height, _detay.Padding.Vertical + sabitAlan + kalemAlani);
    }

    private void DetayKaleminiCiz(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || _detayKalemleri.Items[e.Index] is not DetayKalemi kalem) return;
        using var zemin = new SolidBrush((e.State & DrawItemState.Selected) == 0 ? ClayTheme.Surface : ClayTheme.Selection);
        using var cizgi = new Pen(ClayTheme.Line);
        e.Graphics.FillRectangle(zemin, e.Bounds);
        e.Graphics.DrawLine(cizgi, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
        int fiyatGenisligi = TextRenderer.MeasureText(kalem.Fiyat, DugmeFontu).Width + 8;
        int metinGenisligi = Math.Max(1, e.Bounds.Width - fiyatGenisligi);
        var adAlani = new Rectangle(e.Bounds.Left, e.Bounds.Top + 2, metinGenisligi, e.Bounds.Height / 2);
        var miktarAlani = new Rectangle(e.Bounds.Left, e.Bounds.Top + e.Bounds.Height / 2, metinGenisligi, e.Bounds.Height / 2);
        var fiyatAlani = new Rectangle(e.Bounds.Right - fiyatGenisligi, e.Bounds.Top, fiyatGenisligi, e.Bounds.Height);
        const TextFormatFlags duzen = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
        TextRenderer.DrawText(e.Graphics, kalem.Ad, Font, adAlani, ClayTheme.Ink, duzen);
        TextRenderer.DrawText(e.Graphics, kalem.Miktar, FiltreFontu, miktarAlani, ClayTheme.Muted, duzen);
        TextRenderer.DrawText(e.Graphics, kalem.Fiyat, DugmeFontu, fiyatAlani, ClayTheme.Ink, duzen | TextFormatFlags.Right);
        e.DrawFocusRectangle();
    }

    public event EventHandler? VarsayilanDugmeDegisti;

    private void PaneliGoster(Control? panel)
    {
        if (_acikPanel == panel) return;
        _acikPanel?.Hide();
        _acikPanel = panel;
        _yanPanel.Visible = panel is not null;
        _govde.ColumnStyles[1].Width = panel is null ? 0 : 336 * DeviceDpi / 96F;
        _yanPanel.Margin = panel is null ? Padding.Empty : new Padding((int)(14 * DeviceDpi / 96F), 0, 0, 0);
        panel?.Show();
        panel?.BringToFront();
        VarsayilanDugmeDegisti?.Invoke(this, EventArgs.Empty);
    }

    private void SecimiGoster()
    {
        EylemleriAyarla();
        if (_acikPanel == _editor || _acikPanel == _taslakPaneli) return;
        if (_tablo.Secili is not { } siparis)
        {
            PaneliGoster(null);
            return;
        }
        _detayMusteri.Text = siparis.Musteri.AdSoyad;
        _detayNo.Text = $"#{siparis.Id:D4}";
        DetayNoGenisliginiAyarla();
        _detayDurumDegeri = siparis.Durum;
        _detayDurumMetni = siparis.DurumAdi;
        _detayDurumRozeti.AccessibleName = siparis.DurumAdi;
        _detayDurumRozeti.Invalidate();
        _detayTeslim.Text = $"Planlanan teslim  ·  {siparis.TeslimTarihi:dd.MM.yyyy}";
        _detayNotu.Text = siparis.Not.Length == 0 ? string.Empty : $"Not: {siparis.Not}";
        _detayNotu.AccessibleDescription = siparis.Not;
        _notIpuclari.SetToolTip(_detayNotu, siparis.Not);
        _detayToplam.Text = Para(siparis.Toplam);
        _detayKalemleri.BeginUpdate();
        try
        {
            _detayKalemleri.Items.Clear();
            foreach (var kalem in siparis.Kalemler)
            {
                string birim = kalem.Birim == HizmetBirimi.Parca ? "adet" : "kg";
                string miktar = $"{kalem.Miktar.ToString("0.###", Turkce)} {birim}";
                _detayKalemleri.Items.Add(new DetayKalemi(kalem.HizmetAdi, miktar, Para(kalem.Tutar)));
            }
        }
        finally { _detayKalemleri.EndUpdate(); }
        PaneliGoster(_detay);
        DetayBoyutunuAyarla();
    }

    private void KalemEkle()
    {
        if (_hizmet.SelectedItem is not Hizmet hizmet) throw new ValidationException("Aktif bir hizmet seçin.");
        if (_kalemler.Count >= 100) throw new ValidationException("Bir sipariş en fazla 100 hizmet satırı içerebilir.");
        decimal miktar = MiktarDegeriniOku(hizmet.Birim);
        var kalem = new SiparisKalemi(hizmet, miktar);
        _kalemler.Add(new KalemSecenegi(null, kalem.HizmetId, kalem.HizmetAdi, kalem.Birim, kalem.BirimFiyat, kalem.Miktar));
        MiktarBiriminiAyarla(hizmet.Birim, kalem.Miktar);
        KalemleriGoster();
    }

    private void KalemleriGoster()
    {
        _kalemListesi.BeginUpdate();
        try
        {
            _kalemListesi.Items.Clear();
            foreach (var kalem in _kalemler)
            {
                string birim = kalem.Birim == HizmetBirimi.Parca ? "adet" : "kg";
                _kalemListesi.Items.Add($"{kalem.Ad} · {kalem.Miktar.ToString("0.###", Turkce)} {birim} · {Para(kalem.Tutar)}");
            }
        }
        finally { _kalemListesi.EndUpdate(); }
        _toplam.Text = $"Toplam  {Para(_kalemler.Sum(k => k.Tutar))}";
    }

    private void SiparisiKaydet()
    {
        if (_musteri.SelectedItem is not Musteri musteri) throw new ValidationException("Müşteri seçin.");
        int id = _siparisler.Kaydet(_duzenlenen, musteri.Id, DateOnly.FromDateTime(_teslim.Value), _not.Text,
            _kalemler.Select(k => new SiparisKalemiGirdisi(k.HizmetId, k.Miktar, k.Id)).ToList());
        FormuTemizle();
        _arama.Clear();
        DurumFiltresiniSec(0);
        KayitlariYukle(id);
        PaneliGoster(_detay);
        SecimiGoster();
        _bilgi.Text = $"#{id} numaralı sipariş kaydedildi.";
    }

    private void FormuTemizle()
    {
        _duzenlenen = null;
        _editor.Text = "Yeni sipariş";
        _musteri.SelectedIndex = -1;
        _hizmet.SelectedIndex = -1;
        _teslim.Value = DateTime.Today.AddDays(1);
        _not.Clear();
        _kalemler.Clear();
        MiktarBiriminiAyarla(HizmetBirimi.Parca, 1m);
        SeciliHizmetBilgisiniGuncelle();
        KalemleriGoster();
    }

    private decimal MiktarDegeriniOku(HizmetBirimi birim)
    {
        string kaynak = (_miktar.HamMetin ?? _miktar.Text).Trim();
        if (string.IsNullOrEmpty(kaynak))
            throw new ValidationException("Geçerli bir miktar yazın.");

        string normalize = kaynak.Replace(',', '.');
        if (!decimal.TryParse(normalize, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture, out decimal deger))
            throw new ValidationException("Geçerli bir miktar yazın.");

        SiparisKalemi.MiktariDogrula(birim, deger);
        return deger;
    }

    private void MiktarBiriminiAyarla(HizmetBirimi birim, decimal? yeniDeger = null)
    {
        decimal mevcut = _miktar.Value;
        string ham = (_miktar.HamMetin ?? _miktar.Text).Trim().Replace(',', '.');
        if (decimal.TryParse(ham, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture, out decimal okunan))
        {
            mevcut = okunan;
        }

        _miktar.HamMetniTemizle();
        if (birim == HizmetBirimi.Parca)
        {
            decimal hedef = yeniDeger ?? (decimal.Truncate(mevcut) != mevcut || mevcut < 1m ? 1m : mevcut);
            hedef = Math.Clamp(decimal.Truncate(hedef), 1m, 9999m);
            _miktar.Minimum = 0.001m;
            _miktar.Maximum = 9999m;
            _miktar.DecimalPlaces = 0;
            _miktar.Increment = 1m;
            _miktar.DegeriAyarla(hedef);
            _miktar.Minimum = 1m;
        }
        else
        {
            decimal hedef = Math.Clamp(yeniDeger ?? mevcut, 0.001m, 9999m);
            _miktar.Minimum = 0.001m;
            _miktar.Maximum = 9999m;
            _miktar.DecimalPlaces = 3;
            _miktar.Increment = 1m;
            _miktar.DegeriAyarla(hedef);
        }
    }

    private static string HizmetEtiketi(Hizmet h) => $"{h.Ad} · {h.BirimAdi} · {Para(h.BirimFiyat)}";

    private void HizmetListeGenisliginiAyarla()
    {
        float scale = DeviceDpi / 96F;
        int enGenis = _hizmet.Width;
        int ekBosluk = (int)(28 * scale);
        foreach (var oge in _hizmet.Items)
        {
            if (oge is not Hizmet h) continue;
            int olcu = TextRenderer.MeasureText(HizmetEtiketi(h), _hizmet.Font).Width + ekBosluk;
            if (olcu > enGenis) enGenis = olcu;
        }
        int ustSinir = (int)(540 * scale);
        _hizmet.DropDownWidth = Math.Clamp(enGenis, Math.Max(1, _hizmet.Width), Math.Max(_hizmet.Width, ustSinir));
    }

    private void SeciliHizmetBilgisiniGuncelle()
    {
        if (_hizmet.SelectedItem is Hizmet h)
        {
            string tamBilgi = HizmetEtiketi(h);
            _seciliHizmetBilgi.Text = $"{h.BirimAdi}  ·  {Para(h.BirimFiyat)}";
            _seciliHizmetBilgi.ForeColor = ClayTheme.Accent;
            _notIpuclari.SetToolTip(_hizmet, tamBilgi);
            _notIpuclari.SetToolTip(_seciliHizmetBilgi, tamBilgi);
        }
        else
        {
            _seciliHizmetBilgi.Text = "Birim ve fiyat için hizmet seçin.";
            _seciliHizmetBilgi.ForeColor = ClayTheme.Muted;
            _notIpuclari.SetToolTip(_hizmet, string.Empty);
            _notIpuclari.SetToolTip(_seciliHizmetBilgi, string.Empty);
        }
    }

    private void SecileniAc()
    {
        if (_tablo.Secili is not { } siparis || siparis.Durum == SiparisDurumu.TeslimEdildi) return;
        _duzenlenen = siparis.Id;
        _editor.Text = $"Siparişi düzenle · #{siparis.Id:D4}";
        _musteri.SelectedValue = siparis.MusteriId;
        _teslim.Value = siparis.TeslimTarihi.ToDateTime(TimeOnly.MinValue);
        _not.Text = siparis.Not;
        _kalemler.Clear();
        _kalemler.AddRange(siparis.Kalemler.Select(k => new KalemSecenegi(
            k.Id, k.HizmetId, k.HizmetAdi, k.Birim, k.BirimFiyat, k.Miktar)));
        MiktarBiriminiAyarla((_hizmet.SelectedItem as Hizmet)?.Birim ?? HizmetBirimi.Parca, 1m);
        KalemleriGoster();
        PaneliGoster(_editor);
        _musteri.Focus();
    }

    private void SilmeyiOnaylat()
    {
        if (_tablo.Secili is not { } siparis) return;
        Bildirim.OnayIste("Siparişi sil", $"#{siparis.Id} numaralı sipariş ve kalemleri silinsin mi?",
            () => IslemYap(() =>
            {
                _siparisler.Sil(siparis.Id);
                if (_duzenlenen == siparis.Id) FormuTemizle();
                KayitlariYukle();
                _bilgi.Text = $"#{siparis.Id} numaralı sipariş silindi.";
            }));
    }

    private void DurumuIlerlet()
    {
        if (_tablo.Secili is not { } siparis) return;
        IslemYap(() =>
        {
            _siparisler.SonrakiDurumaGec(siparis.Id, siparis.Durum);
            KayitlariYukle(siparis.Id);
            _tablo.SatiriVurgula(siparis.Id);
            var guncel = _liste.Single(s => s.Id == siparis.Id);
            if (guncel.Durum == SiparisDurumu.TeslimEdildi && _duzenlenen == siparis.Id) FormuTemizle();
            _bilgi.Text = $"#{guncel.Id} numaralı sipariş: {guncel.DurumAdi}.";
        });
    }

    private async Task TaslakOlusturAsync()
    {
        if (_tablo.Secili is not { } siparis || _taslakIptal is not null) return;
        using var iptal = new CancellationTokenSource();
        _taslakIptal = iptal;
        _taslakPaneli.Text = $"Mesaj taslağı · #{siparis.Id:D4}";
        _taslak.Clear();
        _taslakYukleniyorPaneli.Visible = true;
        PaneliGoster(_taslakPaneli);
        Bildirim.Kapat();
        _bilgi.Text = "Taslak hazırlanıyor…";
        EylemleriAyarla();
        try
        {
            string metin = await _taslaklar.OlusturAsync(siparis.Id, siparis.DurumAdi, siparis.TeslimTarihi, iptal.Token);
            if (IsDisposed || iptal.IsCancellationRequested) return;
            _taslak.Text = metin;
            _bilgi.Text = "Mesaj taslağı hazır.";
        }
        catch (OperationCanceledException) when (iptal.IsCancellationRequested)
        {
            if (!IsDisposed) _bilgi.Text = "Taslak üretimi iptal edildi.";
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or InvalidOperationException or JsonException)
        {
            if (IsDisposed || iptal.IsCancellationRequested) return;
            string mesaj = ex is InvalidOperationException ? ex.Message
                : "LM Studio'yu açın, yerel sunucuyu 1234 portunda başlatın ve sohbet modelini kontrol edin.";
            Bildirim.Goster("Taslak oluşturulamadı", mesaj, hata: true);
            _bilgi.Text = "Mesaj taslağı oluşturulamadı.";
        }
        finally
        {
            _taslakIptal = null;
            if (!IsDisposed)
            {
                _taslakYukleniyorPaneli.Visible = false;
                EylemleriAyarla();
            }
        }
    }

    private void KayitlariYukle(int? secim = null)
    {
        _liste = _siparisler.Listele();
        ListeyiFiltrele(secim);
    }

    private void ListeyiFiltrele(int? secim = null)
    {
        string arama = _arama.Text.Trim().TrimStart('#');
        bool numaraAramasi = int.TryParse(arama, NumberStyles.None, CultureInfo.InvariantCulture, out int id);
        int durum = _seciliDurumFiltresi;
        var satirlar = _liste.Where(s => (durum <= 0 || (int)s.Durum == durum) &&
            (arama.Length == 0 || (numaraAramasi && s.Id == id) ||
             Turkce.CompareInfo.IndexOf(s.Musteri.AdSoyad, arama, CompareOptions.IgnoreCase) >= 0)).ToList();
        _tabloYukleniyor = true;
        try { _tablo.Doldur(satirlar, secim ?? _tablo.Secili?.Id); }
        finally { _tabloYukleniyor = false; }
        _bilgi.Text = $"{satirlar.Count} sipariş listeleniyor.";
        SecimiGoster();
    }

    private void EylemleriAyarla()
    {
        var siparis = _tablo.Secili;
        bool acik = siparis is not null && siparis.Durum != SiparisDurumu.TeslimEdildi;
        _duzenle.Enabled = _ilerlet.Enabled = _silMenuOgesi.Enabled = acik;
        _dahaFazla.Enabled = acik;
        _ilerlet.Text = siparis?.Durum switch
        {
            SiparisDurumu.Alindi => "Temizliğe al",
            SiparisDurumu.Temizleniyor => "Hazır işaretle",
            SiparisDurumu.Hazir => "Teslim et",
            _ => "Teslim edildi"
        };
        _taslakAl.Enabled = siparis is not null && _taslakIptal is null;
    }

    private void IslemYap(Action islem)
    {
        try
        {
            Bildirim.Kapat();
            islem();
        }
        catch (ValidationException ex) { Bildirim.Goster("Bilgileri kontrol edin", ex.Message); }
        catch (Exception ex)
        {
            UygulamaDosyalari.HatayiKaydet(ex);
            Bildirim.Goster("İşlem tamamlanamadı", "Uygulamayı yeniden açıp tekrar deneyin.", hata: true);
        }
    }

    private static string Para(decimal tutar) => tutar.ToString("C2", Turkce);

    private static ComboBox SecimAlani(string ad) => new()
    {
        Dock = DockStyle.Fill,
        DropDownStyle = ComboBoxStyle.DropDownList,
        FormattingEnabled = true,
        FlatStyle = FlatStyle.Flat,
        BackColor = ClayTheme.Surface,
        ForeColor = ClayTheme.Ink,
        AccessibleName = ad
    };

    private static ClayButton Dugme(string metin, ClayButtonTone ton = ClayButtonTone.Neutral) => new()
    {
        Text = metin,
        Font = DugmeFontu,
        AutoSize = true,
        Compact = true,
        MinimumSize = new Size(0, 34),
        Margin = new Padding(0, 0, 6, 0),
        Tone = ton
    };

    private static Control DurumDugmesi()
    {
#if DEVEXPRESS
        var dugme = new DevExpress.XtraEditors.SimpleButton
        {
            Text = "Durumu ilerlet",
            AutoSize = false,
            MinimumSize = new Size(122, 36),
            Margin = new Padding(0, 0, 0, 6),
            Cursor = Cursors.Hand
        };
        dugme.LookAndFeel.UseDefaultLookAndFeel = false;
        dugme.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
        dugme.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        dugme.Appearance.BackColor = ClayTheme.Accent;
        dugme.Appearance.ForeColor = Color.White;
        dugme.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dugme.Appearance.Options.UseBackColor = true;
        dugme.Appearance.Options.UseForeColor = true;
        dugme.Appearance.Options.UseFont = true;
        dugme.AppearanceHovered.BackColor = ClayTheme.Mix(ClayTheme.Accent, Color.White, 0.10F);
        dugme.AppearanceHovered.ForeColor = Color.White;
        dugme.AppearanceHovered.Options.UseBackColor = true;
        dugme.AppearanceHovered.Options.UseForeColor = true;
        dugme.AppearanceDisabled.BackColor = ClayTheme.Header;
        dugme.AppearanceDisabled.ForeColor = ClayTheme.Muted;
        dugme.AppearanceDisabled.Options.UseBackColor = true;
        dugme.AppearanceDisabled.Options.UseForeColor = true;
#else
        var dugme = Dugme("Durumu ilerlet", ClayButtonTone.Primary);
#endif
        dugme.Name = "siparisDurumButton";
        return dugme;
    }

    private static ClayCard YanKart(string ad, string metin) => new()
    {
        Name = ad,
        Text = metin,
        Dock = DockStyle.Fill,
        Padding = new Padding(15, 44, 15, 12),
        Visible = false
    };

    private static ClayCard AlanCercevesi(Control alan)
    {
        var cerceve = new ClayCard
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(7, 4, 6, 3),
            Margin = new Padding(0, 0, 0, 2)
        };
        alan.Dock = DockStyle.Fill;
        cerceve.Controls.Add(alan);
        return cerceve;
    }

    private static FlowLayoutPanel Dugmeler(params Control[] dugmeler)
    {
        var panel = new ClayFlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = false,
            Margin = Padding.Empty
        };
        panel.Controls.AddRange(dugmeler);
        return panel;
    }

    private static void AlanEkle(TableLayoutPanel panel, int satir, string etiket, Control alan)
    {
        panel.Controls.Add(new Label
        {
            Text = etiket,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = ClayTheme.Muted,
            Font = new Font("Segoe UI", 9F)
        }, 0, satir);
        panel.Controls.Add(AlanCercevesi(alan), 1, satir);
    }

    private static void TamSatir(TableLayoutPanel panel, int satir, Control kontrol)
    {
        panel.Controls.Add(kontrol, 0, satir);
        panel.SetColumnSpan(kontrol, 2);
    }

    private sealed record KalemSecenegi(int? Id, int HizmetId, string Ad, HizmetBirimi Birim,
        decimal BirimFiyat, decimal Miktar)
    {
        public decimal Tutar => decimal.Round(BirimFiyat * Miktar, 2, MidpointRounding.AwayFromZero);
    }

    private sealed record DetayKalemi(string Ad, string Miktar, string Fiyat)
    {
        public override string ToString() => $"{Ad}, {Miktar}, {Fiyat}";
    }

    private sealed class MiktarKutusu : NumericUpDown
    {
        private string? _hamMetin;
        private bool _programatikGuncelleme;

        public string? HamMetin => _hamMetin;

        public void DegeriAyarla(decimal deger)
        {
            _programatikGuncelleme = true;
            try
            {
                _hamMetin = null;
                Value = Math.Clamp(deger, Minimum, Maximum);
                UpdateEditText();
            }
            finally { _programatikGuncelleme = false; }
        }

        public void HamMetniTemizle() => _hamMetin = null;

        public override void UpButton()
        {
            _hamMetin = null;
            base.UpButton();
        }

        public override void DownButton()
        {
            _hamMetin = null;
            base.DownButton();
        }

        protected override void OnValueChanged(EventArgs e)
        {
            if (!_programatikGuncelleme) _hamMetin = null;
            base.OnValueChanged(e);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            if (!_programatikGuncelleme) _hamMetin = Text;
            base.OnTextChanged(e);
        }

        protected override void ValidateEditText()
        {
            string ham = Text.Trim();
            if (DecimalPlaces == 0 && (ham.Contains(',') || ham.Contains('.')))
            {
                _hamMetin = ham;
                UserEdit = false;
                return;
            }
            _hamMetin = null;
            base.ValidateEditText();
        }
    }
}
