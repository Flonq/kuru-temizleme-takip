namespace KuruTemizlemeTakip.Data;

public static class UygulamaDosyalari
{
    public static string VeriKlasoru => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "KuruTemizlemeTakip");

    public static string VeritabaniYolu => Path.Combine(VeriKlasoru, "takip.db");

    public static void HatayiKaydet(Exception exception)
    {
        try
        {
            Directory.CreateDirectory(VeriKlasoru);
            File.AppendAllText(Path.Combine(VeriKlasoru, "hatalar.log"),
                $"{DateTimeOffset.Now:O}{Environment.NewLine}{exception}{Environment.NewLine}");
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
