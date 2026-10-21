using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace KuruTemizlemeTakip.UI;

public class ClayComboBox : UserControl
{
    private readonly ComboBox _editor;
    private static readonly Color InputColor = Color.FromArgb(239, 240, 250);

    public ClayComboBox()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
            | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw
            | ControlStyles.SupportsTransparentBackColor, true);
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.Transparent;
        Padding = new Padding(14, 10, 14, 10);
        MinimumSize = new Size(0, 48);
        Size = new Size(260, 48);
        TabStop = false;
        _editor = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat,
            Dock = DockStyle.Fill, BackColor = InputColor, ForeColor = ClayTheme.Ink, Font = Font
        };
        _editor.GotFocus += (_, _) => Invalidate();
        _editor.LostFocus += (_, _) => Invalidate();
        Controls.Add(_editor);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public ComboBox.ObjectCollection Items => _editor.Items;

    [DefaultValue(-1)]
    public int SelectedIndex { get => _editor.SelectedIndex; set => _editor.SelectedIndex = value; }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public object? SelectedItem { get => _editor.SelectedItem; set => _editor.SelectedItem = value; }

    protected override void OnEnter(EventArgs e) { base.OnEnter(e); _editor?.Focus(); }
    protected override void OnFontChanged(EventArgs e) { base.OnFontChanged(e); if (_editor is not null) _editor.Font = Font; }
    protected override void OnPaintBackground(PaintEventArgs e) => ClayTheme.PaintBackground(this, e.Graphics);

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        float scale = DeviceDpi / 96F;
        var body = new RectangleF(scale, scale, Width - 3 * scale, Height - 3 * scale);
        if (body.Width < 2 || body.Height < 2) return;
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = ClayTheme.Rounded(body, 13 * scale);
        using var fill = new SolidBrush(InputColor);
        e.Graphics.FillPath(fill, path);
        using var bevel = new LinearGradientBrush(body, Color.FromArgb(35, 118, 110, 157), Color.FromArgb(240, Color.White), 65F);
        using var pen = new Pen(bevel, 2 * scale);
        e.Graphics.DrawPath(pen, path);
        if (ContainsFocus)
        {
            using var focus = new Pen(Color.FromArgb(165, ClayTheme.Accent), 1.5F * scale);
            e.Graphics.DrawPath(focus, path);
        }
    }
}
