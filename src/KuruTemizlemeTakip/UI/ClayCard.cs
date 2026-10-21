using System.ComponentModel;

namespace KuruTemizlemeTakip.UI;

public class ClayCard : Panel
{
    private Color _surfaceColor = ClayTheme.Surface;

    [DefaultValue(typeof(Color), "249, 249, 255")]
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

    internal void PaintSurface(Graphics graphics)
    {
        float scale = DeviceDpi / 96F;
        var body = new RectangleF(8 * scale, 6 * scale, Width - 23 * scale, Height - 23 * scale);
        ClayTheme.Raised(graphics, body, SurfaceColor, 26 * scale, scale);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        float scale = DeviceDpi / 96F;
        PaintSurface(e.Graphics);
        if (string.IsNullOrEmpty(Text)) return;
        using var font = new Font(Font.FontFamily, 12, FontStyle.Bold);
        TextRenderer.DrawText(e.Graphics, Text, font,
            new Rectangle(Padding.Left, (int)(25 * scale), Width - Padding.Horizontal, (int)(30 * scale)),
            ClayTheme.Ink, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis
                | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform);
    }
}
