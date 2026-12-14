using System.ComponentModel;

namespace KuruTemizlemeTakip.UI;

public class ClayCard : Panel
{
    private Color _surfaceColor = ClayTheme.Surface;

    [DefaultValue(typeof(Color), "White")]
    public Color SurfaceColor
    {
        get => _surfaceColor;
        set { _surfaceColor = value; Invalidate(); }
    }

    public ClayCard()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
            | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw
            | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Padding = new Padding(30);
    }

    protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }

    protected override void OnPaintBackground(PaintEventArgs e) => ClayTheme.PaintBackground(this, e.Graphics);

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        float scale = DeviceDpi / 96F;
        ClayTheme.SurfacePaint(e.Graphics, new RectangleF(.5F, .5F, Width - 1, Height - 1),
            SurfaceColor, ClayTheme.Line, 7 * scale);
        if (string.IsNullOrEmpty(Text)) return;
        using var font = new Font(Font.FontFamily, 12, FontStyle.Bold);
        TextRenderer.DrawText(e.Graphics, Text, font,
            new Rectangle(Padding.Left, (int)(12 * scale), Math.Max(1, Width - Padding.Horizontal), (int)(28 * scale)),
            ClayTheme.Ink, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis
                | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform);
    }
}
