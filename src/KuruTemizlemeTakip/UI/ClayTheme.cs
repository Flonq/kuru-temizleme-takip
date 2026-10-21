using System.Drawing.Drawing2D;

namespace KuruTemizlemeTakip.UI;

public static class ClayTheme
{
    public static readonly Color Canvas = Color.FromArgb(239, 241, 249);
    public static readonly Color Surface = Color.FromArgb(249, 249, 255);
    public static readonly Color Ink = Color.FromArgb(49, 52, 81);
    public static readonly Color Muted = Color.FromArgb(103, 108, 134);
    public static readonly Color Lavender = Color.FromArgb(210, 200, 249);
    public static readonly Color Mint = Color.FromArgb(204, 235, 226);
    public static readonly Color Peach = Color.FromArgb(249, 218, 207);
    public static readonly Color Accent = Color.FromArgb(112, 91, 172);

    internal static void PaintBackground(Control control, Graphics graphics)
    {
        // İç içe şeffaf kontrollerde üst kontrolün OnPaint'ini çağırmak,
        // başlıkların yanlış koordinatta tekrar çizilmesine neden olabilir.
        // Yalnızca kart yüzeyini, çocuğun bulunduğu bölgeye çiziyoruz.
        var state = graphics.Save();
        try
        {
            graphics.SetClip(control.ClientRectangle, CombineMode.Intersect);
            using var canvas = new SolidBrush(Canvas);
            graphics.FillRectangle(canvas, control.ClientRectangle);
            Point offset = control.Location;
            for (Control? parent = control.Parent; parent is not null; parent = parent.Parent)
            {
                if (parent is ClayCard card)
                {
                    graphics.TranslateTransform(-offset.X, -offset.Y);
                    card.PaintSurface(graphics);
                    return;
                }
                if (parent.BackColor.A == 255)
                {
                    using var solid = new SolidBrush(parent.BackColor);
                    graphics.FillRectangle(solid, control.ClientRectangle);
                    return;
                }
                offset.Offset(parent.Left, parent.Top);
            }
        }
        finally { graphics.Restore(state); }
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

    internal static void Raised(Graphics graphics, RectangleF body, Color color, float radius, float scale)
    {
        if (body.Width < 2 || body.Height < 2) return;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        // Katmanlı, yarı saydam çizgiler sert kenarlı bir gölge yerine yumuşak hacim oluşturur.
        for (int layer = 10; layer >= 1; layer--)
        {
            float spread = layer * .7F * scale;
            var shadow = body;
            shadow.Inflate(spread, spread);
            shadow.Offset(3 * scale, 5 * scale);
            using var path = Rounded(shadow, radius + spread);
            using var brush = new SolidBrush(Color.FromArgb(3, 113, 112, 150));
            graphics.FillPath(brush, path);
        }

        using var outline = Rounded(body, radius);
        using var fill = new LinearGradientBrush(body,
            Mix(color, Color.White, .30F), Mix(color, Ink, .025F), 65F);
        graphics.FillPath(fill, outline);
        using var rim = new Pen(Color.FromArgb(215, Color.White), 1.5F * scale);
        graphics.DrawPath(rim, outline);

        var inner = body;
        inner.Inflate(-2.5F * scale, -2.5F * scale);
        if (inner.Width < 2 || inner.Height < 2) return;
        using var innerPath = Rounded(inner, Math.Max(2, radius - 2 * scale));
        using var bevel = new LinearGradientBrush(inner,
            Color.FromArgb(155, Color.White), Color.FromArgb(14, Ink), 55F);
        using var bevelPen = new Pen(bevel, 2 * scale);
        graphics.DrawPath(bevelPen, innerPath);
    }
}
