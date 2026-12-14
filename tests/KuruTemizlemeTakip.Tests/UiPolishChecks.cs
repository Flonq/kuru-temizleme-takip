using KuruTemizlemeTakip;
using KuruTemizlemeTakip.Models;
using KuruTemizlemeTakip.Services;
using KuruTemizlemeTakip.UI;
using KuruTemizlemeTakip.Views;

internal static class UiPolishChecks
{
    public static void Run(string folder, Action<bool, string> check)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try { RunOnUiThread(Path.Combine(folder, "polish.db"), check); }
            catch (Exception ex) { failure = ex; }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (failure is not null) throw new Exception("Arayüz kontrolü başarısız.", failure);
    }

    private static T Find<T>(Control parent, string name) where T : Control
        => (T)parent.Controls.Find(name, true).Single();

    private static void RunOnUiThread(string db, Action<bool, string> check)
    {
        var customers = new MusteriService(db);
        var services = new HizmetService(db);
        customers.VeritabaniniHazirla();
        customers.Kaydet(null, "Silme Denemesi", "05320000001", "");
        services.Kaydet(null, "Deneme Hizmeti", HizmetBirimi.Parca, 125.50m);
        int initialWindows = Application.OpenForms.Count;
        using var home = new TestHome(customers, services, new SiparisService(db))
        {
            ShowInTaskbar = false, StartPosition = FormStartPosition.Manual, Location = new Point(-20000, -20000)
        };
        home.Show();
        Application.DoEvents();
        check(home.Controls.Find("denemeButton", true).Length == 0
            && home.Controls.Find("hizmetlerButton", true).Length == 0 && home.AcceptButton is null,
            "Açılışta gizli bir sipariş kaydetme kısayolu bulunmaz");

        Find<ClayButton>(home, "hizmetlerMenuButton").PerformClick();
        var servicePage = Find<HizmetlerView>(home, "HizmetlerView");
        var unit = Find<ClayComboBox>(servicePage, "birimComboBox");
        unit.ListeyiAc();
        check(unit.Acik && Find<ClayCard>(servicePage, "birimSecenekleri").Visible
            && Application.OpenForms.Count == initialWindows + 1,
            "Birim seçenekleri aynı pencerenin içinde açılır");
        var options = Find<ClayCard>(servicePage, "birimSecenekleri");
        check(options.Parent?.GetChildAtPoint(new Point(options.Left + options.Width / 2,
            options.Top + options.Height / 2)) == options,
            "Birim listesi karttaki alanların önünde bulunur ve fareyle erişilebilir");
        Find<ClayButton>(home, "musterilerMenuButton").PerformClick();
        check(!unit.Acik, "Sayfa değişince açık birim listesi kapanır");
        Find<ClayButton>(home, "hizmetlerMenuButton").PerformClick();
        int normalHeight = servicePage.MinimumSize.Height;
        var name = Find<ClayTextBox>(servicePage, "adTextBox");
        var price = Find<ClayTextBox>(servicePage, "fiyatTextBox");
        name.Text = "Geçersiz Fiyat Denemesi";
        price.Text = "hatalı";
        Find<ClayButton>(servicePage, "kaydetButton").PerformClick();
        var notice = servicePage.Bildirim;
        check(notice.Visible && !notice.OnayBekliyor && Application.OpenForms.Count == initialWindows + 1
            && services.Listele().Count == 1 && name.Text == "Geçersiz Fiyat Denemesi",
            "Geçersiz fiyat taslağı ve kayıtları koruyarak sayfa içinde uyarılır");
        check(servicePage.MinimumSize.Height == normalHeight && home.AcceptButton == notice.VarsayilanDugme,
            "Bildirim sayfayı büyütmez ve Enter uyarıyı kapatmaya yönlenir");
        Application.DoEvents();
        var unitBounds = servicePage.RectangleToClient(unit.RectangleToScreen(unit.ClientRectangle));
        var priceBounds = servicePage.RectangleToClient(price.RectangleToScreen(price.ClientRectangle));
        var save = Find<ClayButton>(servicePage, "kaydetButton");
        var saveBounds = servicePage.RectangleToClient(save.RectangleToScreen(save.ClientRectangle));
        check(!unitBounds.IntersectsWith(priceBounds) && priceBounds.Bottom < saveBounds.Top,
            "Uyarı açıkken giriş alanları ile kayıt düğmeleri üst üste binmez");
        home.DialogKey(Keys.Enter);
        check(!notice.Visible && servicePage.MinimumSize.Height == normalHeight && home.Visible,
            "Enter uyarıyı kapatır; sayfanın eski boyutu geri gelir");
        Find<ClayButton>(servicePage, "kaydetButton").PerformClick();
        home.DialogKey(Keys.Escape);
        check(!notice.Visible && home.Visible && home.CancelButton is null,
            "Escape uyarıyı kapatır ve uygulamayı açık tutar");
        price.Text = "140,75";
        unit.SelectedIndex = 1;
        Find<ClayButton>(servicePage, "kaydetButton").PerformClick();
        check(services.Listele("Geçersiz").Single().Birim == HizmetBirimi.Kilogram
            && services.Listele("Geçersiz").Single().BirimFiyat == 140.75m && !notice.Visible,
            "Özel birim seçimiyle fiyat kaydı ve uyarıdan sonra düzeltme çalışır");

        Find<ClayButton>(home, "musterilerMenuButton").PerformClick();
        var customerPage = Find<MusterilerView>(home, "MusterilerView");
        Find<ClayTextBox>(customerPage, "adSoyadTextBox").Text = "Eksik Telefon";
        Find<ClayButton>(customerPage, "kaydetButton").PerformClick();
        check(customerPage.Bildirim.Visible && customers.Listele().Count == 1
            && Application.OpenForms.Count == initialWindows + 1,
            "Müşteri doğrulaması da ayrı pencere açmadan gösterilir");
        home.DialogKey(Keys.Escape);
        var grid = Find<ClayDataGridView>(customerPage, "musterilerGrid");
        int silinenId = customers.Listele().Single().Id;
        grid.Rows[0].Selected = true;
        Find<ClayButton>(customerPage, "silButton").PerformClick();
        check(customerPage.Bildirim.OnayBekliyor && customers.Listele().Count == 1
            && home.AcceptButton == customerPage.Bildirim.VarsayilanDugme,
            "Silme onayı sayfa içinde gösterilir ve varsayılan eylem vazgeçmektir");
        home.DialogKey(Keys.Enter);
        check(!customerPage.Bildirim.Visible && customers.Listele().Count == 1,
            "Silme onayında Enter varsayılan olarak vazgeçer");
        Find<ClayButton>(customerPage, "silButton").PerformClick();
        Find<ClayButton>(customerPage.Bildirim, "bildirimOnayButton").PerformClick();
        check(customers.Listele().Count == 0 && !customerPage.Bildirim.Visible,
            "Müşteri yalnızca sayfa içindeki açık silme onayıyla silinir");
        Find<ClayTextBox>(customerPage, "adSoyadTextBox").Text = "Yeni Müşteri";
        Find<ClayTextBox>(customerPage, "telefonTextBox").Text = "05320000002";
        Find<ClayButton>(customerPage, "kaydetButton").PerformClick();
        check(customers.Listele().Single().Id > silinenId && grid.Rows.Count == 1 &&
            Equals(grid.Rows[0].Cells[0].FormattedValue, "1"),
            "Tüm müşteriler silinip yeni kayıt eklenince ilk satır 1 görünür ve kayıt kimliği korunur");
        home.Close();
        CheckKeyboard(check);
    }

    private static void CheckKeyboard(Action<bool, string> check)
    {
        using var form = new Form { ShowInTaskbar = false, StartPosition = FormStartPosition.Manual,
            Location = new Point(-20000, -20000), Size = new Size(600, 350) };
        using var combo = new TestCombo { Location = new Point(30, 30) };
        using var other = new Button { Location = new Point(30, 200) };
        combo.Items.AddRange(["Parça", "Kilogram"]);
        combo.SelectedIndex = 0;
        form.Controls.Add(combo);
        form.Controls.Add(other);
        form.Show();
        Application.DoEvents();
        combo.Focus();
        combo.Key(Keys.Down);
        check(combo.SelectedIndex == 1, "Özel seçim alanında ok tuşuyla birim değiştirilebilir");
        combo.DialogKey(Keys.Enter);
        combo.Key(Keys.Up);
        combo.DialogKey(Keys.Enter);
        check(!combo.Acik && combo.SelectedIndex == 0, "Açık birim listesinde Enter vurgulanan seçeneği uygular");
        combo.ListeyiAc();
        combo.Key(Keys.Down);
        combo.DialogKey(Keys.Escape);
        check(!combo.Acik && combo.SelectedIndex == 0, "Birim listesinde Escape seçimi değiştirmeden kapatır");
        combo.ListeyiAc();
        var message = Message.Create(other.Handle, 0x0201, IntPtr.Zero, IntPtr.Zero);
        ((IMessageFilter)combo).PreFilterMessage(ref message);
        check(!combo.Acik, "Seçim alanının dışına tıklanınca birim listesi kapanır");
        combo.ListeyiAc();
        combo.Dispose();
        check(!combo.Acik, "Seçim alanı kaldırılınca açık panel ve mesaj filtresi temizlenir");
        form.Close();
    }

    private sealed class TestHome(IMusteriService customers, IHizmetService services, ISiparisService orders)
        : AnaForm(customers, services, orders)
    { public bool DialogKey(Keys key) => ProcessDialogKey(key); }

    private sealed class TestCombo : ClayComboBox
    {
        public bool DialogKey(Keys key) => ProcessDialogKey(key);
        public void Key(Keys key) => OnKeyDown(new KeyEventArgs(key));
    }
}
