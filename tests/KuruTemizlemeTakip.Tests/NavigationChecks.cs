using KuruTemizlemeTakip;
using KuruTemizlemeTakip.Models;
using KuruTemizlemeTakip.Services;
using KuruTemizlemeTakip.UI;
using KuruTemizlemeTakip.Views;

internal static class NavigationChecks
{
    public static void Run(string testKlasoru, Action<bool, string> dogrula)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try { RunOnUiThread(Path.Combine(testKlasoru, "navigation.db"), dogrula); }
            catch (Exception ex) { failure = ex; }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (failure is not null) throw new Exception("Sayfa geçişi kontrolü başarısız.", failure);
    }

    private static T Find<T>(Control parent, string name) where T : Control
        => (T)parent.Controls.Find(name, true).Single();

    private static void RunOnUiThread(string db, Action<bool, string> dogrula)
    {
        var customers = new MusteriService(db);
        var services = new HizmetService(db);
        customers.VeritabaniniHazirla();
        customers.Kaydet(null, "Deneme Müşteri", "05320000001", "");
        services.Kaydet(null, "Deneme Hizmeti", HizmetBirimi.Parca, 125.50m);
        int initialWindows = Application.OpenForms.Count;
        using var home = new TestAnaForm(customers, services)
        {
            ShowInTaskbar = false,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-20000, -20000)
        };
        home.Show();
        Application.DoEvents();
        var host = Find<Panel>(home, "icerikPanel");
        var homeMenu = Find<ClayButton>(home, "anaSayfaMenuButton");
        var customerMenu = Find<ClayButton>(home, "musterilerMenuButton");
        var serviceMenu = Find<ClayButton>(home, "hizmetlerMenuButton");
        dogrula(homeMenu.Tone == ClayButtonTone.Primary && host.Controls.Count == 1,
            "Başlangıçta yalnızca ana sayfa hazırlanır");

        Find<ClayButton>(home, "denemeButton").PerformClick();
        Application.DoEvents();
        var customerPage = host.Controls.OfType<MusterilerView>().Single();
        var customerGrid = Find<ClayDataGridView>(customerPage, "musterilerGrid");
        dogrula(customerPage.Visible && customerGrid.Rows.Count == 1
            && Application.OpenForms.Count == initialWindows + 1,
            "Müşteri sayfası kayıtları yükleyerek aynı pencerede açılır");
        dogrula(customerMenu.Tone == ClayButtonTone.Primary && homeMenu.Tone == ClayButtonTone.Neutral,
            "Üst menü açık sayfayı vurgular");
        var name = Find<ClayTextBox>(customerPage, "adSoyadTextBox");
        var phone = Find<ClayTextBox>(customerPage, "telefonTextBox");
        name.Text = "Yeni Deneme";
        phone.Text = "05320000002";
        dogrula(home.AcceptButton == customerPage.KaydetDugmesi && home.EnterKey()
            && customers.Listele().Count == 2, "Enter müşteri sayfasının kaydet düğmesini çalıştırır");
        name.Text = "Kaydedilmemiş müşteri";
        var search = Find<ClayTextBox>(customerPage, "aramaTextBox");
        search.Text = "Yeni";

        serviceMenu.PerformClick();
        Application.DoEvents();
        var servicePage = host.Controls.OfType<HizmetlerView>().Single();
        dogrula(servicePage.Visible && !customerPage.Visible
            && Find<ClayDataGridView>(servicePage, "hizmetlerGrid").Rows.Count == 1
            && Application.OpenForms.Count == initialWindows + 1,
            "Hizmet menüsü ikinci pencere açmadan hizmet sayfasına geçer");
        Find<ClayTextBox>(servicePage, "adTextBox").Text = "Yeni Yıkama";
        Find<ClayTextBox>(servicePage, "fiyatTextBox").Text = "140,75";
        Find<ClayComboBox>(servicePage, "birimComboBox").SelectedIndex = 1;
        dogrula(home.AcceptButton == servicePage.KaydetDugmesi && home.EnterKey()
            && services.Listele("Yeni").Single().BirimFiyat == 140.75m,
            "Enter hizmet sayfasında kuruş hassasiyetiyle kayıt yapar");
        var onlyActive = Find<CheckBox>(servicePage, "sadeceAktiflerCheckBox");
        onlyActive.Checked = true;
        var serviceName = Find<ClayTextBox>(servicePage, "adTextBox");
        serviceName.Text = "Kaydedilmemiş hizmet";

        customerMenu.PerformClick();
        dogrula(customerPage.Visible && name.Text == "Kaydedilmemiş müşteri"
            && search.Text == "Yeni" && customerGrid.Rows.Count == 1,
            "Sayfaya dönüşte müşteri taslağı ve arama korunur");
        homeMenu.PerformClick();
        dogrula(!customerPage.Visible && !servicePage.Visible && homeMenu.Tone == ClayButtonTone.Primary
            && home.AcceptButton == Find<ClayButton>(home, "denemeButton"),
            "Ana sayfaya dönüşte menü ve Enter davranışı güncellenir");
        Find<ClayButton>(home, "hizmetlerButton").PerformClick();
        dogrula(servicePage.Visible && onlyActive.Checked && serviceName.Text == "Kaydedilmemiş hizmet",
            "Ana sayfa kısayolu da aynı hizmet sayfasını ve taslağı korur");

        for (int i = 0; i < 5; i++)
        {
            customerMenu.PerformClick();
            serviceMenu.PerformClick();
        }
        dogrula(host.Controls.Count == 3 && Application.OpenForms.Count == initialWindows + 1,
            "Tekrarlanan geçişler yeni sayfa veya pencere biriktirmez");
        home.Size = home.MinimumSize;
        Application.DoEvents();
        dogrula(host.VerticalScroll.Visible && servicePage.Height >= servicePage.MinimumSize.Height,
            "Küçük pencerede içerik kesilmeden dikey kaydırma kullanılabilir");
        host.AutoScrollPosition = new Point(0, servicePage.Height);
        Application.DoEvents();
        var save = Find<ClayButton>(servicePage, "kaydetButton");
        Rectangle bounds = host.RectangleToClient(save.RectangleToScreen(save.ClientRectangle));
        dogrula(bounds.Top >= 0 && bounds.Bottom <= host.ClientSize.Height,
            "Küçük pencerede kaydırınca kaydet düğmesine ulaşılır");
        home.Close();
        dogrula(customerPage.IsDisposed && servicePage.IsDisposed
            && Application.OpenForms.Count == initialWindows,
            "Ana pencere kapanınca tüm sayfalar da serbest bırakılır");
    }

    private sealed class TestAnaForm(IMusteriService customers, IHizmetService services)
        : AnaForm(customers, services)
    {
        public bool EnterKey() => ProcessDialogKey(Keys.Enter);
    }
}
