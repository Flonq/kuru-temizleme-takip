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
    private Panel icerikPanel;

    private void InitializeComponent()
    {
        SuspendLayout();
        var pencere = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Margin = Padding.Empty
        };
        pencere.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 184));
        pencere.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 1));
        pencere.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        pencere.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var menu = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, BackColor = ClayTheme.Surface, Padding = new Padding(16, 23, 16, 16),
            Margin = Padding.Empty, ColumnCount = 1, RowCount = 6
        };
        menu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        menu.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));
        for (int i = 0; i < 4; i++) menu.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        menu.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var marka = new TableLayoutPanel { Dock = DockStyle.Top, Height = 48, Margin = Padding.Empty,
            ColumnCount = 2, RowCount = 1, BackColor = ClayTheme.Surface };
        marka.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 37));
        marka.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        marka.Controls.Add(new Label
        {
            Text = "KT", ForeColor = Color.White, BackColor = ClayTheme.Accent, Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            Margin = new Padding(0, 5, 5, 5)
        }, 0, 0);
        marka.Controls.Add(new Label
        {
            Text = "Kuru Temizleme\nTakip", Dock = DockStyle.Fill, ForeColor = ClayTheme.Ink,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(3, 0, 0, 0), AccessibleName = "Kuru Temizleme Takip"
        }, 1, 0);
        menu.Controls.Add(marka, 0, 0);

        siparislerMenuButton = MenuDugmesi("siparislerMenuButton", "Siparişler", SiparislerButton_Click);
        musterilerMenuButton = MenuDugmesi("musterilerMenuButton", "Müşteriler", MusterilerButton_Click);
        hizmetlerMenuButton = MenuDugmesi("hizmetlerMenuButton", "Hizmetler", HizmetlerButton_Click);
        anaSayfaMenuButton = MenuDugmesi("anaSayfaMenuButton", "Genel bakış", AnaSayfaButton_Click);
        menu.Controls.Add(siparislerMenuButton, 0, 1);
        menu.Controls.Add(musterilerMenuButton, 0, 2);
        menu.Controls.Add(hizmetlerMenuButton, 0, 3);
        menu.Controls.Add(anaSayfaMenuButton, 0, 4);

        icerikPanel = new Panel { Name = "icerikPanel", Dock = DockStyle.Fill, Margin = Padding.Empty,
            BackColor = ClayTheme.Canvas, AutoScroll = false };
        icerikPanel.Resize += IcerikPanel_Resize;
        anaYerlesim = GenelBakisiOlustur();
        anaYerlesim.Visible = false;
        icerikPanel.Controls.Add(anaYerlesim);
        pencere.Controls.Add(menu, 0, 0);
        pencere.Controls.Add(new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty, BackColor = ClayTheme.Line }, 1, 0);
        pencere.Controls.Add(icerikPanel, 2, 0);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = ClayTheme.Canvas;
        ForeColor = ClayTheme.Ink;
        ClientSize = new Size(1240, 760);
        MinimumSize = new Size(1100, 680);
        Font = new Font("Segoe UI", 10F);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Kuru Temizleme Takip";
        Name = "AnaForm";
        Controls.Add(pencere);
        ResumeLayout(true);
    }

    private static ClayButton MenuDugmesi(string ad, string metin, EventHandler tiklama)
    {
        var dugme = new ClayButton
        {
            Name = ad, Text = metin, Dock = DockStyle.Fill, Navigation = true, Compact = true,
            MinimumSize = Size.Empty, Margin = new Padding(0, 0, 0, 5),
            Font = new Font("Segoe UI", 10F, FontStyle.Bold)
        };
        dugme.Click += tiklama;
        return dugme;
    }

    private TableLayoutPanel GenelBakisiOlustur()
    {
        var yerlesim = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(28, 22, 28, 20), ColumnCount = 1, RowCount = 3
        };
        yerlesim.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        yerlesim.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));
        yerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        yerlesim.Controls.Add(new Label { Text = "Genel bakış", Font = ClayTheme.BaslikFontu,
            AutoSize = true, Margin = Padding.Empty }, 0, 0);

        var sayilar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Margin = Padding.Empty };
        ozetDegerleri = new Label[4];
        string[] durumlar = ["Alındı", "Temizleniyor", "Hazır", "Teslim edildi"];
        for (int i = 0; i < durumlar.Length; i++)
        {
            sayilar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            var kutu = new ClayCard { Text = durumlar[i], Dock = DockStyle.Fill, Padding = new Padding(15, 43, 12, 14),
                Margin = new Padding(0, 0, i == durumlar.Length - 1 ? 0 : 12, 0) };
            ozetDegerleri[i] = new Label { Text = "—", Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 24F, FontStyle.Bold), ForeColor = ClayTheme.Accent };
            kutu.Controls.Add(ozetDegerleri[i]);
            sayilar.Controls.Add(kutu, i, 0);
        }
        yerlesim.Controls.Add(sayilar, 0, 1);
        return yerlesim;
    }
}
