using System.Drawing.Drawing2D;

namespace KuruTemizlemeTakip.UI;

public static class ClayTheme
{
    public static readonly Color Canvas = Color.FromArgb(244, 246, 248);
    public static readonly Color Surface = Color.White;
    public static readonly Color Ink = Color.FromArgb(23, 37, 45);
    public static readonly Color Muted = Color.FromArgb(95, 111, 121);
    public static readonly Color Line = Color.FromArgb(226, 232, 237);
    public static readonly Color Header = Color.FromArgb(248, 250, 252);
    public static readonly Color Selection = Color.FromArgb(234, 244, 245);
    public static readonly Color DangerSurface = Color.FromArgb(255, 244, 241);
    public static readonly Color Danger = Color.FromArgb(166, 48, 42);
    public static readonly Color Accent = Color.FromArgb(18, 92, 102);
    public static readonly Color Sidebar = Color.FromArgb(15, 42, 54);
    public static readonly Color SidebarActive = Color.FromArgb(28, 86, 98);
    public static readonly Color SidebarHover = Color.FromArgb(23, 57, 72);
    public static readonly Color SidebarInk = Color.FromArgb(207, 222, 228);
    public static readonly Color SidebarLine = Color.FromArgb(29, 63, 78);
    public static readonly Color HighlightFlash = Color.FromArgb(214, 241, 234);
    internal static readonly Font BaslikFontu = new("Segoe UI", 21F, FontStyle.Bold);

    internal static void PaintBackground(Control control, Graphics graphics)
    {
        Color arkaPlan = Canvas;
        for (Control? parent = control.Parent; parent is not null; parent = parent.Parent)
        {
            if (parent is ClayCard card)
            {
                arkaPlan = card.SurfaceColor;
                break;
            }
            if (parent.BackColor.A == 255)
            {
                arkaPlan = parent.BackColor;
                break;
            }
        }
        // Üst kontrolün başlığını yeniden çizmeden, yalnızca yüzey rengini doldur.
        using var brush = new SolidBrush(arkaPlan);
        graphics.FillRectangle(brush, control.ClientRectangle);
    }

    internal static Color Mix(Color first, Color second, float amount) => Color.FromArgb(
        (int)(first.R + (second.R - first.R) * amount),
        (int)(first.G + (second.G - first.G) * amount),
        (int)(first.B + (second.B - first.B) * amount));

    internal static GraphicsPath Rounded(RectangleF bounds, float radius)
    {
        float diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
        var path = new GraphicsPath();
        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    internal static void SurfacePaint(Graphics graphics, RectangleF body, Color color, Color border, float radius)
    {
        if (body.Width < 2 || body.Height < 2) return;
        var previous = graphics.SmoothingMode;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var outline = Rounded(body, radius);
        using var fill = new SolidBrush(color);
        graphics.FillPath(fill, outline);
        using var pen = new Pen(border);
        graphics.DrawPath(pen, outline);
        graphics.SmoothingMode = previous;
    }
}
