using System.Globalization;
using KuruTemizlemeTakip.Models;
#if DEVEXPRESS
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
#endif

namespace KuruTemizlemeTakip.UI;

#if DEVEXPRESS
internal sealed class SiparisTablosu : GridControl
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
        _gorunum.OptionsView.EnableAppearanceEvenRow = true;
        _gorunum.Appearance.EvenRow.BackColor = Color.FromArgb(242, 243, 252);
        _gorunum.Appearance.Row.BackColor = ClayTheme.Surface;
        _gorunum.Appearance.Row.ForeColor = ClayTheme.Ink;
        _gorunum.Appearance.FocusedRow.BackColor = Color.FromArgb(220, 212, 247);
        _gorunum.Appearance.FocusedRow.ForeColor = ClayTheme.Ink;
        _gorunum.FocusedRowObjectChanged += (_, _) => SecimDegisti?.Invoke(this, EventArgs.Empty);

        foreach (var sutun in SiparisTabloSatiri.Sutunlar)
        {
            var kolon = _gorunum.Columns.AddVisible(sutun.Alan, sutun.Baslik);
            kolon.Width = sutun.Oran;
        }
    }

    public event EventHandler? SecimDegisti;
    public Siparis? Secili => (_gorunum.GetFocusedRow() as SiparisTabloSatiri)?.Siparis;

    public void Doldur(List<Siparis> siparisler, int? secim)
    {
        var satirlar = siparisler.Select(s => new SiparisTabloSatiri(s)).ToList();
        DataSource = satirlar;
        int indeks = satirlar.FindIndex(s => s.No == secim);
        if (indeks >= 0) _gorunum.FocusedRowHandle = _gorunum.GetRowHandle(indeks);
    }
}
#else
internal sealed class SiparisTablosu : ClayDataGridView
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
            Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = sutun.Baslik, DataPropertyName = sutun.Alan, FillWeight = sutun.Oran,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
        }
        SelectionChanged += (_, _) => SecimDegisti?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler? SecimDegisti;
    public Siparis? Secili => (CurrentRow?.DataBoundItem as SiparisTabloSatiri)?.Siparis;

    public void Doldur(List<Siparis> siparisler, int? secim)
    {
        var satirlar = siparisler.Select(s => new SiparisTabloSatiri(s)).ToList();
        DataSource = satirlar;
        int indeks = satirlar.FindIndex(s => s.No == secim);
        if (indeks >= 0 && indeks < Rows.Count) CurrentCell = Rows[indeks].Cells[0];
    }
}
#endif

internal sealed record SiparisTabloSatiri(Siparis Siparis)
{
    public static readonly (string Alan, string Baslik, int Oran)[] Sutunlar =
    [
        (nameof(No), "No", 55), (nameof(Musteri), "Müşteri", 145),
        (nameof(Durum), "Durum", 106), (nameof(Teslim), "Planlanan", 90),
        (nameof(Tutar), "Tutar", 100)
    ];

    public int No => Siparis.Id;
    public string Musteri => Siparis.Musteri.AdSoyad;
    public string Durum => Siparis.DurumAdi;
    public string Teslim => Siparis.TeslimTarihi.ToString("dd.MM.yyyy");
    public string Tutar => Siparis.Toplam.ToString("C2", CultureInfo.GetCultureInfo("tr-TR"));
}
