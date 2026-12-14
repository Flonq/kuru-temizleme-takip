using System.Drawing.Drawing2D;
using System.Globalization;
using KuruTemizlemeTakip.Models;
#if DEVEXPRESS
using DevExpress.Utils;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
#endif

namespace KuruTemizlemeTakip.UI;

#if DEVEXPRESS
internal sealed partial class SiparisTablosu : GridControl
{
    private readonly GridView _gorunum;
    private readonly System.Windows.Forms.Timer _vurguZamani = new() { Interval = 180 };
    private int? _vurgulananId;

    public SiparisTablosu()
    {
        BackColor = ClayTheme.Surface;
        _gorunum = new GridView(this);
        ViewCollection.Add(_gorunum);
        MainView = _gorunum;
        _gorunum.BorderStyle = BorderStyles.NoBorder;
        _gorunum.OptionsBehavior.Editable = false;
        _gorunum.OptionsView.ShowGroupPanel = false;
        _gorunum.OptionsView.ShowIndicator = false;
        _gorunum.OptionsView.ShowVerticalLines = DefaultBoolean.False;
        _gorunum.OptionsView.ShowHorizontalLines = DefaultBoolean.True;
        _gorunum.OptionsView.ColumnAutoWidth = true;
        _gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        _gorunum.FocusRectStyle = DrawFocusRectStyle.RowFocus;
        _gorunum.RowHeight = 42;
        _gorunum.ColumnPanelRowHeight = 36;

        _gorunum.Appearance.Empty.BackColor = ClayTheme.Surface;
        _gorunum.Appearance.Empty.Options.UseBackColor = true;
        _gorunum.Appearance.HorzLine.BackColor = ClayTheme.Line;
        _gorunum.Appearance.HorzLine.Options.UseBackColor = true;
        _gorunum.Appearance.HeaderPanel.BackColor = ClayTheme.Header;
        _gorunum.Appearance.HeaderPanel.ForeColor = ClayTheme.Muted;
        _gorunum.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        _gorunum.Appearance.HeaderPanel.Options.UseBackColor = true;
        _gorunum.Appearance.HeaderPanel.Options.UseForeColor = true;
        _gorunum.Appearance.HeaderPanel.Options.UseFont = true;
        _gorunum.Appearance.Row.BackColor = ClayTheme.Surface;
        _gorunum.Appearance.Row.ForeColor = ClayTheme.Ink;
        _gorunum.Appearance.Row.Font = new Font("Segoe UI", 9.5F);
        _gorunum.Appearance.Row.Options.UseBackColor = true;
        _gorunum.Appearance.Row.Options.UseForeColor = true;
        _gorunum.Appearance.Row.Options.UseFont = true;
        _gorunum.Appearance.FocusedRow.BackColor = ClayTheme.Selection;
        _gorunum.Appearance.FocusedRow.ForeColor = ClayTheme.Ink;
        _gorunum.Appearance.FocusedRow.Options.UseBackColor = true;
        _gorunum.Appearance.FocusedRow.Options.UseForeColor = true;
        _gorunum.Appearance.HideSelectionRow.BackColor = ClayTheme.Selection;
        _gorunum.Appearance.HideSelectionRow.ForeColor = ClayTheme.Ink;
        _gorunum.Appearance.HideSelectionRow.Options.UseBackColor = true;
        _gorunum.Appearance.HideSelectionRow.Options.UseForeColor = true;

        _gorunum.RowStyle += (_, e) =>
        {
            if (_vurgulananId is not { } id ||
                _gorunum.GetRow(e.RowHandle) is not SiparisTabloSatiri satir ||
                satir.No != id) return;
            e.Appearance.BackColor = ClayTheme.HighlightFlash;
            e.HighPriority = true;
        };
        _gorunum.CustomDrawCell += DurumHucresiniCiz;
        _gorunum.FocusedRowObjectChanged += (_, _) => SecimDegisti?.Invoke(this, EventArgs.Empty);

        foreach (var sutun in SiparisTabloSatiri.Sutunlar)
        {
            var kolon = _gorunum.Columns.AddVisible(sutun.Alan, sutun.Baslik);
            kolon.Width = sutun.Oran;
            kolon.OptionsColumn.AllowEdit = false;
            if (sutun.Alan == nameof(SiparisTabloSatiri.Kod))
            {
                kolon.AppearanceCell.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                kolon.AppearanceCell.ForeColor = ClayTheme.Accent;
                kolon.AppearanceCell.Options.UseFont = true;
                kolon.AppearanceCell.Options.UseForeColor = true;
            }
            else if (sutun.Alan == nameof(SiparisTabloSatiri.Tutar))
            {
                kolon.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far;
                kolon.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far;
                kolon.AppearanceCell.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                kolon.AppearanceCell.Options.UseFont = true;
            }
        }

        _vurguZamani.Tick += (_, _) =>
        {
            _vurguZamani.Stop();
            _vurgulananId = null;
            if (!IsDisposed) _gorunum.RefreshData();
        };
    }

    public event EventHandler? SecimDegisti;
    public Siparis? Secili => (_gorunum.GetFocusedRow() as SiparisTabloSatiri)?.Siparis;

    public void SecimiTemizle() => _gorunum.FocusedRowHandle = GridControl.InvalidRowHandle;

    public void SatiriVurgula(int siparisId)
    {
        _vurguZamani.Stop();
        _vurgulananId = siparisId;
        _gorunum.RefreshData();
        _vurguZamani.Start();
    }

    public void Doldur(List<Siparis> siparisler, int? secim)
    {
        var satirlar = siparisler.Select(s => new SiparisTabloSatiri(s)).ToList();
        DataSource = satirlar;
        int indeks = satirlar.FindIndex(s => s.No == secim);
        if (indeks >= 0) _gorunum.FocusedRowHandle = _gorunum.GetRowHandle(indeks);
        else SecimiTemizle();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _vurguZamani.Dispose();
        base.Dispose(disposing);
    }

    private void DurumHucresiniCiz(object? sender, RowCellCustomDrawEventArgs e)
    {
        if (e.Column.FieldName != nameof(SiparisTabloSatiri.Durum) ||
            _gorunum.GetRow(e.RowHandle) is not SiparisTabloSatiri satir) return;

        bool vurgulu = _vurgulananId == satir.No;
        bool secili = e.RowHandle == _gorunum.FocusedRowHandle;
        Color satirZemini = vurgulu ? ClayTheme.HighlightFlash : secili ? ClayTheme.Selection : ClayTheme.Surface;
        using (var bg = new SolidBrush(satirZemini))
            e.Graphics.FillRectangle(bg, e.Bounds);

        DurumEtiketiniCiz(e.Graphics, e.Bounds, satir.Siparis.Durum, satir.Durum,
            e.Appearance.Font ?? Font, DeviceDpi / 96F);
        e.Handled = true;
    }
}
#else
internal sealed partial class SiparisTablosu : ClayDataGridView
{
    private readonly System.Windows.Forms.Timer _vurguZamani = new() { Interval = 180 };
    private int? _vurgulananId;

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
        RowTemplate.Height = 42;
        ColumnHeadersHeight = 36;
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
        RowPrePaint += (_, e) =>
        {
            if (e.RowIndex < 0 || Rows[e.RowIndex].DataBoundItem is not SiparisTabloSatiri satir) return;
            Rows[e.RowIndex].DefaultCellStyle.BackColor = _vurgulananId == satir.No ? ClayTheme.HighlightFlash : ClayTheme.Surface;
        };
        _vurguZamani.Tick += (_, _) =>
        {
            _vurguZamani.Stop();
            _vurgulananId = null;
            if (!IsDisposed) Invalidate();
        };
    }

    public event EventHandler? SecimDegisti;
    public Siparis? Secili => (CurrentRow?.DataBoundItem as SiparisTabloSatiri)?.Siparis;

    public void SecimiTemizle()
    {
        CurrentCell = null;
        ClearSelection();
    }

    public void SatiriVurgula(int siparisId)
    {
        _vurguZamani.Stop();
        _vurgulananId = siparisId;
        Invalidate();
        _vurguZamani.Start();
    }

    public void Doldur(List<Siparis> siparisler, int? secim)
    {
        var satirlar = siparisler.Select(s => new SiparisTabloSatiri(s)).ToList();
        DataSource = satirlar;
        int indeks = satirlar.FindIndex(s => s.No == secim);
        if (indeks >= 0 && indeks < Rows.Count) CurrentCell = Rows[indeks].Cells[0];
        else SecimiTemizle();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _vurguZamani.Dispose();
        base.Dispose(disposing);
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

        DurumEtiketiniCiz(e.Graphics, e.CellBounds, satir.Siparis.Durum, satir.Durum,
            e.CellStyle?.Font ?? Font, DeviceDpi / 96F);
        e.Handled = true;
    }
}
#endif

internal sealed partial class SiparisTablosu
{
    public static (Color Zemin, Color Metin, Color Cizgi) DurumRenkleri(SiparisDurumu durum) => durum switch
    {
        SiparisDurumu.Temizleniyor => (Color.FromArgb(255, 244, 224), Color.FromArgb(146, 86, 18), Color.FromArgb(242, 207, 152)),
        SiparisDurumu.Hazir => (Color.FromArgb(228, 246, 236), Color.FromArgb(26, 108, 66), Color.FromArgb(169, 224, 193)),
        SiparisDurumu.TeslimEdildi => (Color.FromArgb(234, 243, 248), Color.FromArgb(27, 86, 117), Color.FromArgb(177, 211, 230)),
        _ => (Color.FromArgb(237, 241, 246), Color.FromArgb(63, 82, 100), Color.FromArgb(201, 212, 224))
    };

    internal static void DurumEtiketiniCiz(Graphics g, Rectangle hucre, SiparisDurumu durum, string metin, Font baseFont, float scale)
    {
        using var font = new Font(baseFont.FontFamily, 8.5F, FontStyle.Bold);
        var (zemin, yazi, cizgi) = DurumRenkleri(durum);
        int metinGenisligi = TextRenderer.MeasureText(metin, font).Width;
        int genislik = Math.Min(hucre.Width - (int)(8 * scale), metinGenisligi + (int)(20 * scale));
        int yukseklik = Math.Min(hucre.Height - (int)(6 * scale), (int)(24 * scale));
        if (genislik < 16 || yukseklik < 14) return;

        var etiket = new Rectangle(
            hucre.Left + (int)(4 * scale),
            hucre.Top + (hucre.Height - yukseklik) / 2,
            genislik, yukseklik);
        ClayTheme.SurfacePaint(g, etiket, zemin, cizgi, yukseklik / 2F);

        TextRenderer.DrawText(g, metin, font, etiket, yazi,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
            TextFormatFlags.EndEllipsis | TextFormatFlags.PreserveGraphicsClipping);
    }
}

internal sealed record SiparisTabloSatiri(Siparis Siparis)
{
    public static readonly (string Alan, string Baslik, int Oran)[] Sutunlar =
    [
        (nameof(Kod), "Sipariş", 68), (nameof(Musteri), "Müşteri", 146),
        (nameof(Durum), "Durum", 118), (nameof(Teslim), "Teslim", 94),
        (nameof(Tutar), "Tutar", 84)
    ];

    public int No => Siparis.Id;
    public string Kod => $"#{No:D4}";
    public string Musteri => Siparis.Musteri.AdSoyad;
    public string Durum => Siparis.DurumAdi;
    public string Teslim => Siparis.TeslimTarihi.ToString("dd.MM.yyyy");
    public string Tutar => Siparis.Toplam.ToString("C2", CultureInfo.GetCultureInfo("tr-TR"));
}
