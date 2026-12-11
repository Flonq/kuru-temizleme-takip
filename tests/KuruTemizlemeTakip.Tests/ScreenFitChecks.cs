using KuruTemizlemeTakip;
using KuruTemizlemeTakip.Services;
using KuruTemizlemeTakip.UI;
using KuruTemizlemeTakip.Views;

internal static class ScreenFitChecks
{
    public static void Run(string folder, Action<bool, string> check)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try { RunOnUiThread(Path.Combine(folder, "screen-fit.db"), check); }
            catch (Exception ex) { failure = ex; }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (failure is not null) throw new Exception("Ekrana sığma kontrolü başarısız.", failure);
    }

    private static T Find<T>(Control parent, string name) where T : Control
        => (T)parent.Controls.Find(name, true).Single();

    private static bool Fits(Control control, Control viewport)
    {
        if (!control.Visible || control.Width <= 0 || control.Height <= 0) return false;
        for (Control? current = control; current != viewport; current = current.Parent)
        {
            if (current?.Parent is not { } parent || !parent.ClientRectangle.Contains(current.Bounds)) return false;
        }
        return true;
    }

    private static void RunOnUiThread(string db, Action<bool, string> check)
    {
        using var home = new AnaForm(new MusteriService(db), new HizmetService(db), new SiparisService(db))
        {
            ShowInTaskbar = false, StartPosition = FormStartPosition.Manual, Location = new Point(-20000, -20000)
        };
        home.Show();
        Application.DoEvents();
        var host = Find<Panel>(home, "icerikPanel");
        var sizes = new[] { home.Size, home.MinimumSize };
        foreach (var size in sizes)
        {
            home.Size = size;
            foreach (string pageName in new[] { "musteriler", "hizmetler" })
            {
                Find<ClayButton>(home, pageName + "MenuButton").PerformClick();
                Application.DoEvents();
                Control page = pageName == "musteriler"
                    ? Find<MusterilerView>(home, "MusterilerView") : Find<HizmetlerView>(home, "HizmetlerView");
                var notice = pageName == "musteriler" ? ((MusterilerView)page).Bildirim : ((HizmetlerView)page).Bildirim;
                string[] names = pageName == "musteriler"
                    ? ["adSoyadTextBox", "telefonTextBox", "aciklamaTextBox", "kaydetButton", "yeniButton", "aramaTextBox", "musterilerGrid", "duzenleButton", "silButton"]
                    : ["adTextBox", "birimComboBox", "fiyatTextBox", "kaydetButton", "yeniButton", "aramaTextBox", "sadeceAktiflerCheckBox", "hizmetlerGrid", "duzenleButton", "aktiflikButton"];
                for (int state = 0; state < 3; state++)
                {
                    if (state == 1) notice.Goster("Bilgileri kontrol edin", "Fiyatı binlik ayırıcı kullanmadan yazın. Örnek: 150,00.");
                    if (state == 2) notice.OnayIste("Müşteriyi sil", new string('M', 100) + " adlı müşteri silinsin mi? Bu işlem geri alınamaz.", () => { });
                    Application.DoEvents();
                    string context = $"{pageName}, {size.Width}x{size.Height}, bildirim={state}";
                    check(!host.VerticalScroll.Visible && !host.HorizontalScroll.Visible
                        && names.All(name => Fits(Find<Control>(page, name), host)),
                        "Alanlar ve düğmeler kaydırma veya kırpılma olmadan görünür: " + context);
                    if (state > 0)
                    {
                        var message = Find<Label>(notice, "bildirimMesajLabel");
                        var textSize = TextRenderer.MeasureText(message.Text, message.Font,
                            new Size(message.ClientSize.Width, int.MaxValue), TextFormatFlags.WordBreak);
                        check(Fits(notice, host) && Fits(Find<ClayButton>(notice, "bildirimKapatButton"), host)
                            && textSize.Height <= message.ClientSize.Height
                            && (state != 2 || Fits(Find<ClayButton>(notice, "bildirimOnayButton"), host)),
                            "Bildirim metni ve eylemleri aynı ekrana sığar: " + context);
                    }
                }
                notice.Kapat();
            }
        }
        home.Close();
    }
}
