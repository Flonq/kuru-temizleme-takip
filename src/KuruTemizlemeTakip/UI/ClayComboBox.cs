using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace KuruTemizlemeTakip.UI;

public class ClayComboBox : Control, IMessageFilter
{
    private static readonly Color InputColor = Color.FromArgb(239, 240, 250);
    private int _selectedIndex = -1;
    private int _highlightedIndex;
    private OptionsSurface? _options;
    private Form? _host;

    public ClayComboBox()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
            | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw
            | ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable, true);
        BackColor = Color.Transparent;
        MinimumSize = new Size(0, 40);
        Size = new Size(260, 40);
        TabStop = true;
        Cursor = Cursors.Hand;
        AccessibleRole = AccessibleRole.ComboBox;
        Items = new OptionCollection(this);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public OptionCollection Items { get; }

    [DefaultValue(-1)]
    public int SelectedIndex
    {
        get => _selectedIndex;
        set
        {
            if (value < -1 || value >= Items.Count) throw new ArgumentOutOfRangeException(nameof(value));
            if (_selectedIndex == value) return;
            _selectedIndex = value;
            Text = SelectedItem?.ToString() ?? string.Empty;
            Invalidate();
            SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
            AccessibilityNotifyClients(AccessibleEvents.ValueChange, -1);
        }
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public object? SelectedItem
    {
        get => _selectedIndex >= 0 ? Items[_selectedIndex] : null;
        set => SelectedIndex = value is null ? -1 : Items.IndexOf(value);
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Acik => _options is not null;

    public event EventHandler? SelectedIndexChanged;

    public void ListeyiAc()
    {
        if (Acik || !Enabled || Items.Count == 0 || FindForm() is not { } form) return;
        Focus();
        _host = form;
        _highlightedIndex = Math.Max(0, SelectedIndex);
        float scale = DeviceDpi / 96F;
        _options = new OptionsSurface(this)
        {
            Name = "birimSecenekleri", Size = new Size(Width, (int)((28 + Items.Count * 40) * scale)),
            TabStop = false
        };
        Control container = form;
        for (Control? parent = Parent; parent is not null; parent = parent.Parent)
            if (parent is ClayCard card) { container = card; break; }
        Point location = container.PointToClient(PointToScreen(new Point(0, Height)));
        if (location.Y + _options.Height > container.ClientSize.Height)
            location.Y = container.PointToClient(PointToScreen(Point.Empty)).Y - _options.Height;
        location.X = Math.Clamp(location.X, 0, Math.Max(0, container.ClientSize.Width - _options.Width));
        location.Y = Math.Max(0, location.Y);
        _options.Location = location;
        container.Controls.Add(_options);
        _options.BringToFront();
        form.Deactivate += HostChanged;
        form.Resize += HostChanged;
        Application.AddMessageFilter(this);
        Invalidate();
    }

    public void ListeyiKapat()
    {
        if (_options is null) return;
        Application.RemoveMessageFilter(this);
        if (_host is not null)
        {
            _host.Deactivate -= HostChanged;
            _host.Resize -= HostChanged;
        }
        var options = _options;
        _options = null;
        _host = null;
        options.Parent?.Controls.Remove(options);
        options.Dispose();
        Invalidate();
    }

    private void HostChanged(object? sender, EventArgs e) => ListeyiKapat();

    bool IMessageFilter.PreFilterMessage(ref Message message)
    {
        // Dışarı tıklama ve kaydırma, uygulama içindeki seçenek panelini kapatır.
        if (message.Msg is 0x0201 or 0x0204 or 0x00A1 or 0x020A)
        {
            var target = FromHandle(message.HWnd);
            bool inside = target == this || (target is not null && _options?.Contains(target) == true)
                || target == _options;
            if (!inside) ListeyiKapat();
        }
        return false;
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left) return;
        Focus();
        if (Acik) ListeyiKapat(); else ListeyiAc();
    }

    protected override bool IsInputKey(Keys keyData)
        => (keyData & Keys.KeyCode) is Keys.Up or Keys.Down or Keys.Home or Keys.End
            || base.IsInputKey(keyData);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode is Keys.Enter or Keys.Space || (e.KeyCode == Keys.Escape && Acik))
        { ProcessDialogKey(e.KeyData); e.Handled = e.SuppressKeyPress = true; return; }
        if (e.KeyCode == Keys.F4 || (e.Alt && e.KeyCode == Keys.Down))
        { if (Acik) ListeyiKapat(); else ListeyiAc(); e.Handled = e.SuppressKeyPress = true; return; }
        if (Items.Count == 0 || e.KeyCode is not (Keys.Up or Keys.Down or Keys.Home or Keys.End)) return;
        int index = Acik ? _highlightedIndex : SelectedIndex;
        index = e.KeyCode switch
        {
            Keys.Up => Math.Max(0, index - 1),
            Keys.Down => Math.Min(Items.Count - 1, index + 1),
            Keys.Home => 0,
            _ => Items.Count - 1
        };
        if (Acik) { _highlightedIndex = index; _options?.Invalidate(); }
        else SelectedIndex = index;
        e.Handled = e.SuppressKeyPress = true;
    }

    protected override bool ProcessDialogKey(Keys keyData)
    {
        var key = keyData & Keys.KeyCode;
        if (key is Keys.Enter or Keys.Space)
        {
            if (Acik) Sec(_highlightedIndex); else ListeyiAc();
            return true;
        }
        if (key == Keys.Escape && Acik) { ListeyiKapat(); return true; }
        if (key == Keys.Tab) ListeyiKapat();
        return base.ProcessDialogKey(keyData);
    }

    private void Sec(int index)
    {
        SelectedIndex = index;
        ListeyiKapat();
        Focus();
    }

    protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); ListeyiKapat(); Invalidate(); }
    protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
    protected override void OnVisibleChanged(EventArgs e) { base.OnVisibleChanged(e); if (!Visible) ListeyiKapat(); }
    protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); if (!Enabled) ListeyiKapat(); Invalidate(); }
    protected override void Dispose(bool disposing) { if (disposing) ListeyiKapat(); base.Dispose(disposing); }
    protected override void OnPaintBackground(PaintEventArgs e) => ClayTheme.PaintBackground(this, e.Graphics);

    protected override void OnPaint(PaintEventArgs e)
    {
        ClayTheme.PaintBackground(this, e.Graphics);
        float scale = DeviceDpi / 96F;
        var body = new RectangleF(scale, scale, Width - 3 * scale, Height - 3 * scale);
        if (body.Width < 2 || body.Height < 2) return;
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = ClayTheme.Rounded(body, 13 * scale);
        using var fill = new SolidBrush(InputColor);
        e.Graphics.FillPath(fill, path);
        using var bevel = new LinearGradientBrush(body, Color.FromArgb(35, 118, 110, 157), Color.FromArgb(240, Color.White), 65F);
        using var border = new Pen(bevel, 2 * scale);
        e.Graphics.DrawPath(border, path);
        if (Focused || Acik)
        {
            using var focus = new Pen(Color.FromArgb(165, ClayTheme.Accent), 1.5F * scale);
            e.Graphics.DrawPath(focus, path);
        }
        TextRenderer.DrawText(e.Graphics, Text, Font,
            new Rectangle((int)(16 * scale), 0, Math.Max(1, Width - (int)(60 * scale)), Height),
            Enabled ? ClayTheme.Ink : ClayTheme.Muted,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
            | TextFormatFlags.EndEllipsis | TextFormatFlags.PreserveGraphicsClipping
            | TextFormatFlags.PreserveGraphicsTranslateTransform);
        float x = Width - 24 * scale, y = Height / 2F;
        float direction = Acik ? -1 : 1;
        using var arrow = new Pen(Enabled ? ClayTheme.Accent : ClayTheme.Muted, 2 * scale)
            { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        e.Graphics.DrawLines(arrow, [new PointF(x - 5 * scale, y - 2 * scale * direction),
            new PointF(x, y + 3 * scale * direction), new PointF(x + 5 * scale, y - 2 * scale * direction)]);
    }

    public sealed class OptionCollection(ClayComboBox owner) : Collection<object>
    {
        public void AddRange(object[] values) { foreach (var value in values) Add(value); }
        protected override void ClearItems() { owner.ListeyiKapat(); owner.SelectedIndex = -1; base.ClearItems(); }
        protected override void InsertItem(int index, object item)
        { owner.ListeyiKapat(); base.InsertItem(index, item); if (owner.SelectedIndex >= index) owner._selectedIndex++; owner.Invalidate(); }
        protected override void RemoveItem(int index)
        { owner.ListeyiKapat(); owner.SelectedIndex = -1; base.RemoveItem(index); owner.Invalidate(); }
        protected override void SetItem(int index, object item)
        { owner.ListeyiKapat(); base.SetItem(index, item); if (owner.SelectedIndex == index) owner.Text = item.ToString() ?? ""; owner.Invalidate(); }
    }

    private sealed class OptionsSurface : ClayCard
    {
        private readonly ClayComboBox _owner;
        public OptionsSurface(ClayComboBox owner) { _owner = owner; BackColor = ClayTheme.Canvas; Padding = Padding.Empty; }
        private RectangleF Row(int index)
        {
            float scale = DeviceDpi / 96F;
            return new RectangleF(16 * scale, (14 + index * 40) * scale, Width - 38 * scale, 38 * scale);
        }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            for (int i = 0; i < _owner.Items.Count; i++)
                if (Row(i).Contains(e.Location)) { _owner._highlightedIndex = i; Invalidate(); break; }
        }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            for (int i = 0; i < _owner.Items.Count; i++)
                if (Row(i).Contains(e.Location)) { _owner.Sec(i); break; }
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            float scale = DeviceDpi / 96F;
            for (int i = 0; i < _owner.Items.Count; i++)
            {
                var row = Row(i);
                if (_owner._highlightedIndex == i)
                {
                    using var path = ClayTheme.Rounded(row, 10 * scale);
                    using var fill = new SolidBrush(Color.FromArgb(226, 219, 248));
                    e.Graphics.FillPath(fill, path);
                }
                var text = Rectangle.Round(row); text.Inflate(-(int)(12 * scale), 0);
                TextRenderer.DrawText(e.Graphics, _owner.Items[i].ToString(), _owner.Font, text,
                    ClayTheme.Ink, TextFormatFlags.Left | TextFormatFlags.VerticalCenter
                    | TextFormatFlags.SingleLine | TextFormatFlags.PreserveGraphicsClipping
                    | TextFormatFlags.PreserveGraphicsTranslateTransform);
            }
        }
    }
}
