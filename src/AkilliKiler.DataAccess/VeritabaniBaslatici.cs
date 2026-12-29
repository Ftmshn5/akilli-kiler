using Microsoft.EntityFrameworkCore;

namespace AkilliKiler.DataAccess;

/// <summary>
/// Uygulama açılırken veritabanını hazırlar.
/// </summary>
public static class VeritabaniBaslatici
{
    /// <summary>
    /// Bekleyen migration'ları uygular (veritabanı yoksa oluşturulur).
    /// Veritabanı boşsa örnek verileri ekler.
    /// </summary>
    public static async Task HazirlaAsync(KilerDbContext db, bool sifirla = false, CancellationToken iptal = default)
    {
        // Sıfırlamada veritabanı (içindeki bütün veriyle) silinir; ardından migration'lar ve seed baştan uygulanır.
        if (sifirla)
            await db.Database.EnsureDeletedAsync(iptal);

        await db.Database.MigrateAsync(iptal);

        if (await db.Kategoriler.AnyAsync(iptal))
            return;

        OrnekVeri.Ekle(db);
        await db.SaveChangesAsync(iptal);
    }
}
