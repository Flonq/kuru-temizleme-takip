using System.ComponentModel;

namespace KuruTemizlemeTakip.UI;

public sealed class ClayNotice : ClayCard
{
    private readonly Label _message;
    private readonly ClayButton _dismiss;
    private readonly ClayButton _confirm;
    private Action? _confirmation;
    private bool _acik;

    public ClayNotice()
    {
        Name = "bildirim";
        AutoSize = false;
        Padding = new Padding(14, 6, 12, 6);
        Margin = Padding.Empty;
        Visible = false;
        var layout = new ClayTableLayoutPanel { Dock = DockStyle.Fill,
            ColumnCount = 2, RowCount = 1, Margin = Padding.Empty };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        _message = new Label { Name = "bildirimMesajLabel", Dock = DockStyle.Fill, ForeColor = ClayTheme.Ink,
            Font = new Font("Segoe UI", 9F), TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent, Margin = new Padding(0, 0, 12, 0) };
        var actions = new ClayFlowLayoutPanel { AutoSize = true, Anchor = AnchorStyles.Right,
            Margin = Padding.Empty, WrapContents = false };
        _dismiss = new ClayButton { Name = "bildirimKapatButton", AutoSize = true,
            Text = "Anladım", Compact = true, MinimumSize = new Size(82, 34), Margin = new Padding(4, 0, 0, 0),
            TabIndex = 0 };
        _confirm = new ClayButton { Name = "bildirimOnayButton", AutoSize = true,
            Text = "Evet, sil", Tone = ClayButtonTone.Danger, Compact = true,
            MinimumSize = new Size(82, 34), Margin = new Padding(4, 0, 0, 0), TabIndex = 1 };
        _dismiss.Click += (_, _) => Kapat();
        _confirm.Click += (_, _) => { var action = _confirmation; Kapat(); action?.Invoke(); };
        actions.Controls.Add(_dismiss);
        actions.Controls.Add(_confirm);
        layout.Controls.Add(_message, 0, 0);
        layout.Controls.Add(actions, 1, 0);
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
        => Ac(baslik, mesaj, hata ? ClayTheme.DangerSurface : Color.FromArgb(255, 250, 236), null);

    public void OnayIste(string baslik, string mesaj, Action onay)
        => Ac(baslik, mesaj, ClayTheme.DangerSurface, onay);

    private void Ac(string baslik, string mesaj, Color renk, Action? onay)
    {
        Text = string.Empty;
        _message.Text = $"{baslik}\n{mesaj}";
        AccessibleName = baslik;
        AccessibleDescription = mesaj;
        SurfaceColor = renk;
        _confirmation = onay;
        _confirm.Visible = onay is not null;
        _dismiss.Text = onay is null ? "Anladım" : "Vazgeç";
        _acik = true;
        Visible = true;
        DurumDegisti?.Invoke(this, EventArgs.Empty);
        _dismiss.Focus();
    }

    public void Kapat()
    {
        _confirmation = null;
        _acik = false;
        Visible = false;
        DurumDegisti?.Invoke(this, EventArgs.Empty);
    }

}
