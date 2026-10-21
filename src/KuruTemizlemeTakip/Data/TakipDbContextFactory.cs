using Microsoft.EntityFrameworkCore.Design;

namespace KuruTemizlemeTakip.Data;

// Migration aracı pencere açmadan veritabanı modeline ulaşır.
public sealed class TakipDbContextFactory : IDesignTimeDbContextFactory<TakipDbContext>
{
    public TakipDbContext CreateDbContext(string[] args) =>
        new(TakipDbContext.AyarlariOlustur(UygulamaDosyalari.VeritabaniYolu));
}
