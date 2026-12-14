using KuruTemizlemeTakip.Models;
using KuruTemizlemeTakip.UI;

namespace KuruTemizlemeTakip;

partial class AnaForm
{
    private TableLayoutPanel anaYerlesim;
    private Label[] ozetDegerleri;
    private ClayButton anaSayfaMenuButton;
    private ClayButton musterilerMenuButton;
    private ClayButton hizmetlerMenuButton;
    private ClayButton siparislerMenuButton;
    private ClayButton anaYeniSiparisButton;
    private ClayButton anaSiparisleriGorButton;
    private Panel baslikSeridi;
    private Button pencereKucultButton;
    private Button tamEkranButton;
    private Button pencereKapatButton;
    private Panel icerikPanel;

    private void InitializeComponent()
    {
        SuspendLayout();

        var kok = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = Padding.Empty,
            Padding = new Padding(1),
            BackColor = ClayTheme.SidebarLine
        };
        kok.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        kok.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        kok.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        baslikSeridi = BaslikSeridiniOlustur();
        kok.Controls.Add(baslikSeridi, 0, 0);

        var pencere = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            Margin = Padding.Empty,
            BackColor = ClayTheme.Canvas
        };
        pencere.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 174));
        pencere.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 1));
        pencere.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        pencere.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var menu = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = ClayTheme.Sidebar,
            Padding = new Padding(12, 16, 12, 16),
            Margin = Padding.Empty,
            ColumnCount = 1,
            RowCount = 7
        };
        menu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        menu.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        menu.RowStyles.Add(new RowStyle(SizeType.Absolute, 14));
        for (int i = 0; i < 4; i++) menu.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        menu.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var marka = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = ClayTheme.Sidebar
        };
        marka.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42));
        marka.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        marka.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var logoPanel = new Panel
        {
            Name = "menuLogoPanel",
            Dock = DockStyle.Fill,
            BackColor = ClayTheme.Sidebar,
            Margin = new Padding(0, 4, 4, 4)
        };
        logoPanel.Paint += (_, e) => ClayLogo.Ciz(e.Graphics, logoPanel.ClientRectangle);
        marka.Controls.Add(logoPanel, 0, 0);
        marka.Controls.Add(new Label
        {
            Text = "Kuru Temizleme\nTakip",
            Dock = DockStyle.Fill,
            ForeColor = Color.White,
            BackColor = ClayTheme.Sidebar,
            AutoSize = false,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(4, 0, 0, 0),
            AccessibleName = "Kuru Temizleme Takip"
        }, 1, 0);
        menu.Controls.Add(marka, 0, 0);
        menu.Controls.Add(new Panel
        {
            Dock = DockStyle.Top,
            Height = 1,
            BackColor = ClayTheme.SidebarLine,
            Margin = new Padding(2, 4, 2, 8)
        }, 0, 1);

        anaSayfaMenuButton = MenuDugmesi("anaSayfaMenuButton", "Ana sayfa", ClayNavIcon.Overview, AnaSayfaButton_Click);
        siparislerMenuButton = MenuDugmesi("siparislerMenuButton", "Siparişler", ClayNavIcon.Orders, SiparislerButton_Click);
        musterilerMenuButton = MenuDugmesi("musterilerMenuButton", "Müşteriler", ClayNavIcon.Customers, MusterilerButton_Click);
        hizmetlerMenuButton = MenuDugmesi("hizmetlerMenuButton", "Hizmetler", ClayNavIcon.Services, HizmetlerButton_Click);
        menu.Controls.Add(anaSayfaMenuButton, 0, 2);
        menu.Controls.Add(siparislerMenuButton, 0, 3);
        menu.Controls.Add(musterilerMenuButton, 0, 4);
        menu.Controls.Add(hizmetlerMenuButton, 0, 5);

        icerikPanel = new Panel
        {
            Name = "icerikPanel",
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            BackColor = ClayTheme.Canvas,
            AutoScroll = false
        };
        icerikPanel.Resize += IcerikPanel_Resize;
        anaYerlesim = AnaSayfayiOlustur();
        anaYerlesim.Visible = false;
        icerikPanel.Controls.Add(anaYerlesim);

        pencere.Controls.Add(menu, 0, 0);
        pencere.Controls.Add(new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty, BackColor = ClayTheme.SidebarLine }, 1, 0);
        pencere.Controls.Add(icerikPanel, 2, 0);
        kok.Controls.Add(pencere, 0, 1);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.None;
        BackColor = ClayTheme.Canvas;
        ForeColor = ClayTheme.Ink;
        ClientSize = new Size(1280, 800);
        MinimumSize = new Size(1100, 680);
        Font = new Font("Segoe UI", 10F);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Kuru Temizleme Takip";
        Name = "AnaForm";
        Controls.Add(kok);
        ResumeLayout(true);
    }

    private Panel BaslikSeridiniOlustur()
    {
        var serit = new Panel
        {
            Name = "baslikSeridi",
            Dock = DockStyle.Fill,
            BackColor = ClayTheme.Sidebar,
            Margin = Padding.Empty,
            Padding = new Padding(12, 0, 0, 0)
        };
        var duzen = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            BackColor = ClayTheme.Sidebar,
            Margin = Padding.Empty
        };
        duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44));
        duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44));
        duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 46));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var baslik = new Label
        {
            Name = "pencereBaslikLabel",
            Text = "Kuru Temizleme Takip",
            Dock = DockStyle.Fill,
            ForeColor = ClayTheme.SidebarInk,
            BackColor = ClayTheme.Sidebar,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = Padding.Empty
        };
        SuruklemeBagla(serit);
        SuruklemeBagla(duzen);
        SuruklemeBagla(baslik);

        pencereKucultButton = PencereDugmesi("pencereKucultButton", "—", "Simge durumuna küçült", false);
        pencereKucultButton.Click += (_, _) => WindowState = FormWindowState.Minimized;

        tamEkranButton = PencereDugmesi("tamEkranButton", "□", "Tam ekran", false);
        tamEkranButton.Click += (_, _) => TamEkraniDegistir();

        pencereKapatButton = PencereDugmesi("pencereKapatButton", "×", "Kapat", true);
        pencereKapatButton.Click += (_, _) => Close();

        duzen.Controls.Add(baslik, 0, 0);
        duzen.Controls.Add(pencereKucultButton, 1, 0);
        duzen.Controls.Add(tamEkranButton, 2, 0);
        duzen.Controls.Add(pencereKapatButton, 3, 0);
        serit.Controls.Add(duzen);
        return serit;
    }

    private static Button PencereDugmesi(string ad, string metin, string erisilebilirAd, bool kapat)
    {
        var dugme = new Button
        {
            Name = ad,
            Text = metin,
            AccessibleName = erisilebilirAd,
            Dock = DockStyle.Fill,
            FlatStyle = FlatStyle.Flat,
            BackColor = ClayTheme.Sidebar,
            ForeColor = ClayTheme.SidebarInk,
            Font = new Font("Segoe UI", kapat ? 11.5F : 9.5F, FontStyle.Regular),
            Margin = Padding.Empty,
            TabStop = false,
            Cursor = Cursors.Hand
        };
        dugme.FlatAppearance.BorderSize = 0;
        dugme.FlatAppearance.MouseOverBackColor = kapat ? Color.FromArgb(182, 54, 48) : ClayTheme.SidebarHover;
        dugme.FlatAppearance.MouseDownBackColor = kapat ? Color.FromArgb(148, 38, 34) : ClayTheme.SidebarActive;
        return dugme;
    }

    private static ClayButton MenuDugmesi(string ad, string metin, ClayNavIcon ikon, EventHandler tiklama)
    {
        var dugme = new ClayButton
        {
            Name = ad,
            Text = metin,
            NavIcon = ikon,
            Dock = DockStyle.Fill,
            Navigation = true,
            Compact = true,
            MinimumSize = Size.Empty,
            Margin = new Padding(0, 0, 0, 4),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
        };
        dugme.Click += tiklama;
        return dugme;
    }

    private TableLayoutPanel AnaSayfayiOlustur()
    {
        var yerlesim = new TableLayoutPanel
        {
            Name = "anaSayfaView",
            Dock = DockStyle.Fill,
            Padding = new Padding(32, 28, 32, 24),
            ColumnCount = 1,
            RowCount = 4,
            BackColor = ClayTheme.Canvas
        };
        yerlesim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        yerlesim.RowStyles.Add(new RowStyle(SizeType.Absolute, 210));
        yerlesim.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        yerlesim.RowStyles.Add(new RowStyle(SizeType.Absolute, 134));
        yerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // Karşılama kartı
        var karsilama = new ClayCard
        {
            Name = "karsilamaKarti",
            Text = string.Empty,
            Dock = DockStyle.Fill,
            Padding = new Padding(28, 22, 28, 22),
            Margin = new Padding(0, 0, 0, 10)
        };
        var heroGrid = new ClayTableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = Padding.Empty
        };
        heroGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        heroGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180));
        heroGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var solAlan = new ClayTableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Margin = new Padding(0, 0, 20, 0)
        };
        solAlan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        solAlan.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        solAlan.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        solAlan.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        solAlan.Controls.Add(new Label
        {
            Name = "hosGeldinizBaslik",
            Text = "Hoş geldiniz",
            AutoSize = true,
            Font = new Font("Segoe UI", 23F, FontStyle.Bold),
            ForeColor = ClayTheme.Ink,
            Margin = new Padding(0, 0, 0, 6)
        }, 0, 0);

        solAlan.Controls.Add(new Label
        {
            Text = "Siparişlerinizi, temizleme aşamalarını ve müşteri teslimatlarını tek ekrandan takip edin.",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10F),
            ForeColor = ClayTheme.Muted,
            TextAlign = ContentAlignment.TopLeft,
            Margin = new Padding(0, 0, 0, 12)
        }, 0, 1);

        var eylemler = new ClayFlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
            Margin = Padding.Empty
        };
        anaYeniSiparisButton = new ClayButton
        {
            Name = "anaYeniSiparisButton",
            Text = "Yeni sipariş",
            Tone = ClayButtonTone.Primary,
            AutoSize = true,
            Compact = true,
            MinimumSize = new Size(138, 38),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Margin = new Padding(0, 0, 10, 0),
            TabIndex = 0
        };
        anaYeniSiparisButton.Click += AnaYeniSiparisButton_Click;

        anaSiparisleriGorButton = new ClayButton
        {
            Name = "anaSiparisleriGorButton",
            Text = "Siparişleri gör",
            Tone = ClayButtonTone.Neutral,
            AutoSize = true,
            Compact = true,
            MinimumSize = new Size(138, 38),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Margin = Padding.Empty,
            TabIndex = 1
        };
        anaSiparisleriGorButton.Click += SiparislerButton_Click;

        eylemler.Controls.Add(anaYeniSiparisButton);
        eylemler.Controls.Add(anaSiparisleriGorButton);
        solAlan.Controls.Add(eylemler, 0, 2);

        var buyukLogoPanel = new Panel
        {
            Name = "anaLogoPanel",
            Dock = DockStyle.Fill,
            BackColor = ClayTheme.Surface,
            Margin = new Padding(8, 2, 4, 2)
        };
        buyukLogoPanel.Paint += (_, e) => ClayLogo.Ciz(e.Graphics, buyukLogoPanel.ClientRectangle);

        heroGrid.Controls.Add(solAlan, 0, 0);
        heroGrid.Controls.Add(buyukLogoPanel, 1, 0);
        karsilama.Controls.Add(heroGrid);
        yerlesim.Controls.Add(karsilama, 0, 0);

        yerlesim.Controls.Add(new Label
        {
            Text = "Sipariş özeti",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
            ForeColor = ClayTheme.Muted,
            TextAlign = ContentAlignment.BottomLeft,
            Margin = new Padding(2, 0, 0, 8)
        }, 0, 1);

        var sayilar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            Margin = Padding.Empty
        };
        sayilar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        ozetDegerleri = new Label[4];
        (SiparisDurumu Durum, string Ad)[] durumlar =
        [
            (SiparisDurumu.Alindi, "Alındı"),
            (SiparisDurumu.Temizleniyor, "Temizleniyor"),
            (SiparisDurumu.Hazir, "Hazır"),
            (SiparisDurumu.TeslimEdildi, "Teslim edildi")
        ];
        for (int i = 0; i < durumlar.Length; i++)
        {
            var durum = durumlar[i].Durum;
            var ad = durumlar[i].Ad;
            sayilar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            var kutu = new ClayCard
            {
                Name = $"ozetKarti{i}",
                Text = string.Empty,
                Dock = DockStyle.Fill,
                Padding = new Padding(18, 16, 18, 14),
                Margin = new Padding(0, 0, i == durumlar.Length - 1 ? 0 : 14, 0)
            };
            var ic = new ClayTableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Margin = Padding.Empty
            };
            ic.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            ic.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            ic.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            ic.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));

            var rozet = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ClayTheme.Surface,
                Margin = Padding.Empty,
                AccessibleName = ad
            };
            rozet.Paint += (_, e) =>
            {
                using (var bg = new SolidBrush(ClayTheme.Surface))
                    e.Graphics.FillRectangle(bg, rozet.ClientRectangle);
                SiparisTablosu.DurumEtiketiniCiz(e.Graphics, rozet.ClientRectangle, durum, ad, Font, DeviceDpi / 96F);
            };
            ozetDegerleri[i] = new Label
            {
                Name = $"ozetDegerLabel{i}",
                Text = "0",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = ClayTheme.Ink,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(4, 2, 0, 0)
            };
            var altMetin = new Label
            {
                Text = "sipariş",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = ClayTheme.Muted,
                TextAlign = ContentAlignment.BottomLeft,
                Margin = new Padding(4, 0, 0, 0)
            };
            ic.Controls.Add(rozet, 0, 0);
            ic.Controls.Add(ozetDegerleri[i], 0, 1);
            ic.Controls.Add(altMetin, 0, 2);
            kutu.Controls.Add(ic);
            sayilar.Controls.Add(kutu, i, 0);
        }
        yerlesim.Controls.Add(sayilar, 0, 2);
        return yerlesim;
    }
}
