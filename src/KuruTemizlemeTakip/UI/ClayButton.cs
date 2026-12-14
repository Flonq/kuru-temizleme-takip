using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace KuruTemizlemeTakip.UI;

public enum ClayButtonTone { Neutral, Primary, Danger }
public enum ClayNavIcon { None, Orders, Customers, Services, Overview }

public class ClayButton : Button
{
    private ClayButtonTone _tone;
    private ClayNavIcon _navIcon;
    private bool _hover;
    private bool _pressed;
    private bool _compact;
    private bool _filterPill;

    [DefaultValue(false)]
    public bool Navigation { get; set; }

    [DefaultValue(ClayNavIcon.None)]
    public ClayNavIcon NavIcon
    {
        get => _navIcon;
        set { _navIcon = value; Invalidate(); }
    }

    [DefaultValue(false)]
    public bool FilterPill
    {
        get => _filterPill;
        set { _filterPill = value; Parent?.PerformLayout(); Invalidate(); }
    }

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
        if (FilterPill)
        {
            return new Size(Math.Max(MinimumSize.Width, text.Width + (int)(16 * scale)),
                Math.Max(MinimumSize.Height, text.Height + (int)(10 * scale)));
        }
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

        if (Navigation)
        {
            PaintNavigation(e.Graphics, body, scale, primary);
            return;
        }

        Color color;
        Color border;
        Color ink;
        if (FilterPill)
        {
            color = primary ? ClayTheme.Selection : ClayTheme.Surface;
            border = primary ? ClayTheme.Accent : ClayTheme.Line;
            ink = primary ? ClayTheme.Accent : ClayTheme.Muted;
        }
        else
        {
            color = primary ? ClayTheme.Accent : ClayTheme.Surface;
            border = primary ? color : ClayTheme.Line;
            ink = primary ? Color.White : danger ? ClayTheme.Danger : ClayTheme.Ink;
        }

        if (!Enabled)
        {
            color = ClayTheme.Header;
            ink = ClayTheme.Muted;
            border = ClayTheme.Line;
        }
        else if (_hover || _pressed)
        {
            color = ClayTheme.Mix(color, primary && !FilterPill ? Color.White : ClayTheme.Accent, _pressed ? .14F : .07F);
        }
        if (Focused && ShowFocusCues && Enabled) border = primary && !FilterPill ? ClayTheme.Line : ClayTheme.Accent;
        ClayTheme.SurfacePaint(e.Graphics, body, color, border, (FilterPill ? 12 : 6) * scale);
        var textBounds = Rectangle.Round(body);
        int hPad = FilterPill ? (int)(6 * scale) : Width < (int)(48 * scale) ? (int)(2 * scale) : (int)(10 * scale);
        textBounds.Inflate(-hPad, 0);
        TextRenderer.DrawText(e.Graphics, Text, Font, textBounds,
            ink, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
            | TextFormatFlags.SingleLine | (Width < (int)(48 * scale) ? TextFormatFlags.Default : TextFormatFlags.EndEllipsis)
            | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform);
    }

    private void PaintNavigation(Graphics g, RectangleF body, float scale, bool active)
    {
        Color bg = active ? ClayTheme.SidebarActive : ClayTheme.Sidebar;
        if (!active && (_hover || _pressed))
            bg = _pressed ? ClayTheme.Mix(ClayTheme.SidebarHover, ClayTheme.SidebarActive, .45F) : ClayTheme.SidebarHover;
        else if (active && (_hover || _pressed))
            bg = ClayTheme.Mix(bg, Color.White, _pressed ? .12F : .06F);

        Color border = Focused && ShowFocusCues && Enabled ? Color.FromArgb(148, 210, 216) : bg;
        Color ink = active ? Color.White : ClayTheme.SidebarInk;

        ClayTheme.SurfacePaint(g, body, bg, border, 7 * scale);

        int iconOffset = 0;
        if (NavIcon != ClayNavIcon.None)
        {
            float size = 14F * scale;
            float ix = body.Left + 11F * scale;
            float iy = body.Top + (body.Height - size) / 2F;
            DrawNavIcon(g, NavIcon, new RectangleF(ix, iy, size, size), ink, scale);
            iconOffset = (int)(24 * scale);
        }

        var textBounds = new Rectangle(
            (int)(body.Left + 10 * scale) + iconOffset,
            (int)body.Top,
            Math.Max(1, (int)body.Width - (int)(18 * scale) - iconOffset),
            (int)body.Height);
        TextRenderer.DrawText(g, Text, Font, textBounds, ink,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter
            | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis
            | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform);
    }

    private static void DrawNavIcon(Graphics g, ClayNavIcon icon, RectangleF r, Color color, float scale)
    {
        var prev = g.SmoothingMode;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var pen = new Pen(color, Math.Max(1.3F, 1.5F * scale))
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };
        float x = r.X, y = r.Y, w = r.Width, h = r.Height;
        switch (icon)
        {
            case ClayNavIcon.Orders:
                g.DrawRectangle(pen, x + w * 0.14F, y + h * 0.12F, w * 0.72F, h * 0.78F);
                g.DrawLine(pen, x + w * 0.30F, y + h * 0.38F, x + w * 0.70F, y + h * 0.38F);
                g.DrawLine(pen, x + w * 0.30F, y + h * 0.58F, x + w * 0.70F, y + h * 0.58F);
                g.DrawLine(pen, x + w * 0.30F, y + h * 0.76F, x + w * 0.54F, y + h * 0.76F);
                break;
            case ClayNavIcon.Customers:
                g.DrawEllipse(pen, x + w * 0.28F, y + h * 0.10F, w * 0.44F, h * 0.44F);
                g.DrawArc(pen, x + w * 0.10F, y + h * 0.56F, w * 0.80F, h * 0.64F, 200, 140);
                break;
            case ClayNavIcon.Services:
                g.DrawArc(pen, x + w * 0.36F, y + h * 0.10F, w * 0.28F, h * 0.26F, 180, 220);
                g.DrawLine(pen, x + w * 0.50F, y + h * 0.36F, x + w * 0.10F, y + h * 0.72F);
                g.DrawLine(pen, x + w * 0.50F, y + h * 0.36F, x + w * 0.90F, y + h * 0.72F);
                g.DrawLine(pen, x + w * 0.10F, y + h * 0.72F, x + w * 0.90F, y + h * 0.72F);
                break;
            case ClayNavIcon.Overview:
                float gap = w * 0.14F, cell = (w - gap) / 2F;
                g.DrawRectangle(pen, x + 0.5F, y + 0.5F, cell - 1F, cell - 1F);
                g.DrawRectangle(pen, x + cell + gap, y + 0.5F, cell - 1F, cell - 1F);
                g.DrawRectangle(pen, x + 0.5F, y + cell + gap, cell - 1F, cell - 1F);
                g.DrawRectangle(pen, x + cell + gap, y + cell + gap, cell - 1F, cell - 1F);
                break;
        }
        g.SmoothingMode = prev;
    }
}
