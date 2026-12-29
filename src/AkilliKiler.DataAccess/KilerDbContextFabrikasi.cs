using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AkilliKiler.DataAccess;

/// <summary>
/// Ayar dosyasındaki bağlantı dizesiyle PostgreSQL'e bağlı bir <see cref="KilerDbContext"/> üretir.
/// </summary>
public class KilerDbContextFabrikasi : IDesignTimeDbContextFactory<KilerDbContext>
{
    public static KilerDbContext Olustur()
    {
        var secenekler = new DbContextOptionsBuilder<KilerDbContext>()
            .UseNpgsql(UygulamaAyarlari.BaglantiDizesi)
            .Options;

        return new KilerDbContext(secenekler);
    }

    /// <summary>"dotnet ef" komutları (migration oluşturma vb.) bu metodu kullanır.</summary>
    public KilerDbContext CreateDbContext(string[] args) => Olustur();
}
