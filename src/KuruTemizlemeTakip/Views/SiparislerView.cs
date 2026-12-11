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
    private static readonly Font DugmeFontu = new("Segoe UI", 9.5F, FontStyle.Bold);
    private static readonly Font ToplamFontu = new("Segoe UI", 14F, FontStyle.Bold);
    private readonly IMusteriService _musteriler;
    private readonly IHizmetService _hizmetler;
    private readonly ISiparisService _siparisler;
    private readonly IBildirimTaslagiService _taslaklar;
    private readonly SiparisTablosu _tablo = new() { Dock = DockStyle.Fill, Name = "siparisTablosu" };
    private readonly ComboBox _musteri = SecimAlani("Müşteri");
    private readonly ComboBox _hizmet = SecimAlani("Hizmet");
    private readonly ComboBox _durum = SecimAlani("Durum filtresi");
    private readonly ClayTextBox _arama = new() { Name = "siparisArama", Dock = DockStyle.Fill,
        AccessibleName = "Sipariş numarası veya müşteri adı",
        Margin = new Padding(0, 0, 10, 0) };
    private readonly DateTimePicker _teslim = new() { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Short,
        AccessibleName = "Planlanan teslim" };
    private readonly NumericUpDown _miktar = new() { Dock = DockStyle.Fill, DecimalPlaces = 3,
        Minimum = 0.001m, Maximum = 9999m, Value = 1m, BorderStyle = BorderStyle.None, AccessibleName = "Miktar" };
    private readonly TextBox _not = new() { Dock = DockStyle.Fill, MaxLength = 500, BorderStyle = BorderStyle.None,
        AccessibleName = "Sipariş notu" };
    private readonly ListBox _kalemListesi = new() { Dock = DockStyle.Fill, AccessibleName = "Sipariş kalemleri",
        IntegralHeight = false, BorderStyle = BorderStyle.None };
    private readonly Label _toplam = new() { AutoSize = true, ForeColor = ClayTheme.Ink, Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft };
    private readonly Label _bilgi = new() { Dock = DockStyle.Fill, ForeColor = ClayTheme.Muted,
        TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(0, 0, 0, 4) };
    private readonly ClayCard _editor = YanKart("siparisFormu", "Yeni sipariş");
    private readonly ClayCard _detay = YanKart("siparisDetayi", "Sipariş");
    private readonly ClayCard _taslakPaneli = YanKart("mesajTaslagi", "Mesaj taslağı");
    private readonly TableLayoutPanel _govde = new() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1,
        Margin = Padding.Empty };
    private readonly Panel _yanPanel = new() { Dock = DockStyle.Fill, Margin = Padding.Empty, Visible = false };
    private readonly ClayTableLayoutPanel _detayYerlesimi = new() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 9 };
    private readonly Label _detayMusteri = new() { Dock = DockStyle.Fill, Font = ToplamFontu,
        ForeColor = ClayTheme.Ink, AutoEllipsis = true, Margin = Padding.Empty };
    private readonly Label _detayDurum = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
        Padding = new Padding(9, 0, 6, 0), Margin = new Padding(0, 0, 0, 3) };
    private readonly Label _detayTeslim = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
        ForeColor = ClayTheme.Muted, Margin = Padding.Empty };
    private readonly Label _detayToplam = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight,
        ForeColor = ClayTheme.Accent, Font = ToplamFontu, Margin = Padding.Empty };
    private readonly ListBox _detayKalemleri = new() { Dock = DockStyle.Fill, BorderStyle = BorderStyle.None,
        BackColor = ClayTheme.Surface, IntegralHeight = false, DrawMode = DrawMode.OwnerDrawFixed,
        AccessibleName = "Kayıtlı hizmet kalemleri", Margin = Padding.Empty };
    private readonly Label _detayNotu = new() { Dock = DockStyle.Fill, ForeColor = ClayTheme.Muted,
        AutoEllipsis = true, TextAlign = ContentAlignment.MiddleLeft, Margin = Padding.Empty };
    private readonly ToolTip _notIpuclari = new();
    private readonly ClayButton _yeni = Dugme("Yeni sipariş", ClayButtonTone.Primary);
    private readonly TextBox _taslak = new() { Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Vertical,
        AccessibleName = "Müşteri mesajı taslağı" };
    private readonly ClayButton _kaydet = Dugme("Kaydet", ClayButtonTone.Primary);
    private readonly ClayButton _ekle = Dugme("Ekle");
    private readonly ClayButton _miktariGuncelle = Dugme("Miktarı değiştir");
    private readonly ClayButton _cikar = Dugme("Çıkar");
    private readonly Control _duzenle;
    private readonly Control _ilerlet;
    private readonly Control _sildir;
    private readonly Control _taslakAl;
    private readonly List<KalemSecenegi> _kalemler = [];
    private Control? _acikPanel;
    private List<Siparis> _liste = [];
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
        _duzenle.Click += (_, _) => SecileniAc();
        _ilerlet = DurumDugmesi();
        _ilerlet.Click += (_, _) => DurumuIlerlet();
        _sildir = Dugme("Sil", ClayButtonTone.Danger);
        _sildir.Click += (_, _) => SilmeyiOnaylat();
        _taslakAl = Dugme("Mesaj taslağı");
        _taslakAl.Click += async (_, _) => await TaslakOlusturAsync();
        ArayuzuOlustur();
        _tablo.SecimDegisti += (_, _) =>
        {
            if (!_tabloYukleniyor) SecimiGoster();
        };
        _arama.TextChanged += (_, _) => ListeyiFiltrele();
        _durum.SelectedIndexChanged += (_, _) => ListeyiFiltrele();
        _kaydet.Click += (_, _) => IslemYap(SiparisiKaydet);
        _yeni.Click += (_, _) =>
        {
            _taslakIptal?.Cancel();
            Bildirim.Kapat();
            FormuTemizle();
            PaneliGoster(_editor);
            _musteri.Focus();
        };
        Bildirim.DurumDegisti += (_, _) => _bilgi.Visible = !Bildirim.Acik;
        Disposed += (_, _) =>
        {
            _taslakIptal?.Cancel();
            _notIpuclari.Dispose();
        };
        FormuTemizle();
        EylemleriAyarla();
    }

    public ClayNotice Bildirim { get; } = new() { Dock = DockStyle.Fill };
    public IButtonControl? KaydetDugmesi => _acikPanel == _editor && _kaydet.Enabled ? _kaydet : null;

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
        KayitlariYukle(_tablo.Secili?.Id);
        _kaydet.Enabled = _musteri.Items.Count > 0;
        VarsayilanDugmeDegisti?.Invoke(this, EventArgs.Empty);
        if (_musteri.Items.Count == 0 || _hizmet.Items.Count == 0)
            _bilgi.Text = "Yeni sipariş için önce bir müşteri ve aktif hizmet ekleyin.";
    });

    private void ArayuzuOlustur()
    {
        var ana = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(28, 22, 28, 24),
            ColumnCount = 1, RowCount = 3 };
        ana.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
        ana.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        ana.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var baslikAlani = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1,
            Margin = Padding.Empty };
        baslikAlani.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        baslikAlani.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        baslikAlani.Controls.Add(new Label { Text = "Siparişler", AutoSize = true, Font = ClayTheme.BaslikFontu,
            ForeColor = ClayTheme.Ink, Margin = Padding.Empty }, 0, 0);
        _yeni.Name = "yeniSiparisButton";
        _yeni.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        baslikAlani.Controls.Add(_yeni, 1, 0);
        ana.Controls.Add(baslikAlani, 0, 0);
        var bildirimBolumu = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 8) };
        bildirimBolumu.Controls.Add(_bilgi);
        bildirimBolumu.Controls.Add(Bildirim);
        ana.Controls.Add(bildirimBolumu, 0, 1);

        _govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        _govde.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 0));
        _yanPanel.Controls.Add(_detay);
        _yanPanel.Controls.Add(_editor);
        _yanPanel.Controls.Add(_taslakPaneli);
        _govde.Controls.Add(_yanPanel, 1, 0);

        var cerceve = new ClayCard { Dock = DockStyle.Fill, Padding = new Padding(1), Margin = Padding.Empty };
        var liste = new ClayTableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        liste.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
        liste.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var filtre = new ClayTableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2,
            Padding = new Padding(12, 8, 12, 8), Margin = Padding.Empty };
        filtre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        filtre.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 158));
        filtre.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        filtre.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        _durum.Items.AddRange(["Tüm durumlar", "Alındı", "Temizleniyor", "Hazır", "Teslim edildi"]);
        _durum.SelectedIndex = 0;
        filtre.Controls.Add(new Label { Text = "Sipariş no veya müşteri adı", AutoSize = true,
            Font = DugmeFontu, ForeColor = ClayTheme.Muted, Margin = Padding.Empty }, 0, 0);
        filtre.Controls.Add(new Label { Text = "Durum", AutoSize = true,
            Font = DugmeFontu, ForeColor = ClayTheme.Muted, Margin = Padding.Empty }, 1, 0);
        filtre.Controls.Add(_arama, 0, 1);
        var durumCercevesi = AlanCercevesi(_durum);
        durumCercevesi.Margin = Padding.Empty;
        filtre.Controls.Add(durumCercevesi, 1, 1);
        liste.Controls.Add(filtre, 0, 0);
        _tablo.Margin = Padding.Empty;
        liste.Controls.Add(_tablo, 0, 1);
        cerceve.Controls.Add(liste);
        _govde.Controls.Add(cerceve, 0, 0);
        ana.Controls.Add(_govde, 0, 2);
        Controls.Add(ana);

        DetayiOlustur();
        _musteri.DisplayMember = nameof(Musteri.AdSoyad);
        _musteri.ValueMember = nameof(Musteri.Id);
        _hizmet.DisplayMember = nameof(Hizmet.Ad);
        _hizmet.ValueMember = nameof(Hizmet.Id);
        _hizmet.Format += (_, e) =>
        {
            if (e.ListItem is Hizmet h) e.Value = $"{h.Ad} · {h.BirimAdi} · {Para(h.BirimFiyat)}";
        };
        var form = new ClayTableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 9 };
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 91));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (int yukseklik in new[] { 37, 37, 37, 37, 37, 44 }) form.RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik));
        form.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        form.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        AlanEkle(form, 0, "Müşteri", _musteri);
        AlanEkle(form, 1, "Teslim tarihi", _teslim);
        AlanEkle(form, 2, "Not", _not);
        AlanEkle(form, 3, "Hizmet", _hizmet);
        AlanEkle(form, 4, "Miktar", _miktar);
        _ekle.Click += (_, _) => IslemYap(KalemEkle);
        _miktariGuncelle.Click += (_, _) => IslemYap(() =>
        {
            int indeks = _kalemListesi.SelectedIndex;
            if (indeks < 0) throw new ValidationException("Miktarını değiştireceğiniz kalemi listeden seçin.");
            var kalem = _kalemler[indeks];
            SiparisKalemi.MiktariDogrula(kalem.Birim, _miktar.Value);
            _kalemler[indeks] = kalem with { Miktar = _miktar.Value };
            KalemleriGoster();
            _kalemListesi.SelectedIndex = indeks;
        });
        _kalemListesi.SelectedIndexChanged += (_, _) =>
        {
            if (_kalemListesi.SelectedIndex >= 0)
                _miktar.Value = _kalemler[_kalemListesi.SelectedIndex].Miktar;
        };
        _cikar.Click += (_, _) =>
        {
            if (_kalemListesi.SelectedIndex < 0) return;
            _kalemler.RemoveAt(_kalemListesi.SelectedIndex);
            KalemleriGoster();
        };
        TamSatir(form, 5, Dugmeler(_ekle, _miktariGuncelle, _cikar));
        TamSatir(form, 6, AlanCercevesi(_kalemListesi));
        TamSatir(form, 7, _toplam);
        var vazgec = Dugme("Vazgeç");
        vazgec.Click += (_, _) =>
        {
            FormuTemizle();
            PaneliGoster(_tablo.Secili is null ? null : _detay);
            SecimiGoster();
        };
        TamSatir(form, 8, Dugmeler(_kaydet, vazgec));
        _editor.Controls.Add(form);

        var taslakYerlesim = new ClayTableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        taslakYerlesim.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        taslakYerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        taslakYerlesim.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        taslakYerlesim.Controls.Add(new Label { Text = "Müşteriye iletmeden önce taslağı kontrol edin.",
            AutoSize = true, Margin = new Padding(3, 0, 3, 10) }, 0, 0);
        _taslak.BorderStyle = BorderStyle.None;
        taslakYerlesim.Controls.Add(AlanCercevesi(_taslak), 0, 1);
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
        taslakYerlesim.Controls.Add(Dugmeler(kopyala, geri), 0, 2);
        _taslakPaneli.Controls.Add(taslakYerlesim);
    }

    private void DetayiOlustur()
    {
        var yerlesim = _detayYerlesimi;
        _detay.Dock = DockStyle.Top;
        _yanPanel.Resize += (_, _) => DetayBoyutunuAyarla();
        foreach (int yukseklik in new[] { 32, 31, 36, 28 })
            yerlesim.RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik));
        yerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        foreach (int yukseklik in new[] { 28, 46, 44, 40 })
            yerlesim.RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik));

        yerlesim.Controls.Add(_detayMusteri, 0, 0);
        yerlesim.Controls.Add(_detayDurum, 0, 1);
        yerlesim.Controls.Add(_detayTeslim, 0, 2);
        yerlesim.Controls.Add(new Label { Text = "Hizmet kalemleri", Font = DugmeFontu,
            Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Margin = Padding.Empty }, 0, 3);
        _detayKalemleri.DrawItem += DetayKaleminiCiz;
        _detayKalemleri.HandleCreated += (_, _) => DetaySatirYuksekliginiAyarla();
        _detayKalemleri.DpiChangedAfterParent += (_, _) => DetaySatirYuksekliginiAyarla();
        yerlesim.Controls.Add(_detayKalemleri, 0, 4);
        yerlesim.Controls.Add(_detayNotu, 0, 5);

        var toplamAlan = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1,
            BackColor = ClayTheme.Header, Margin = new Padding(0, 0, 0, 8), Padding = new Padding(10, 0, 10, 0) };
        toplamAlan.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        toplamAlan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        toplamAlan.Controls.Add(new Label { Text = "Toplam", AutoSize = true, Anchor = AnchorStyles.Left,
            Font = DugmeFontu, Margin = Padding.Empty }, 0, 0);
        toplamAlan.Controls.Add(_detayToplam, 1, 0);
        yerlesim.Controls.Add(toplamAlan, 0, 6);
        var kapat = Dugme("Kapat");
        kapat.Click += (_, _) =>
        {
            _tablo.SecimiTemizle();
            PaneliGoster(null);
        };
        yerlesim.Controls.Add(Dugmeler(_ilerlet, _duzenle, _sildir), 0, 7);
        yerlesim.Controls.Add(Dugmeler(_taslakAl, kapat), 0, 8);
        _detay.Controls.Add(yerlesim);
    }

    private void DetaySatirYuksekliginiAyarla()
    {
        _detayKalemleri.ItemHeight = (int)Math.Round(38 * _detayKalemleri.DeviceDpi / 96F);
        DetayBoyutunuAyarla();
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
        TextRenderer.DrawText(e.Graphics, kalem.Miktar, DugmeFontu, miktarAlani, ClayTheme.Muted, duzen);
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
        _govde.ColumnStyles[1].Width = panel is null ? 0 : 348 * DeviceDpi / 96F;
        _yanPanel.Margin = panel is null ? Padding.Empty : new Padding((int)(16 * DeviceDpi / 96F), 0, 0, 0);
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
        _detay.Text = $"Sipariş #{siparis.Id:D4}";
        _detayMusteri.Text = siparis.Musteri.AdSoyad;
        _detayDurum.Text = siparis.DurumAdi;
        (_detayDurum.BackColor, _detayDurum.ForeColor) = SiparisTablosu.DurumRenkleri(siparis.Durum);
        _detayTeslim.Text = $"Planlanan teslim   {siparis.TeslimTarihi:dd.MM.yyyy}";
        _detayNotu.Text = siparis.Not.Length == 0 ? string.Empty : $"Not   {siparis.Not}";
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
        var kalem = new SiparisKalemi(hizmet, _miktar.Value);
        _kalemler.Add(new KalemSecenegi(null, kalem.HizmetId, kalem.HizmetAdi, kalem.Birim, kalem.BirimFiyat, kalem.Miktar));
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
        _durum.SelectedIndex = 0;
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
        _miktar.Value = 1;
        _kalemler.Clear();
        KalemleriGoster();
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
        PaneliGoster(_taslakPaneli);
        Bildirim.Kapat();
        _bilgi.Text = "Yerel model mesaj taslağını hazırlıyor…";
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
            if (!IsDisposed) EylemleriAyarla();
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
        int durum = _durum.SelectedIndex;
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
        _duzenle.Enabled = _ilerlet.Enabled = _sildir.Enabled = acik;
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
        Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, FormattingEnabled = true,
        FlatStyle = FlatStyle.Flat, BackColor = ClayTheme.Surface, ForeColor = ClayTheme.Ink, AccessibleName = ad
    };

    private static ClayButton Dugme(string metin, ClayButtonTone ton = ClayButtonTone.Neutral) => new()
    {
        Text = metin, Font = DugmeFontu, AutoSize = true, Compact = true,
        MinimumSize = new Size(0, 35), Margin = new Padding(0, 0, 7, 0), Tone = ton
    };

    private static Control DurumDugmesi()
    {
#if DEVEXPRESS
        var dugme = new DevExpress.XtraEditors.SimpleButton { Text = "Durumu ilerlet", AutoSize = true,
            MinimumSize = new Size(122, 35), Margin = new Padding(0, 0, 7, 0) };
        dugme.Appearance.BackColor = ClayTheme.Accent;
        dugme.Appearance.ForeColor = Color.White;
        dugme.Appearance.Font = DugmeFontu;
#else
        var dugme = Dugme("Durumu ilerlet", ClayButtonTone.Primary);
#endif
        dugme.Name = "siparisDurumButton";
        return dugme;
    }

    private static ClayCard YanKart(string ad, string metin) => new()
    {
        Name = ad, Text = metin, Dock = DockStyle.Fill, Padding = new Padding(16, 49, 16, 13), Visible = false
    };

    private static ClayCard AlanCercevesi(Control alan)
    {
        var cerceve = new ClayCard { Dock = DockStyle.Fill, Padding = new Padding(7, 5, 6, 4),
            Margin = new Padding(0, 0, 0, 3) };
        alan.Dock = DockStyle.Fill;
        cerceve.Controls.Add(alan);
        return cerceve;
    }

    private static FlowLayoutPanel Dugmeler(params Control[] dugmeler)
    {
        var panel = new ClayFlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = false,
            Margin = Padding.Empty };
        panel.Controls.AddRange(dugmeler);
        return panel;
    }

    private static void AlanEkle(TableLayoutPanel panel, int satir, string etiket, Control alan)
    {
        panel.Controls.Add(new Label { Text = etiket, Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft, ForeColor = ClayTheme.Ink }, 0, satir);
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
}
