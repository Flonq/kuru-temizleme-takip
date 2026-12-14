using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace KuruTemizlemeTakip.UI;

[DefaultEvent(nameof(TextChanged))]
public class ClayTextBox : UserControl
{
    private readonly TextBox _editor;

    public ClayTextBox()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
            | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw
            | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Padding = new Padding(11, 8, 11, 8);
        MinimumSize = new Size(0, 36);
        Size = new Size(260, 36);
        TabStop = false;
        _editor = new TextBox
        {
            BorderStyle = BorderStyle.None, Dock = DockStyle.Fill,
            BackColor = ClayTheme.Surface, ForeColor = ClayTheme.Ink, Font = Font, TabIndex = 0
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
        ClayTheme.SurfacePaint(e.Graphics, new RectangleF(.5F, .5F, Width - 1, Height - 1),
            ClayTheme.Surface, ContainsFocus ? ClayTheme.Accent : ClayTheme.Line, 5 * scale);
    }
}
