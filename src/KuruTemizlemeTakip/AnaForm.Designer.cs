namespace KuruTemizlemeTakip;

using KuruTemizlemeTakip.UI;

partial class AnaForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pencereYerlesim = new TableLayoutPanel();
        menuYerlesim = new TableLayoutPanel();
        markaLabel = new Label();
        menuDugmeleri = new FlowLayoutPanel();
        anaSayfaMenuButton = new ClayButton();
        musterilerMenuButton = new ClayButton();
        hizmetlerMenuButton = new ClayButton();
        icerikPanel = new Panel();
        anaYerlesim = new TableLayoutPanel();
        heroCard = new ClayCard();
        heroYerlesim = new ClayTableLayoutPanel();
        icerikYerlesim = new ClayTableLayoutPanel();
        etiketLabel = new Label();
        markaCizimi = new ClayMark();
        baslikLabel = new Label();
        aciklamaLabel = new Label();
        adimLabel = new Label();
        denemeButton = new ClayButton();
        hizmetlerButton = new ClayButton();
        durumLabel = new Label();
        anaYerlesim.SuspendLayout();
        heroCard.SuspendLayout();
        heroYerlesim.SuspendLayout();
        icerikYerlesim.SuspendLayout();
        SuspendLayout();
        // Kalıcı menü ve aynı pencere içinde değişen içerik alanı.
        pencereYerlesim.Dock = DockStyle.Fill;
        pencereYerlesim.ColumnCount = 1;
        pencereYerlesim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pencereYerlesim.RowCount = 2;
        pencereYerlesim.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pencereYerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pencereYerlesim.Margin = Padding.Empty;
        pencereYerlesim.Controls.Add(menuYerlesim, 0, 0);
        pencereYerlesim.Controls.Add(icerikPanel, 0, 1);
        menuYerlesim.Dock = DockStyle.Fill;
        menuYerlesim.AutoSize = true;
        menuYerlesim.ColumnCount = 2;
        menuYerlesim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        menuYerlesim.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        menuYerlesim.RowCount = 1;
        menuYerlesim.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        menuYerlesim.Margin = Padding.Empty;
        menuYerlesim.Padding = new Padding(32, 12, 24, 4);
        menuYerlesim.Controls.Add(markaLabel, 0, 0);
        menuYerlesim.Controls.Add(menuDugmeleri, 1, 0);
        menuYerlesim.TabIndex = 0;
        markaLabel.Text = "KURU TEMİZLEME TAKİP";
        markaLabel.AutoSize = true;
        markaLabel.Anchor = AnchorStyles.Left;
        markaLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        markaLabel.ForeColor = ClayTheme.Ink;
        markaLabel.Margin = new Padding(0, 0, 16, 8);
        menuDugmeleri.AutoSize = true;
        menuDugmeleri.WrapContents = false;
        menuDugmeleri.Margin = Padding.Empty;
        menuDugmeleri.Controls.Add(anaSayfaMenuButton);
        menuDugmeleri.Controls.Add(musterilerMenuButton);
        menuDugmeleri.Controls.Add(hizmetlerMenuButton);
        anaSayfaMenuButton.Name = "anaSayfaMenuButton";
        anaSayfaMenuButton.Text = "Ana sayfa";
        anaSayfaMenuButton.AutoSize = true;
        anaSayfaMenuButton.MinimumSize = new Size(130, 58);
        anaSayfaMenuButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        anaSayfaMenuButton.TabIndex = 0;
        anaSayfaMenuButton.Click += AnaSayfaButton_Click;
        musterilerMenuButton.Name = "musterilerMenuButton";
        musterilerMenuButton.Text = "Müşteriler";
        musterilerMenuButton.AutoSize = true;
        musterilerMenuButton.MinimumSize = new Size(135, 58);
        musterilerMenuButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        musterilerMenuButton.TabIndex = 1;
        musterilerMenuButton.Click += MusterilerButton_Click;
        hizmetlerMenuButton.Name = "hizmetlerMenuButton";
        hizmetlerMenuButton.Text = "Hizmetler ve fiyatlar";
        hizmetlerMenuButton.AutoSize = true;
        hizmetlerMenuButton.MinimumSize = new Size(205, 58);
        hizmetlerMenuButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        hizmetlerMenuButton.TabIndex = 2;
        hizmetlerMenuButton.Click += HizmetlerButton_Click;
        icerikPanel.Name = "icerikPanel";
        icerikPanel.Dock = DockStyle.Fill;
        icerikPanel.AutoScroll = true;
        icerikPanel.Margin = Padding.Empty;
        icerikPanel.TabIndex = 1;
        icerikPanel.Controls.Add(anaYerlesim);
        icerikPanel.Resize += IcerikPanel_Resize;
        //
        // anaYerlesim
        //
        anaYerlesim.ColumnCount = 1;
        anaYerlesim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        anaYerlesim.Controls.Add(etiketLabel, 0, 0);
        anaYerlesim.Controls.Add(heroCard, 0, 1);
        anaYerlesim.Controls.Add(durumLabel, 0, 2);
        anaYerlesim.Dock = DockStyle.Top;
        anaYerlesim.MinimumSize = new Size(1050, 620);
        anaYerlesim.Name = "anaYerlesim";
        anaYerlesim.Padding = new Padding(24);
        anaYerlesim.BackColor = ClayTheme.Canvas;
        anaYerlesim.RowCount = 3;
        anaYerlesim.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        anaYerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        anaYerlesim.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        anaYerlesim.TabIndex = 0;
        etiketLabel.AutoSize = true;
        etiketLabel.Text = "GENEL BAKIŞ";
        etiketLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        etiketLabel.ForeColor = ClayTheme.Muted;
        etiketLabel.Margin = new Padding(14, 0, 0, 18);
        heroCard.Name = "heroCard";
        heroCard.Dock = DockStyle.Fill;
        heroCard.Margin = new Padding(0);
        heroCard.Padding = new Padding(42, 38, 38, 38);
        heroCard.Controls.Add(heroYerlesim);
        heroYerlesim.ColumnCount = 2;
        heroYerlesim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
        heroYerlesim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
        heroYerlesim.RowCount = 1;
        heroYerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        heroYerlesim.Dock = DockStyle.Fill;
        heroYerlesim.BackColor = Color.Transparent;
        heroYerlesim.Controls.Add(icerikYerlesim, 0, 0);
        heroYerlesim.Controls.Add(markaCizimi, 1, 0);
        icerikYerlesim.ColumnCount = 1;
        icerikYerlesim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        icerikYerlesim.RowCount = 6;
        icerikYerlesim.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        icerikYerlesim.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        icerikYerlesim.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        icerikYerlesim.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        icerikYerlesim.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        icerikYerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        icerikYerlesim.Dock = DockStyle.Fill;
        icerikYerlesim.BackColor = Color.Transparent;
        icerikYerlesim.Controls.Add(baslikLabel, 0, 0);
        icerikYerlesim.Controls.Add(aciklamaLabel, 0, 1);
        icerikYerlesim.Controls.Add(adimLabel, 0, 2);
        icerikYerlesim.Controls.Add(denemeButton, 0, 3);
        icerikYerlesim.Controls.Add(hizmetlerButton, 0, 4);
        hizmetlerButton.Name = "hizmetlerButton";
        hizmetlerButton.Text = "Hizmetler ve fiyatlar";
        hizmetlerButton.AutoSize = true;
        hizmetlerButton.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        hizmetlerButton.MinimumSize = new Size(250, 62);
        hizmetlerButton.Margin = new Padding(0, 6, 0, 0);
        hizmetlerButton.TabIndex = 1;
        hizmetlerButton.Click += HizmetlerButton_Click;
        markaCizimi.Dock = DockStyle.Fill;
        markaCizimi.Name = "markaCizimi";
        //
        // baslikLabel
        //
        baslikLabel.AutoSize = true;
        baslikLabel.Dock = DockStyle.Fill;
        baslikLabel.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
        baslikLabel.ForeColor = ClayTheme.Ink;
        baslikLabel.BackColor = Color.Transparent;
        baslikLabel.Margin = new Padding(0, 0, 0, 16);
        baslikLabel.Name = "baslikLabel";
        baslikLabel.Text = "Kuru Temizleme\nTakip";
        //
        // aciklamaLabel
        //
        aciklamaLabel.AutoSize = true;
        aciklamaLabel.Dock = DockStyle.Fill;
        aciklamaLabel.ForeColor = ClayTheme.Muted;
        aciklamaLabel.BackColor = Color.Transparent;
        aciklamaLabel.Margin = new Padding(0, 0, 0, 20);
        aciklamaLabel.Name = "aciklamaLabel";
        aciklamaLabel.Text = "Müşteri kayıtlarınızı ve hizmet fiyatlarınızı tek yerden yönetin.";
        //
        // adimLabel
        //
        adimLabel.AutoSize = true;
        adimLabel.Dock = DockStyle.Fill;
        adimLabel.ForeColor = ClayTheme.Accent;
        adimLabel.BackColor = Color.Transparent;
        adimLabel.Margin = new Padding(0, 0, 0, 20);
        adimLabel.Name = "adimLabel";
        adimLabel.Text = "Düzenli kayıtlar, kolay takip.";
        //
        // denemeButton
        //
        denemeButton.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        denemeButton.AutoSize = true;
        denemeButton.Tone = ClayButtonTone.Primary;
        denemeButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        denemeButton.Margin = new Padding(0);
        denemeButton.MinimumSize = new Size(250, 62);
        denemeButton.Name = "denemeButton";
        denemeButton.TabIndex = 0;
        denemeButton.Text = "Müşterileri yönet";
        denemeButton.UseVisualStyleBackColor = false;
        denemeButton.Click += MusterilerButton_Click;
        //
        // durumLabel
        //
        durumLabel.AutoSize = true;
        durumLabel.Dock = DockStyle.Fill;
        durumLabel.ForeColor = ClayTheme.Muted;
        durumLabel.Margin = new Padding(14, 18, 0, 0);
        durumLabel.Name = "durumLabel";
        durumLabel.Text = "●  Müşteri ve hizmet kayıtları kullanıma hazır.";
        //
        // AnaForm
        //
        AcceptButton = denemeButton;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = ClayTheme.Canvas;
        ClientSize = new Size(1180, 780);
        Controls.Add(pencereYerlesim);
        Font = new Font("Segoe UI", 11F);
        MinimumSize = new Size(1100, 680);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Kuru Temizleme Takip";
        anaYerlesim.ResumeLayout(false);
        anaYerlesim.PerformLayout();
        heroCard.ResumeLayout(false);
        heroYerlesim.ResumeLayout(false);
        icerikYerlesim.ResumeLayout(false);
        icerikYerlesim.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel anaYerlesim;
    private Label baslikLabel;
    private Label aciklamaLabel;
    private Label adimLabel;
    private ClayButton denemeButton;
    private ClayButton hizmetlerButton;
    private Label durumLabel;
    private ClayCard heroCard;
    private TableLayoutPanel heroYerlesim;
    private TableLayoutPanel icerikYerlesim;
    private Label etiketLabel;
    private ClayMark markaCizimi;
    private TableLayoutPanel pencereYerlesim;
    private TableLayoutPanel menuYerlesim;
    private Label markaLabel;
    private FlowLayoutPanel menuDugmeleri;
    private ClayButton anaSayfaMenuButton;
    private ClayButton musterilerMenuButton;
    private ClayButton hizmetlerMenuButton;
    private Panel icerikPanel;
}
