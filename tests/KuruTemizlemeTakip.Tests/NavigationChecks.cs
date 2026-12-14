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
        var homePage = Find<Control>(host, "anaSayfaView");
        dogrula(homeMenu.Tone == ClayButtonTone.Primary && homeMenu.Text == "Ana sayfa" && homePage.Visible &&
            home.AcceptButton is null,
            "Başlangıçta Ana sayfa karşılama ekranı açılır");

        Find<ClayButton>(homePage, "anaSiparisleriGorButton").PerformClick();
        Application.DoEvents();
        var orderPage = Find<UserControl>(host, "siparislerView");
        dogrula(orderMenu.Tone == ClayButtonTone.Primary && orderPage.Visible &&
            !Find<ClayCard>(orderPage, "siparisFormu").Visible && home.AcceptButton is null,
            "Siparişleri gör düğmesi sipariş listesini tam genişlikte açar");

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
        dogrula(Equals(customerGrid.Rows[0].Cells[0].FormattedValue, "1") &&
            Equals(customerGrid.Rows[1].Cells[0].FormattedValue, "2"), "Müşteri listesi satırları görünüm sırasına göre numaralanır");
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
        var serviceSearch = Find<ClayTextBox>(servicePage, "aramaTextBox");
        serviceSearch.Text = "Yeni Yıkama";
        var serviceGrid = Find<ClayDataGridView>(servicePage, "hizmetlerGrid");
        dogrula(serviceGrid.Rows.Count == 1 && Equals(serviceGrid.Rows[0].Cells[0].FormattedValue, "1") &&
            serviceGrid.Rows[0].DataBoundItem is Hizmet { Id: > 1 }, "Hizmet filtresi sıra numarasını görünümden hesaplar");
        serviceSearch.Clear();
        var serviceName = Find<ClayTextBox>(servicePage, "adTextBox");
        serviceName.Text = "Kaydedilmemiş hizmet";

        customerMenu.PerformClick();
        dogrula(customerPage.Visible && name.Text == "Kaydedilmemiş müşteri"
            && search.Text == "Yeni" && customerGrid.Rows.Count == 1 &&
            Equals(customerGrid.Rows[0].Cells[0].FormattedValue, "1"),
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
        CheckQuantityByUnit(orderPage, orderForm, orders, dogrula);
        home.Close();
        dogrula(customerPage.IsDisposed && servicePage.IsDisposed && orderPage.IsDisposed
            && Application.OpenForms.Count == initialWindows,
            "Ana pencere kapanınca tüm sayfalar da serbest bırakılır");
    }

    private static void CheckQuantityByUnit(UserControl orderPage, ClayCard orderForm,
        ISiparisService orders, Action<bool, string> dogrula)
    {
        Find<ClayButton>(orderPage, "yeniSiparisButton").PerformClick();
        Application.DoEvents();
        var controls = Descendants(orderForm).ToArray();
        var customerPicker = controls.OfType<ComboBox>().Single(c => c.AccessibleName == "Müşteri");
        var servicePicker = controls.OfType<ComboBox>().Single(c => c.AccessibleName == "Hizmet");
        var qtyBox = controls.OfType<NumericUpDown>().Single(c => c.AccessibleName == "Miktar");
        var addLine = controls.OfType<ClayButton>().Single(c => c.Text == "Ekle");
        var updateLine = controls.OfType<ClayButton>().Single(c => c.Text == "Miktarı değiştir");
        var saveOrder = controls.OfType<ClayButton>().Single(c => c.Text == "Kaydet");
        var lines = controls.OfType<ListBox>().Single();
        var notice = Find<ClayNotice>(orderPage, "bildirim");
        var totalLabel = controls.OfType<Label>().Single(l => l.Text.StartsWith("Toplam", StringComparison.Ordinal));

        var hizmetler = servicePicker.Items.Cast<Hizmet>().ToList();
        int parcaIndex = hizmetler.FindIndex(h => h.Birim == HizmetBirimi.Parca);
        int kgIndex = hizmetler.FindIndex(h => h.Birim == HizmetBirimi.Kilogram);

        customerPicker.SelectedIndex = 0;
        servicePicker.SelectedIndex = parcaIndex;
        Application.DoEvents();
        qtyBox.UpButton();
        dogrula(qtyBox.DecimalPlaces == 0 && qtyBox.Minimum == 1m && qtyBox.Increment == 1m && qtyBox.Text == "2",
            "Parça seçildiğinde miktar kutusu tam sayı, en küçük 1 ve adım 1 ile 2 gösterir");

        // Parça için kesirli giriş odak değişse bile sessizce yuvarlanmaz, doğrulama ile reddedilir.
        qtyBox.Focus();
        qtyBox.Text = "1,250";
        customerPicker.Focus();
        Application.DoEvents();
        addLine.PerformClick();
        Application.DoEvents();
        dogrula(notice.Visible && lines.Items.Count == 0,
            "Parça için kesirli giriş sessizce yuvarlanarak eklenmez; form doğrulaması uyarır");

        // Parça için 2 ekle (2 * 125,50 = 251,00)
        qtyBox.Focus();
        qtyBox.Text = "2";
        addLine.PerformClick();
        Application.DoEvents();
        dogrula(!notice.Visible && lines.Items.Count == 1 && qtyBox.Text == "2",
            "Parça kalemi 2 adet olarak eklenir");

        // Kilogram seç ve 1,250 ekle (1,250 * 140,75 = 175,94; toplam = 426,94)
        servicePicker.SelectedIndex = kgIndex;
        Application.DoEvents();
        dogrula(qtyBox.DecimalPlaces == 3 && qtyBox.Minimum == 0.001m && qtyBox.Increment == 1m,
            "Kilogram seçildiğinde üç ondalık, 0,001 alt sınır ve 1 artış adımı korunur");
        qtyBox.Focus();
        qtyBox.Text = "1,250";
        customerPicker.Focus();
        Application.DoEvents();
        addLine.PerformClick();
        Application.DoEvents();
        string oncekiToplam = totalLabel.Text;
        dogrula(!notice.Visible && lines.Items.Count == 2 && qtyBox.Text == "1,250",
            "Kilogram kalemi 1,250 kg olarak eklenir");

        // Kilogramdan parçaya geçerken kesirli giriş varsa kutu 1'e alınır; kalemler ve toplam değişmez.
        servicePicker.SelectedIndex = parcaIndex;
        Application.DoEvents();
        dogrula(qtyBox.DecimalPlaces == 0 && qtyBox.Text == "1" && lines.Items.Count == 2 && totalLabel.Text == oncekiToplam,
            "Kilogramdan parçaya geçerken kesirli giriş 1 olur; mevcut kalemler ve toplam korunur");

        // Kalemler arası geçişte kutu seçili kalemin kendi miktarını ve biçimini gösterir.
        lines.SelectedIndex = 0; // Parça (2)
        Application.DoEvents();
        bool parcaGorunum = qtyBox.DecimalPlaces == 0 && qtyBox.Text == "2";
        lines.SelectedIndex = 1; // Kilogram (1,250)
        Application.DoEvents();
        bool kgGorunum = qtyBox.DecimalPlaces == 3 && qtyBox.Text == "1,250";
        dogrula(parcaGorunum && kgGorunum,
            "Kalem listesinde parça ve kilogram arasında geçişte miktar kendi biriminde görünür");

        // Hizmet seçicisi Parça, kalem seçimi Kilogram iken:
        // - Miktarı değiştir Kilogram birimiyle 1,500 uygulayabilir
        // - Ekle Parça birimiyle 1,500 kesirli girişi reddeder
        qtyBox.Focus();
        qtyBox.Text = "1,500";
        customerPicker.Focus();
        Application.DoEvents();
        updateLine.PerformClick();
        Application.DoEvents();
        dogrula(!notice.Visible && lines.Items[1].ToString()!.Contains("1,5 kg"),
            "Hizmet Parça iken seçili Kilogram kalemi Miktarı değiştir ile 1,500 kg güncellenir");

        addLine.PerformClick();
        Application.DoEvents();
        dogrula(notice.Visible && lines.Items.Count == 2,
            "Hizmet Parça iken kutudaki 1,500 değeri Ekle ile reddedilir");

        // Hizmet seçicisi Kilogram, kalem seçimi Parça iken:
        // - Parça kalemine 1,250 ile Miktarı değiştir reddedilir
        // - Parça kalemine 3 ile Miktarı değiştir güncellenir
        servicePicker.SelectedIndex = kgIndex;
        Application.DoEvents();
        lines.SelectedIndex = 0; // Parça (2)
        Application.DoEvents();
        qtyBox.Focus();
        qtyBox.Text = "1,250";
        customerPicker.Focus();
        Application.DoEvents();
        updateLine.PerformClick();
        Application.DoEvents();
        dogrula(notice.Visible && lines.Items[0].ToString()!.Contains("2 adet"),
            "Hizmet Kilogram iken seçili Parça kalemine kesirli Miktarı değiştir reddedilir");

        qtyBox.Focus();
        qtyBox.Text = "3";
        updateLine.PerformClick();
        Application.DoEvents();
        dogrula(!notice.Visible && lines.Items[0].ToString()!.Contains("3 adet") && qtyBox.Text == "3",
            "Hizmet Kilogram iken seçili Parça kalemi 3 adet olarak güncellenir");

        // Kaydet ve toplamı doğrula: 3 * 125,50 (376,50) + 1,5 * 140,75 (211,13) = 587,63
        saveOrder.PerformClick();
        Application.DoEvents();
        var sonSiparis = orders.Listele().OrderByDescending(s => s.Id).First();
        dogrula(sonSiparis.Kalemler.Count == 2 && sonSiparis.Toplam == 587.63m,
            "Parça (3) ve Kilogram (1,500) düzenlemeleri toplamı doğru hesaplayarak kaydeder");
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
