using System.Drawing.Drawing2D;

namespace KuruTemizlemeTakip.UI;

// Pencere boyutuna göre ölçeklenen askı ve köpük çizimi.
public class ClayMark : Control
{
    public ClayMark()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
            | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw
            | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        TabStop = false;
    }

    protected override void OnPaintBackground(PaintEventArgs e) => ClayTheme.PaintBackground(this, e.Graphics);

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width < 20 || Height < 20) return;
        var graphics = e.Graphics;
        var state = graphics.Save();
        try
        {
            float unit = Math.Min(Width / 270F, Height / 270F);
            graphics.TranslateTransform((Width - 270 * unit) / 2, (Height - 270 * unit) / 2);
            graphics.ScaleTransform(unit, unit);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            ClayTheme.Raised(graphics, new RectangleF(36, 40, 190, 190), ClayTheme.Lavender, 68, 1);
            ClayTheme.Raised(graphics, new RectangleF(201, 29, 42, 42), ClayTheme.Mint, 21, .6F);
            ClayTheme.Raised(graphics, new RectangleF(12, 192, 48, 48), ClayTheme.Peach, 24, .6F);
            using var pen = new Pen(ClayTheme.Accent, 6)
            {
                StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round
            };
            graphics.DrawArc(pen, 116, 83, 32, 32, 185, 260);
            graphics.DrawLine(pen, 135, 114, 135, 128);
            graphics.DrawLines(pen, [new PointF(135, 128), new PointF(78, 163),
                new PointF(78, 173), new PointF(192, 173), new PointF(192, 163), new PointF(135, 128)]);
            using var sparkle = new Pen(Color.White, 3) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            graphics.DrawLine(sparkle, 185, 79, 185, 96);
            graphics.DrawLine(sparkle, 177, 87, 193, 87);
            using var dot = new SolidBrush(Color.White);
            graphics.FillEllipse(dot, 73, 95, 8, 8);
            graphics.FillEllipse(dot, 202, 200, 6, 6);
        }
        finally { graphics.Restore(state); }
    }
}
