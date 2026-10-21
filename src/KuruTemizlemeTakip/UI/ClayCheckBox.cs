using System.Drawing.Drawing2D;

namespace KuruTemizlemeTakip.UI;

public class ClayCheckBox : CheckBox
{
    public ClayCheckBox()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
            | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw
            | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        var text = TextRenderer.MeasureText(Text, Font);
        float scale = DeviceDpi / 96F;
        return new Size(text.Width + (int)(38 * scale), Math.Max(text.Height, (int)(28 * scale)));
    }

    protected override void OnPaintBackground(PaintEventArgs e) => ClayTheme.PaintBackground(this, e.Graphics);

    protected override void OnPaint(PaintEventArgs e)
    {
        ClayTheme.PaintBackground(this, e.Graphics);
        float scale = DeviceDpi / 96F;
        var box = new RectangleF(3 * scale, (Height - 20 * scale) / 2, 20 * scale, 20 * scale);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = ClayTheme.Rounded(box, 6 * scale);
        using var fill = new SolidBrush(Checked ? ClayTheme.Lavender : ClayTheme.Surface);
        e.Graphics.FillPath(fill, path);
        using var border = new Pen(Focused && ShowFocusCues ? ClayTheme.Accent : Color.FromArgb(190, 187, 211), 1.5F * scale);
        e.Graphics.DrawPath(border, path);
        if (Checked)
        {
            using var check = new Pen(Enabled ? ClayTheme.Accent : ClayTheme.Muted, 2 * scale)
                { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            e.Graphics.DrawLines(check, [new PointF(box.Left + 5 * scale, box.Top + 10 * scale),
                new PointF(box.Left + 9 * scale, box.Top + 14 * scale),
                new PointF(box.Left + 16 * scale, box.Top + 6 * scale)]);
        }
        TextRenderer.DrawText(e.Graphics, Text, Font,
            new Rectangle((int)(32 * scale), 0, Math.Max(1, Width - (int)(32 * scale)), Height),
            Enabled ? ForeColor : ClayTheme.Muted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter
            | TextFormatFlags.SingleLine | TextFormatFlags.PreserveGraphicsClipping
            | TextFormatFlags.PreserveGraphicsTranslateTransform);
    }
}
