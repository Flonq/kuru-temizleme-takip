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
    public bool Navigation { get; set; }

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
        MinimumSize = new Size(84, 36);
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        Size text = TextRenderer.MeasureText(Text, Font);
        float scale = DeviceDpi / 96F;
        return new Size(Math.Max(MinimumSize.Width, text.Width + (int)(24 * scale)),
            Math.Max(MinimumSize.Height, text.Height + (int)((Compact ? 14 : 18) * scale)));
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
        var body = new RectangleF(0.5F, 0.5F, Width - 1, Height - 1);
        bool primary = Tone == ClayButtonTone.Primary;
        bool danger = Tone == ClayButtonTone.Danger;
        Color color = primary ? (Navigation ? ClayTheme.Selection : ClayTheme.Accent) : ClayTheme.Surface;
        Color border = Navigation || primary ? color : ClayTheme.Line;
        Color ink = primary ? (Navigation ? ClayTheme.Accent : Color.White) : danger ? ClayTheme.Danger : ClayTheme.Ink;
        if (!Enabled)
        {
            color = ClayTheme.Header;
            ink = ClayTheme.Muted;
            border = ClayTheme.Line;
        }
        else if (_hover || _pressed)
        {
            color = ClayTheme.Mix(color, primary && !Navigation ? Color.White : ClayTheme.Accent, _pressed ? .14F : .07F);
        }
        if (Focused && ShowFocusCues && Enabled) border = primary && !Navigation ? ClayTheme.Line : ClayTheme.Accent;
        ClayTheme.SurfacePaint(e.Graphics, body, color, border, 6 * scale);
        var textBounds = Rectangle.Round(body);
        textBounds.Inflate(-(int)(10 * scale), 0);
        TextRenderer.DrawText(e.Graphics, Text, Font, textBounds,
            ink, (Navigation ? TextFormatFlags.Left : TextFormatFlags.HorizontalCenter) | TextFormatFlags.VerticalCenter
            | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis
            | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform);
    }
}
