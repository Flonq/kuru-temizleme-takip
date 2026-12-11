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
        var orders = new SiparisService(db);
        customers.VeritabaniniHazirla();
        customers.Kaydet(null, "Deneme Müşteri", "05320000001", "");
        services.Kaydet(null, "Deneme Hizmeti", HizmetBirimi.Parca, 125.50m);
        int initialWindows = Application.OpenForms.Count;
        using var home = new TestAnaForm(customers, services, orders)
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
        var orderMenu = Find<ClayButton>(home, "siparislerMenuButton");
        var orderPage = Find<UserControl>(host, "siparislerView");
        dogrula(orderMenu.Tone == ClayButtonTone.Primary && orderPage.Visible &&
            !Find<ClayCard>(orderPage, "siparisFormu").Visible && home.AcceptButton is null,
            "Başlangıçta sipariş listesi tam genişlikte açılır");

        customerMenu.PerformClick();
        Application.DoEvents();
        var customerPage = host.Controls.OfType<MusterilerView>().Single();
        var customerGrid = Find<ClayDataGridView>(customerPage, "musterilerGrid");
        dogrula(customerPage.Visible && customerGrid.Rows.Count == 1
            && Application.OpenForms.Count == initialWindows + 1,
            "Müşteri sayfası kayıtları yükleyerek aynı pencerede açılır");
        dogrula(customerMenu.Tone == ClayButtonTone.Primary && homeMenu.Tone == ClayButtonTone.Neutral,
            "Sol menü açık sayfayı vurgular");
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
            && home.AcceptButton is null,
            "Ana sayfaya dönüşte menü ve Enter davranışı güncellenir");
        serviceMenu.PerformClick();
        dogrula(servicePage.Visible && onlyActive.Checked && serviceName.Text == "Kaydedilmemiş hizmet",
            "Menüden hizmet sayfasına dönüşte aynı taslak ve filtre korunur");

        for (int i = 0; i < 5; i++)
        {
            customerMenu.PerformClick();
            serviceMenu.PerformClick();
        }
        dogrula(host.Controls.Count == 4 && Application.OpenForms.Count == initialWindows + 1,
            "Tekrarlanan geçişler yeni sayfa veya pencere biriktirmez");
        home.Size = home.MinimumSize;
        Application.DoEvents();
        dogrula(!host.VerticalScroll.Visible && !host.HorizontalScroll.Visible
            && servicePage.Height == host.ClientSize.Height,
            "Küçük pencerede sayfa kaydırma gerektirmeden ekrana sığar");
        Application.DoEvents();
        var save = Find<ClayButton>(servicePage, "kaydetButton");
        Rectangle bounds = host.RectangleToClient(save.RectangleToScreen(save.ClientRectangle));
        dogrula(bounds.Top >= 0 && bounds.Bottom <= host.ClientSize.Height,
            "Küçük pencerede kaydet düğmesi doğrudan görünür");

        orderMenu.PerformClick();
        Application.DoEvents();
        var newOrder = Find<ClayButton>(orderPage, "yeniSiparisButton");
        newOrder.PerformClick();
        Application.DoEvents();
        var orderForm = Find<ClayCard>(orderPage, "siparisFormu");
        var input = Descendants(orderForm).ToArray();
        var customerPicker = input.OfType<ComboBox>().Single(c => c.AccessibleName == "Müşteri");
        var servicePicker = input.OfType<ComboBox>().Single(c => c.AccessibleName == "Hizmet");
        var addLine = input.OfType<ClayButton>().Single(c => c.Text == "Ekle");
        var saveOrder = input.OfType<ClayButton>().Single(c => c.Text == "Kaydet");
        var orderGrid = Find<Control>(orderPage, "siparisTablosu");
        dogrula(orderForm.Visible && !servicePage.Visible && customerPicker.Items.Count == 2
            && servicePicker.Items.Count == 2 && home.AcceptButton == saveOrder,
            "Yeni sipariş formu müşteri ve aktif hizmetleri sağ panelde yükler");
        dogrula(new Control[] { orderForm, orderGrid, saveOrder, newOrder }.All(c => Fits(c, host)),
            "En küçük pencerede sipariş listesi ve temel eylemler kırpılmaz");
        customerPicker.SelectedIndex = 0;
        servicePicker.SelectedIndex = 0;
        addLine.PerformClick();
        var orderLines = input.OfType<ListBox>().Single();
        int pickedCustomer = ((Musteri)customerPicker.SelectedItem!).Id;
        homeMenu.PerformClick();
        orderMenu.PerformClick();
        dogrula(orderLines.Items.Count == 1 && (int)customerPicker.SelectedValue! == pickedCustomer,
            "Sipariş taslağı sayfa geçişinde korunur");
        saveOrder.PerformClick();
        Application.DoEvents();
        dogrula(orders.Listele().Single().MusteriId == pickedCustomer && orderLines.Items.Count == 0,
            "Sipariş formu kalemi gerçek SQLite dosyasına kaydeder");
        var detail = Find<ClayCard>(orderPage, "siparisDetayi");
        var advance = Find<Control>(detail, "siparisDurumButton");
        dogrula(detail.Visible && !orderForm.Visible && home.AcceptButton is null &&
            Descendants(detail).OfType<ListBox>().Single().Items.Count == 1 && Fits(advance, host),
            "Kayıt sonrası kalemler ve durum eylemi sipariş detayında görünür");
        var filter = Find<ClayTextBox>(orderPage, "siparisArama");
        filter.Text = "Eşleşmeyen değer";
        dogrula(!detail.Visible && !advance.Enabled,
            "Filtre seçili siparişi gizlediğinde liste yeniden tam genişlikte görünür");
        filter.Clear();
        home.Close();
        dogrula(customerPage.IsDisposed && servicePage.IsDisposed && orderPage.IsDisposed
            && Application.OpenForms.Count == initialWindows,
            "Ana pencere kapanınca tüm sayfalar da serbest bırakılır");
    }

    private static IEnumerable<Control> Descendants(Control parent)
        => parent.Controls.Cast<Control>().SelectMany(c => Descendants(c).Prepend(c));

    private static bool Fits(Control control, Control viewport)
    {
        if (!control.Visible || control.Width <= 0 || control.Height <= 0) return false;
        for (Control? item = control; item != viewport; item = item.Parent)
        {
            if (item?.Parent is not { } parent || !parent.ClientRectangle.Contains(item.Bounds)) return false;
        }
        return true;
    }

    private sealed class TestAnaForm(IMusteriService customers, IHizmetService services, ISiparisService orders)
        : AnaForm(customers, services, orders)
    {
        public bool EnterKey() => ProcessDialogKey(Keys.Enter);
    }
}
