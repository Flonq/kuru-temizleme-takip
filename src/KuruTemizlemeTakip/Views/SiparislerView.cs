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
    private readonly IMusteriService _musteriler;
    private readonly IHizmetService _hizmetler;
    private readonly ISiparisService _siparisler;
    private readonly IBildirimTaslagiService _taslaklar;
    private readonly SiparisTablosu _tablo = new() { Dock = DockStyle.Fill, Name = "siparisTablosu" };
    private readonly ComboBox _musteri = SecimAlani("Müşteri");
    private readonly ComboBox _hizmet = SecimAlani("Hizmet");
    private readonly ComboBox _durum = SecimAlani("Durum filtresi");
    private readonly TextBox _arama = new() { Name = "siparisArama", Dock = DockStyle.Fill,
        PlaceholderText = "Sipariş no veya müşteri adı", AccessibleName = "Sipariş ara" };
    private readonly DateTimePicker _teslim = new() { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Short,
        AccessibleName = "Planlanan teslim" };
    private readonly NumericUpDown _miktar = new() { Dock = DockStyle.Fill, DecimalPlaces = 3,
        Minimum = 0.001m, Maximum = 9999m, Value = 1m, AccessibleName = "Miktar" };
    private readonly TextBox _not = new() { Dock = DockStyle.Fill, MaxLength = 500, AccessibleName = "Sipariş notu" };
    private readonly ListBox _kalemListesi = new() { Dock = DockStyle.Fill, AccessibleName = "Sipariş kalemleri",
        IntegralHeight = false };
    private readonly Label _toplam = new() { AutoSize = true, ForeColor = ClayTheme.Ink, Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft };
    private readonly Label _bilgi = new() { Dock = DockStyle.Fill, ForeColor = ClayTheme.Muted,
        TextAlign = ContentAlignment.MiddleLeft };
    private readonly ClayCard _editor = new() { Text = "Yeni sipariş", Dock = DockStyle.Fill,
        Padding = new Padding(21, 57, 26, 25) };
    private readonly ClayCard _taslakPaneli = new() { Text = "AI mesaj taslağı", Dock = DockStyle.Fill,
        Padding = new Padding(21, 57, 26, 25), Visible = false };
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
    private List<Siparis> _liste = [];
    private int? _duzenlenen;
    private bool _hazir;
    private bool _saltOkunur;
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

        _duzenle = TabloDugmesi("Siparişi aç", (_, _) => SecileniAc());
        _ilerlet = TabloDugmesi("Durumu ilerlet", (_, _) => DurumuIlerlet());
        _sildir = TabloDugmesi("Sil", (_, _) => SilmeyiOnaylat());
        _taslakAl = TabloDugmesi("AI mesaj taslağı", async (_, _) => await TaslakOlusturAsync());
        ArayuzuOlustur();
        _tablo.SecimDegisti += (_, _) => EylemleriAyarla();
        _arama.TextChanged += (_, _) => ListeyiFiltrele();
        _durum.SelectedIndexChanged += (_, _) => ListeyiFiltrele();
        _kaydet.Click += (_, _) => IslemYap(SiparisiKaydet);
        Bildirim.DurumDegisti += (_, _) => _bilgi.Visible = !Bildirim.Acik;
        Disposed += (_, _) => _taslakIptal?.Cancel();
        FormuTemizle();
        EylemleriAyarla();
    }

    public ClayNotice Bildirim { get; } = new() { Dock = DockStyle.Fill };
    public IButtonControl? KaydetDugmesi => _editor.Visible ? _kaydet : null;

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
        _kaydet.Enabled = !_saltOkunur && _musteri.Items.Count > 0;
        if (_musteri.Items.Count == 0 || _hizmet.Items.Count == 0)
            _bilgi.Text = "Yeni sipariş için önce bir müşteri ve aktif hizmet ekleyin.";
    });

    private void ArayuzuOlustur()
    {
        var ana = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(24, 8, 24, 14),
            ColumnCount = 1, RowCount = 3 };
        ana.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        ana.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
        ana.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var baslik = new Label { Text = "Siparişler", AutoSize = true,
            Font = new Font("Segoe UI", 22F, FontStyle.Bold), ForeColor = ClayTheme.Ink };
        ana.Controls.Add(baslik, 0, 0);
        var bildirimBolumu = new Panel { Dock = DockStyle.Fill };
        bildirimBolumu.Controls.Add(_bilgi);
        bildirimBolumu.Controls.Add(Bildirim);
        ana.Controls.Add(bildirimBolumu, 0, 1);

        var govde = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39));
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 61));
        var sol = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 12, 0) };
        sol.Controls.Add(_editor);
        sol.Controls.Add(_taslakPaneli);
        govde.Controls.Add(sol, 0, 0);

        var liste = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        liste.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        liste.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        liste.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var filtre = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        filtre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
        filtre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        _durum.Items.AddRange(["Tüm durumlar", "Alındı", "Temizleniyor", "Hazır", "Teslim edildi"]);
        _durum.SelectedIndex = 0;
        filtre.Controls.Add(_arama, 0, 0);
        filtre.Controls.Add(_durum, 1, 0);
        liste.Controls.Add(filtre, 0, 0);
        liste.Controls.Add(_tablo, 0, 1);
        liste.Controls.Add(Dugmeler(_duzenle, _ilerlet, _sildir, _taslakAl), 0, 2);
        govde.Controls.Add(liste, 1, 0);
        ana.Controls.Add(govde, 0, 2);
        Controls.Add(ana);

        _musteri.DisplayMember = nameof(Musteri.AdSoyad);
        _musteri.ValueMember = nameof(Musteri.Id);
        _hizmet.DisplayMember = nameof(Hizmet.Ad);
        _hizmet.ValueMember = nameof(Hizmet.Id);
        _hizmet.Format += (_, e) =>
        {
            if (e.ListItem is Hizmet h) e.Value = $"{h.Ad} · {h.BirimAdi} · {Para(h.BirimFiyat)}";
        };
        var form = new ClayTableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 9 };
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (int yukseklik in new[] { 34, 34, 34, 34, 34, 48 }) form.RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik));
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
        TamSatir(form, 6, _kalemListesi);
        TamSatir(form, 7, _toplam);
        var yeni = Dugme("Yeni sipariş");
        yeni.Click += (_, _) => FormuTemizle();
        TamSatir(form, 8, Dugmeler(_kaydet, yeni));
        _editor.Controls.Add(form);

        var taslakYerlesim = new ClayTableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        taslakYerlesim.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        taslakYerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        taslakYerlesim.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        taslakYerlesim.Controls.Add(new Label { Text = "Müşteriye iletmeden önce taslağı kontrol edin.",
            AutoSize = true, Margin = new Padding(3, 0, 3, 10) }, 0, 0);
        taslakYerlesim.Controls.Add(_taslak, 0, 1);
        var kopyala = Dugme("Kopyala", ClayButtonTone.Primary);
        kopyala.Click += (_, _) => IslemYap(() =>
        {
            if (string.IsNullOrWhiteSpace(_taslak.Text)) return;
            Clipboard.SetText(_taslak.Text);
            _bilgi.Text = "Mesaj taslağı kopyalandı.";
        });
        var geri = Dugme("Sipariş formuna dön");
        geri.Click += (_, _) =>
        {
            _taslakIptal?.Cancel();
            _taslakPaneli.Hide();
            _editor.Show();
            VarsayilanDugmeDegisti?.Invoke(this, EventArgs.Empty);
        };
        taslakYerlesim.Controls.Add(Dugmeler(kopyala, geri), 0, 2);
        _taslakPaneli.Controls.Add(taslakYerlesim);
    }

    public event EventHandler? VarsayilanDugmeDegisti;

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
        _bilgi.Text = $"#{id} numaralı sipariş kaydedildi.";
    }

    private void FormuTemizle()
    {
        _duzenlenen = null;
        _editor.Text = "Yeni sipariş";
        FormErisiminiAyarla(saltOkunur: false);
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
        if (_tablo.Secili is not { } siparis) return;
        _taslakIptal?.Cancel();
        _taslakPaneli.Hide();
        _editor.Show();
        VarsayilanDugmeDegisti?.Invoke(this, EventArgs.Empty);
        _duzenlenen = siparis.Id;
        bool teslimEdildi = siparis.Durum == SiparisDurumu.TeslimEdildi;
        _editor.Text = teslimEdildi ? $"Teslim edildi · #{siparis.Id}" : $"Sipariş düzenle · #{siparis.Id}";
        FormErisiminiAyarla(teslimEdildi);
        _musteri.SelectedValue = siparis.MusteriId;
        _teslim.Value = siparis.TeslimTarihi.ToDateTime(TimeOnly.MinValue);
        _not.Text = siparis.Not;
        _kalemler.Clear();
        _kalemler.AddRange(siparis.Kalemler.Select(k => new KalemSecenegi(
            k.Id, k.HizmetId, k.HizmetAdi, k.Birim, k.BirimFiyat, k.Miktar)));
        KalemleriGoster();
    }

    private void FormErisiminiAyarla(bool saltOkunur)
    {
        _saltOkunur = saltOkunur;
        foreach (Control alan in new Control[] { _musteri, _teslim, _hizmet, _miktar, _ekle, _miktariGuncelle, _cikar })
            alan.Enabled = !saltOkunur;
        _not.ReadOnly = saltOkunur;
        _kaydet.Enabled = !saltOkunur && _musteri.Items.Count > 0;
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
        _taslakPaneli.Text = $"AI mesaj taslağı · #{siparis.Id}";
        _taslak.Clear();
        _editor.Hide();
        _taslakPaneli.Show();
        VarsayilanDugmeDegisti?.Invoke(this, EventArgs.Empty);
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
        int durum = _durum.SelectedIndex;
        var satirlar = _liste.Where(s => (durum <= 0 || (int)s.Durum == durum) &&
            (arama.Length == 0 || s.Id.ToString(CultureInfo.InvariantCulture) == arama ||
             Turkce.CompareInfo.IndexOf(s.Musteri.AdSoyad, arama, CompareOptions.IgnoreCase) >= 0)).ToList();
        _tablo.Doldur(satirlar, secim ?? _tablo.Secili?.Id);
        _bilgi.Text = $"{satirlar.Count} sipariş listeleniyor.";
        EylemleriAyarla();
    }

    private void EylemleriAyarla()
    {
        var siparis = _tablo.Secili;
        bool acik = siparis is not null && siparis.Durum != SiparisDurumu.TeslimEdildi;
        _duzenle.Enabled = siparis is not null;
        _ilerlet.Enabled = _sildir.Enabled = acik;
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
        Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, FormattingEnabled = true, AccessibleName = ad
    };

    private static ClayButton Dugme(string metin, ClayButtonTone ton = ClayButtonTone.Neutral) => new()
    {
        Text = metin, Font = DugmeFontu, AutoSize = true, Compact = true,
        MinimumSize = new Size(TextRenderer.MeasureText(metin, DugmeFontu).Width + 48, 42),
        Margin = Padding.Empty, Tone = ton
    };

    private static Control TabloDugmesi(string metin, EventHandler tiklama)
    {
#if DEVEXPRESS
        var dugme = new DevExpress.XtraEditors.SimpleButton { Text = metin, AutoSize = true,
            MinimumSize = new Size(86, 42) };
#else
        var dugme = Dugme(metin);
#endif
        dugme.Click += tiklama;
        return dugme;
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
        panel.Controls.Add(alan, 1, satir);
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
}
