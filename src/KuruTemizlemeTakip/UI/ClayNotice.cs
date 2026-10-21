using System.ComponentModel;

namespace KuruTemizlemeTakip.UI;

public sealed class ClayNotice : ClayCard
{
    private readonly Label _message;
    private readonly ClayButton _dismiss;
    private readonly ClayButton _confirm;
    private Action? _confirmation;
    private bool _acik;
    private bool _yerAyarlaniyor;
    private int _ayrilanYukseklik;
    private int _ayrilanDpi = 96;

    public ClayNotice()
    {
        Name = "bildirim";
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(26, 58, 26, 20);
        Margin = new Padding(0, 0, 0, 12);
        Visible = false;
        var layout = new ClayTableLayoutPanel { Dock = DockStyle.Top, AutoSize = true,
            ColumnCount = 1, RowCount = 2, Margin = Padding.Empty };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _message = new Label { AutoSize = true, Dock = DockStyle.Fill, ForeColor = ClayTheme.Ink,
            BackColor = Color.Transparent, Margin = new Padding(0, 0, 0, 10) };
        var actions = new ClayFlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill,
            Margin = Padding.Empty, WrapContents = true };
        _dismiss = new ClayButton { Name = "bildirimKapatButton", AutoSize = true,
            Text = "Anladım", MinimumSize = new Size(130, 52), TabIndex = 0 };
        _confirm = new ClayButton { Name = "bildirimOnayButton", AutoSize = true,
            Text = "Evet, sil", Tone = ClayButtonTone.Danger, MinimumSize = new Size(130, 52), TabIndex = 1 };
        _dismiss.Click += (_, _) => Kapat();
        _confirm.Click += (_, _) => { var action = _confirmation; Kapat(); action?.Invoke(); };
        actions.Controls.Add(_dismiss);
        actions.Controls.Add(_confirm);
        layout.Controls.Add(_message, 0, 0);
        layout.Controls.Add(actions, 0, 1);
        Controls.Add(layout);
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool OnayBekliyor => _confirmation is not null;

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Acik => _acik;

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IButtonControl VarsayilanDugme => _dismiss;

    public event EventHandler? DurumDegisti;

    public void Goster(string baslik, string mesaj, bool hata = false)
        => Ac(baslik, mesaj, hata ? ClayTheme.Peach : Color.FromArgb(250, 236, 215), null);

    public void OnayIste(string baslik, string mesaj, Action onay)
        => Ac(baslik, mesaj, ClayTheme.Peach, onay);

    private void Ac(string baslik, string mesaj, Color renk, Action? onay)
    {
        Text = baslik;
        _message.Text = mesaj;
        AccessibleName = baslik;
        AccessibleDescription = mesaj;
        SurfaceColor = renk;
        _confirmation = onay;
        _confirm.Visible = onay is not null;
        _dismiss.Text = onay is null ? "Anladım" : "Vazgeç";
        _acik = true;
        Visible = true;
        YerAyir();
        DurumDegisti?.Invoke(this, EventArgs.Empty);
        for (Control? parent = Parent; parent is not null; parent = parent.Parent)
            if (parent is ScrollableControl scroll && scroll.AutoScroll)
            { scroll.ScrollControlIntoView(this); break; }
        _dismiss.Focus();
    }

    public void Kapat()
    {
        _confirmation = null;
        _acik = false;
        Visible = false;
        YerAyir();
        DurumDegisti?.Invoke(this, EventArgs.Empty);
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        if (_acik) YerAyir();
    }

    private void YerAyir()
    {
        if (_yerAyarlaniyor) return;
        UserControl? sayfa = null;
        for (Control? parent = Parent; parent is not null; parent = parent.Parent)
            if (parent is UserControl view) { sayfa = view; break; }
        if (sayfa is null) return;
        _yerAyarlaniyor = true;
        try
        {
            int onceki = (int)Math.Round(_ayrilanYukseklik * DeviceDpi / (double)_ayrilanDpi);
            int yeni = _acik ? GetPreferredSize(new Size(Width, 0)).Height + Margin.Vertical : 0;
            if (yeni != onceki)
                sayfa.MinimumSize = new Size(sayfa.MinimumSize.Width, sayfa.MinimumSize.Height - onceki + yeni);
            _ayrilanYukseklik = yeni;
            _ayrilanDpi = DeviceDpi;
        }
        finally { _yerAyarlaniyor = false; }
    }
}
