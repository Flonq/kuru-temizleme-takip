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
        GridColor = ClayTheme.Line;
        CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        ColumnHeadersHeight = 38;
        ColumnHeadersDefaultCellStyle.BackColor = ClayTheme.Header;
        ColumnHeadersDefaultCellStyle.ForeColor = ClayTheme.Muted;
        ColumnHeadersDefaultCellStyle.SelectionBackColor = ClayTheme.Header;
        ColumnHeadersDefaultCellStyle.SelectionForeColor = ClayTheme.Muted;
        ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 4, 8, 4);
        ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        DefaultCellStyle.BackColor = ClayTheme.Surface;
        DefaultCellStyle.ForeColor = ClayTheme.Ink;
        DefaultCellStyle.SelectionBackColor = ClayTheme.Selection;
        DefaultCellStyle.SelectionForeColor = ClayTheme.Ink;
        DefaultCellStyle.Padding = new Padding(8, 7, 8, 7);
        RowTemplate.Height = 40;
    }

    internal void SiraSutununuAyarla(DataGridViewColumn sutun)
    {
        sutun.SortMode = DataGridViewColumnSortMode.NotSortable;
        CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex != sutun.Index) return;
            e.Value = (e.RowIndex + 1).ToString();
            e.FormattingApplied = true;
        };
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
