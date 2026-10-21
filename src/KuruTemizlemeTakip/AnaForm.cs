namespace KuruTemizlemeTakip;

public partial class AnaForm : Form
{
    public AnaForm()
    {
        InitializeComponent();
    }

    private void MusterilerButton_Click(object? sender, EventArgs e)
    {
        using var ekran = new Forms.MusterilerForm();
        ekran.ShowDialog(this);
    }

    private void HizmetlerButton_Click(object? sender, EventArgs e)
    {
        using var ekran = new Forms.HizmetlerForm();
        ekran.ShowDialog(this);
    }
}
