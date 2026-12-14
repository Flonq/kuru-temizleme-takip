using System.Drawing.Drawing2D;
using System.Reflection;

namespace KuruTemizlemeTakip.UI;

internal static class ClayLogo
{
    private const string KaynakAdi = "KuruTemizlemeTakip.KuruTemizlemeLogo.png";

    private static readonly Lazy<Image?> GorselTembel = new(() =>
    {
        using var akis = Assembly.GetExecutingAssembly().GetManifestResourceStream(KaynakAdi);
        if (akis is null) return null;
        using var gecici = Image.FromStream(akis);
        return new Bitmap(gecici);
    });

    public static Image? Gorsel => GorselTembel.Value;

    public static void Ciz(Graphics g, Rectangle alan)
    {
        if (Gorsel is not { } img || alan.Width <= 0 || alan.Height <= 0) return;

        float oran = Math.Min((float)alan.Width / img.Width, (float)alan.Height / img.Height);
        int genislik = Math.Max(1, (int)Math.Round(img.Width * oran));
        int yukseklik = Math.Max(1, (int)Math.Round(img.Height * oran));
        var hedef = new Rectangle(
            alan.Left + (alan.Width - genislik) / 2,
            alan.Top + (alan.Height - yukseklik) / 2,
            genislik,
            yukseklik);

        var prevInterp = g.InterpolationMode;
        var prevSmooth = g.SmoothingMode;
        var prevOffset = g.PixelOffsetMode;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.SmoothingMode = SmoothingMode.HighQuality;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.DrawImage(img, hedef);
        g.InterpolationMode = prevInterp;
        g.SmoothingMode = prevSmooth;
        g.PixelOffsetMode = prevOffset;
    }
}
