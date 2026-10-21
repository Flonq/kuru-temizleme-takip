using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing.Drawing2D;

namespace KuruTemizlemeTakip.UI;

[DefaultEvent(nameof(TextChanged))]
public class ClayTextBox : UserControl
{
    private readonly TextBox _editor;
    private static readonly Color InputColor = Color.FromArgb(239, 240, 250);

    public ClayTextBox()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
            | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw
            | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Padding = new Padding(16, 12, 16, 12);
        MinimumSize = new Size(0, 48);
        Size = new Size(260, 48);
        TabStop = false;
        _editor = new TextBox
        {
            BorderStyle = BorderStyle.None, Dock = DockStyle.Fill,
            BackColor = InputColor, ForeColor = ClayTheme.Ink, Font = Font, TabIndex = 0
        };
        _editor.TextChanged += (_, _) => OnTextChanged(EventArgs.Empty);
        _editor.GotFocus += (_, _) => Invalidate();
        _editor.LostFocus += (_, _) => Invalidate();
        Controls.Add(_editor);
    }

    [AllowNull, Browsable(true), DefaultValue("")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public override string Text
    {
        get => _editor?.Text ?? string.Empty;
        set { if (_editor is not null) _editor.Text = value ?? string.Empty; }
    }

    [DefaultValue(false)]
    public bool Multiline { get => _editor.Multiline; set { _editor.Multiline = value; PerformLayout(); } }

    [DefaultValue(32767)]
    public int MaxLength { get => _editor.MaxLength; set => _editor.MaxLength = value; }

    [DefaultValue("")]
    public string PlaceholderText { get => _editor.PlaceholderText; set => _editor.PlaceholderText = value; }

    [DefaultValue(ScrollBars.None)]
    public ScrollBars ScrollBars { get => _editor.ScrollBars; set => _editor.ScrollBars = value; }

    public void Clear() => _editor.Clear();
    public new bool Focus() => _editor.Focus();

    protected override void OnEnter(EventArgs e) { base.OnEnter(e); _editor?.Focus(); }
    protected override void OnFontChanged(EventArgs e) { base.OnFontChanged(e); if (_editor is not null) _editor.Font = Font; }

    protected override void OnPaintBackground(PaintEventArgs e) => ClayTheme.PaintBackground(this, e.Graphics);

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        float scale = DeviceDpi / 96F;
        var body = new RectangleF(1 * scale, 1 * scale, Width - 3 * scale, Height - 3 * scale);
        if (body.Width < 2 || body.Height < 2) return;
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = ClayTheme.Rounded(body, 13 * scale);
        using var fill = new SolidBrush(InputColor);
        e.Graphics.FillPath(fill, path);
        using var bevel = new LinearGradientBrush(body,
            Color.FromArgb(35, 118, 110, 157), Color.FromArgb(240, Color.White), 65F);
        using var pen = new Pen(bevel, 2 * scale);
        e.Graphics.DrawPath(pen, path);
        if (ContainsFocus)
        {
            using var focusPen = new Pen(Color.FromArgb(165, ClayTheme.Accent), 1.5F * scale);
            e.Graphics.DrawPath(focusPen, path);
        }
    }
}
