using System.ComponentModel;

namespace KuruTemizlemeTakip.UI;

public enum ClayButtonTone { Neutral, Primary, Danger }

public class ClayButton : Button
{
    private ClayButtonTone _tone;
    private bool _hover;
    private bool _pressed;
    private bool _compact;

    [DefaultValue(false)]
    public bool Compact
    {
        get => _compact;
        set { _compact = value; Parent?.PerformLayout(); Invalidate(); }
    }

    [DefaultValue(ClayButtonTone.Neutral)]
    public ClayButtonTone Tone
    {
        get => _tone;
        set { _tone = value; Invalidate(); }
    }

    public ClayButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
            | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw
            | ControlStyles.SupportsTransparentBackColor, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        UseVisualStyleBackColor = false;
        BackColor = ClayTheme.Surface;
        ForeColor = ClayTheme.Ink;
        Cursor = Cursors.Hand;
        MinimumSize = new Size(150, 58);
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        Size text = TextRenderer.MeasureText(Text, Font);
        return new Size(Math.Max(MinimumSize.Width, text.Width + (Compact ? 32 : 48)),
            Math.Max(MinimumSize.Height, text.Height + (Compact ? 20 : 34)));
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; base.OnMouseEnter(e); Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { _hover = _pressed = false; base.OnMouseLeave(e); Invalidate(); }
    protected override void OnMouseDown(MouseEventArgs e) { _pressed = e.Button == MouseButtons.Left; base.OnMouseDown(e); Invalidate(); }
    protected override void OnMouseUp(MouseEventArgs e) { _pressed = false; base.OnMouseUp(e); Invalidate(); }
    protected override void OnKeyDown(KeyEventArgs e) { if (e.KeyCode == Keys.Space) _pressed = true; base.OnKeyDown(e); Invalidate(); }
    protected override void OnKeyUp(KeyEventArgs e) { _pressed = false; base.OnKeyUp(e); Invalidate(); }
    protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }
    protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
    protected override void OnLostFocus(EventArgs e) { _pressed = false; base.OnLostFocus(e); Invalidate(); }

    protected override void OnPaintBackground(PaintEventArgs e) => ClayTheme.PaintBackground(this, e.Graphics);

    protected override void OnPaint(PaintEventArgs e)
    {
        // ButtonBase bazı canlı WM_PAINT yollarında arka planı atlayabilir.
        // Her kareyi baştan doldurmak siyah tamponu ve önceki kare izlerini önler.
        ClayTheme.PaintBackground(this, e.Graphics);
        float scale = DeviceDpi / 96F;
        var body = new RectangleF(7 * scale, 4 * scale, Width - 19 * scale, Height - (Compact ? 14 : 19) * scale);
        if (_pressed && Enabled) body.Offset(1 * scale, 2 * scale);
        Color color = Tone switch
        {
            ClayButtonTone.Primary => ClayTheme.Lavender,
            ClayButtonTone.Danger => ClayTheme.Peach,
            _ => ClayTheme.Surface
        };
        if (!Enabled) color = ClayTheme.Mix(color, ClayTheme.Canvas, .6F);
        else if (_hover) color = ClayTheme.Mix(color, Color.White, .16F);
        ClayTheme.Raised(e.Graphics, body, color, 16 * scale, scale);
        var textBounds = Rectangle.Round(body);
        textBounds.Inflate(-(int)(10 * scale), 0);
        TextRenderer.DrawText(e.Graphics, Text, Font, textBounds,
            Enabled ? ClayTheme.Ink : ClayTheme.Muted,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
            | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis
            | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform);
        if (Focused && ShowFocusCues && Enabled)
        {
            var focus = body;
            focus.Inflate(-3 * scale, -3 * scale);
            using var path = ClayTheme.Rounded(focus, 13 * scale);
            using var pen = new Pen(Color.FromArgb(170, ClayTheme.Accent), 1.5F * scale);
            e.Graphics.DrawPath(pen, path);
        }
    }
}
