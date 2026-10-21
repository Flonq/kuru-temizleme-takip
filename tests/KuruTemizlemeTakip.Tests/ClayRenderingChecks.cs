using KuruTemizlemeTakip.UI;

internal static class ClayRenderingChecks
{
    public static void Run(Action<bool, string> dogrula)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try { RunOnUiThread(dogrula); }
            catch (Exception ex) { failure = ex; }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (failure is not null) throw new Exception("Çizim kontrolü başarısız.", failure);
    }

    private static void RunOnUiThread(Action<bool, string> dogrula)
    {
        using var form = new Form { BackColor = ClayTheme.Canvas, Size = new Size(800, 500) };
        using var card = new ClayCard { Size = new Size(650, 380), Text = "Kart başlığı" };
        using var table = new TestTable { Location = new Point(30, 70), Size = new Size(580, 280) };
        using var flow = new TestFlow { Location = new Point(0, 130), Size = new Size(560, 100) };
        using var button = new TestButton { Text = "Müşterileri yönet", Size = new Size(250, 72) };
        form.Controls.Add(card);
        card.Controls.Add(table);
        table.Controls.Add(flow);
        flow.Controls.Add(button);
        // Yerleşimden bağımsız olarak gerçek iç içe kontrol koordinatlarını belirle.
        table.SetBounds(30, 70, 580, 280);
        flow.SetBounds(0, 130, 560, 100);

        using (var image = button.PaintOnly())
            dogrula(LightCorners(image), "Tek başına yeniden çizilen düğmenin köşeleri siyah kalmaz");
        button.Enabled = false;
        using (var image = button.PaintOnly())
            dogrula(LightCorners(image), "Devre dışı düğmenin arka planı da doldurulur");
        button.Enabled = true;
        button.Hover();
        using (var image = button.PaintOnly())
            dogrula(LightCorners(image), "Üzerine gelinen düğmede siyah iz oluşmaz");
        button.Press();
        using (var image = button.PaintOnly())
            dogrula(LightCorners(image), "Basılan düğmede siyah iz oluşmaz");

        using (var image = table.PaintBackgroundOnly())
            dogrula(NoDarkPixels(image), "Tablo panelinin arka planına üst kartın yazısı kopyalanmaz");
        using (var image = flow.PaintBackgroundOnly())
            dogrula(NoDarkPixels(image), "Düğme satırının arka planına başka alanların yazısı kopyalanmaz");

        using var clipped = button.PaintOnly(clipped: true);
        bool clipPreserved = true;
        for (int y = 0; y < clipped.Height && clipPreserved; y++)
            for (int x = clipped.Width / 2; x < clipped.Width; x++)
                if (clipped.GetPixel(x, y).ToArgb() != Color.Magenta.ToArgb()) { clipPreserved = false; break; }
        dogrula(clipPreserved, "Kısmi yeniden çizim komşu alana metin veya gölge taşırmaz");
    }

    private static bool LightCorners(Bitmap image) =>
        Light(image.GetPixel(0, 0)) && Light(image.GetPixel(image.Width - 1, 0))
        && Light(image.GetPixel(0, image.Height - 1)) && Light(image.GetPixel(image.Width - 1, image.Height - 1));

    private static bool Light(Color color) => color.R > 150 && color.G > 150 && color.B > 150;

    private static bool NoDarkPixels(Bitmap image)
    {
        for (int y = 0; y < image.Height; y++)
            for (int x = 0; x < image.Width; x++)
                if (!Light(image.GetPixel(x, y))) return false;
        return true;
    }

    private sealed class TestButton : ClayButton
    {
        public void Hover() => OnMouseEnter(EventArgs.Empty);
        public void Press() => OnMouseDown(new MouseEventArgs(MouseButtons.Left, 1, Width / 2, Height / 2, 0));

        public Bitmap PaintOnly(bool clipped = false)
        {
            var image = new Bitmap(Width, Height);
            using var graphics = Graphics.FromImage(image);
            graphics.Clear(clipped ? Color.Magenta : Color.Black);
            if (clipped) graphics.SetClip(new Rectangle(0, 0, Width / 2, Height));
            // WM_PAINT arka planı atladığında da kontrol bütün piksellerini çizmeli.
            OnPaint(new PaintEventArgs(graphics, ClientRectangle));
            return image;
        }
    }

    private sealed class TestTable : ClayTableLayoutPanel
    {
        public Bitmap PaintBackgroundOnly()
        {
            var image = new Bitmap(Width, Height);
            using var graphics = Graphics.FromImage(image);
            graphics.Clear(Color.Black);
            OnPaintBackground(new PaintEventArgs(graphics, ClientRectangle));
            return image;
        }
    }

    private sealed class TestFlow : ClayFlowLayoutPanel
    {
        public Bitmap PaintBackgroundOnly()
        {
            var image = new Bitmap(Width, Height);
            using var graphics = Graphics.FromImage(image);
            graphics.Clear(Color.Black);
            OnPaintBackground(new PaintEventArgs(graphics, ClientRectangle));
            return image;
        }
    }
}
