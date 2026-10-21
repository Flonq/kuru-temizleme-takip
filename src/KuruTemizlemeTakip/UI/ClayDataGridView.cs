using System.ComponentModel;

namespace KuruTemizlemeTakip.UI;

public class ClayDataGridView : DataGridView
{
    private string _emptyText = "Henüz müşteri yok.\nSoldaki formdan ilk kaydı ekleyin.";

    [DefaultValue("Henüz müşteri yok.\nSoldaki formdan ilk kaydı ekleyin.")]
    public string EmptyText { get => _emptyText; set { _emptyText = value; Invalidate(); } }

    public ClayDataGridView()
    {
        DoubleBuffered = true;
        BorderStyle = BorderStyle.None;
        EnableHeadersVisualStyles = false;
        BackgroundColor = ClayTheme.Surface;
        GridColor = Color.FromArgb(229, 231, 242);
        CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        ColumnHeadersHeight = 46;
        ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(232, 229, 245);
        ColumnHeadersDefaultCellStyle.ForeColor = ClayTheme.Ink;
        ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 229, 245);
        ColumnHeadersDefaultCellStyle.SelectionForeColor = ClayTheme.Ink;
        ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 6, 10, 6);
        ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        DefaultCellStyle.BackColor = ClayTheme.Surface;
        DefaultCellStyle.ForeColor = ClayTheme.Ink;
        DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 212, 247);
        DefaultCellStyle.SelectionForeColor = ClayTheme.Ink;
        DefaultCellStyle.Padding = new Padding(10, 9, 10, 9);
        AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 243, 252);
        RowTemplate.Height = 44;
    }

    protected override void OnCellPainting(DataGridViewCellPaintingEventArgs e)
    {
        base.OnCellPainting(e);
        if (e.Handled || e.RowIndex < 0 || e.ColumnIndex < 0) return;
        e.Paint(e.ClipBounds, e.PaintParts & ~DataGridViewPaintParts.Focus);
        e.Handled = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Rows.Count != 0) return;
        var bounds = new Rectangle(20, ColumnHeadersHeight + 20,
            Math.Max(1, ClientSize.Width - 40), Math.Max(1, ClientSize.Height - ColumnHeadersHeight - 40));
        TextRenderer.DrawText(e.Graphics, EmptyText, Font, bounds, ClayTheme.Muted,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak
            | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform);
    }
}
