namespace KuruTemizlemeTakip;

public partial class AnaForm : Form
{
    public AnaForm()
    {
        InitializeComponent();
    }

    private void DenemeButton_Click(object? sender, EventArgs e)
    {
        durumLabel.Text = "İlk düğme işlemi başarıyla tamamlandı.";

        MessageBox.Show(
            this,
            "Kuru Temizleme Takip uygulaması çalışıyor.\n\nSıradaki adımımız müşteri kayıt ekranını oluşturmak.",
            "İlk deneme başarılı",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
}
