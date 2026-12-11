using System.Globalization;
using KuruTemizlemeTakip.Models;
#if DEVEXPRESS
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
#endif

namespace KuruTemizlemeTakip.UI;

#if DEVEXPRESS
internal sealed partial class SiparisTablosu : GridControl
{
    private readonly GridView _gorunum;

    public SiparisTablosu()
    {
        _gorunum = new GridView(this);
        ViewCollection.Add(_gorunum);
        MainView = _gorunum;
        _gorunum.OptionsBehavior.Editable = false;
        _gorunum.OptionsView.ShowGroupPanel = false;
        _gorunum.OptionsView.ShowIndicator = false;
        _gorunum.Appearance.HeaderPanel.BackColor = ClayTheme.Header;
        _gorunum.Appearance.HeaderPanel.ForeColor = ClayTheme.Muted;
        _gorunum.Appearance.Row.BackColor = ClayTheme.Surface;
        _gorunum.Appearance.Row.ForeColor = ClayTheme.Ink;
        _gorunum.Appearance.FocusedRow.BackColor = ClayTheme.Selection;
        _gorunum.Appearance.FocusedRow.ForeColor = ClayTheme.Ink;
        _gorunum.Appearance.HideSelectionRow.BackColor = ClayTheme.Selection;
        _gorunum.Appearance.HideSelectionRow.ForeColor = ClayTheme.Ink;
        _gorunum.RowCellStyle += (_, e) =>
        {
            if (e.Column.FieldName != nameof(SiparisTabloSatiri.Durum) ||
                _gorunum.GetRow(e.RowHandle) is not SiparisTabloSatiri satir) return;
            (e.Appearance.BackColor, e.Appearance.ForeColor) = DurumRenkleri(satir.Siparis.Durum);
        };
        _gorunum.FocusedRowObjectChanged += (_, _) => SecimDegisti?.Invoke(this, EventArgs.Empty);

        foreach (var sutun in SiparisTabloSatiri.Sutunlar)
        {
            var kolon = _gorunum.Columns.AddVisible(sutun.Alan, sutun.Baslik);
            kolon.Width = sutun.Oran;
            if (sutun.Alan == nameof(SiparisTabloSatiri.Tutar))
            {
                kolon.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
                kolon.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            }
        }
    }

    public event EventHandler? SecimDegisti;
    public Siparis? Secili => (_gorunum.GetFocusedRow() as SiparisTabloSatiri)?.Siparis;

    public void SecimiTemizle() => _gorunum.FocusedRowHandle = GridControl.InvalidRowHandle;

    public void Doldur(List<Siparis> siparisler, int? secim)
    {
        var satirlar = siparisler.Select(s => new SiparisTabloSatiri(s)).ToList();
        DataSource = satirlar;
        int indeks = satirlar.FindIndex(s => s.No == secim);
        if (indeks >= 0) _gorunum.FocusedRowHandle = _gorunum.GetRowHandle(indeks);
        else SecimiTemizle();
    }
}
#else
internal sealed partial class SiparisTablosu : ClayDataGridView
{
    public SiparisTablosu()
    {
        EmptyText = "Gösterilecek sipariş bulunamadı.";
        AutoGenerateColumns = false;
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        ReadOnly = true;
        RowHeadersVisible = false;
        SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        MultiSelect = false;
        AllowUserToAddRows = false;
        AllowUserToDeleteRows = false;
        foreach (var sutun in SiparisTabloSatiri.Sutunlar)
        {
            var kolon = new DataGridViewTextBoxColumn
            {
                HeaderText = sutun.Baslik, DataPropertyName = sutun.Alan, FillWeight = sutun.Oran,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            if (sutun.Alan == nameof(SiparisTabloSatiri.Tutar))
            {
                kolon.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                kolon.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            Columns.Add(kolon);
        }
        CurrentCellChanged += (_, _) => SecimDegisti?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler? SecimDegisti;
    public Siparis? Secili => (CurrentRow?.DataBoundItem as SiparisTabloSatiri)?.Siparis;

    public void SecimiTemizle()
    {
        CurrentCell = null;
        ClearSelection();
    }

    public void Doldur(List<Siparis> siparisler, int? secim)
    {
        var satirlar = siparisler.Select(s => new SiparisTabloSatiri(s)).ToList();
        DataSource = satirlar;
        int indeks = satirlar.FindIndex(s => s.No == secim);
        if (indeks >= 0 && indeks < Rows.Count) CurrentCell = Rows[indeks].Cells[0];
        else SecimiTemizle();
    }

    protected override void OnCellPainting(DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 ||
            Columns[e.ColumnIndex].DataPropertyName != nameof(SiparisTabloSatiri.Durum) ||
            Rows[e.RowIndex].DataBoundItem is not SiparisTabloSatiri satir)
        {
            base.OnCellPainting(e);
            return;
        }
        e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground |
            DataGridViewPaintParts.Border);
        if (e.Graphics is null) return;

        var font = e.CellStyle?.Font ?? Font;
        float scale = DeviceDpi / 96F;
        int genislik = Math.Min(e.CellBounds.Width - (int)(13 * scale),
            TextRenderer.MeasureText(satir.Durum, font).Width + (int)(14 * scale));
        var etiket = new Rectangle(e.CellBounds.Left + (int)(8 * scale),
            e.CellBounds.Top + (e.CellBounds.Height - (int)(23 * scale)) / 2, Math.Max(1, genislik), (int)(23 * scale));
        var (zemin, metin) = DurumRenkleri(satir.Siparis.Durum);
        ClayTheme.SurfacePaint(e.Graphics, etiket, zemin, zemin, 5 * scale);
        TextRenderer.DrawText(e.Graphics, satir.Durum, font, etiket, metin,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
            TextFormatFlags.EndEllipsis | TextFormatFlags.PreserveGraphicsClipping);
        e.Handled = true;
    }
}
#endif

internal sealed partial class SiparisTablosu
{
    public static (Color Zemin, Color Metin) DurumRenkleri(SiparisDurumu durum) => durum switch
    {
        SiparisDurumu.Temizleniyor => (Color.FromArgb(255, 244, 221), Color.FromArgb(114, 70, 22)),
        SiparisDurumu.Hazir => (Color.FromArgb(227, 244, 233), Color.FromArgb(31, 91, 56)),
        SiparisDurumu.TeslimEdildi => (ClayTheme.Selection, ClayTheme.Accent),
        _ => (Color.FromArgb(235, 240, 244), Color.FromArgb(60, 83, 106))
    };
}

internal sealed record SiparisTabloSatiri(Siparis Siparis)
{
    public static readonly (string Alan, string Baslik, int Oran)[] Sutunlar =
    [
        (nameof(Kod), "Sipariş", 66), (nameof(Musteri), "Müşteri", 143),
        (nameof(Durum), "Durum", 115), (nameof(Teslim), "Teslim tarihi", 100),
        (nameof(Tutar), "Tutar", 84)
    ];

    public int No => Siparis.Id;
    public string Kod => $"#{No:D4}";
    public string Musteri => Siparis.Musteri.AdSoyad;
    public string Durum => Siparis.DurumAdi;
    public string Teslim => Siparis.TeslimTarihi.ToString("dd.MM.yyyy");
    public string Tutar => Siparis.Toplam.ToString("C2", CultureInfo.GetCultureInfo("tr-TR"));
}
