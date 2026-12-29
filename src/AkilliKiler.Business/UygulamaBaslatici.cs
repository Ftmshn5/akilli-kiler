using System.Data.Common;
using AkilliKiler.DataAccess;
using AkilliKiler.Entities.Istisnalar;

namespace AkilliKiler.Business;

/// <summary>
/// Uygulama açılırken çalışır: veritabanını migration'larla oluşturur/günceller
/// ve boşsa örnek verilerle doldurur.
/// </summary>
public static class UygulamaBaslatici
{
    /// <exception cref="YapilandirmaException">Ayar dosyası eksik veya hatalıysa.</exception>
    /// <exception cref="VeritabaniException">Veritabanına bağlanılamazsa.</exception>
    /// <param name="sifirla">true ise veritabanı silinir ve migration + örnek verilerle yeniden oluşturulur.</param>
    public static async Task BaslatAsync(bool sifirla = false, CancellationToken iptal = default)
    {
        try
        {
            await using var db = KilerDbContextFabrikasi.Olustur();
            await VeritabaniBaslatici.HazirlaAsync(db, sifirla, iptal);
        }
        catch (DbException ex)
        {
            throw new VeritabaniException(
                "Veritabanına bağlanılamadı.\n\n" +
                "• Docker Desktop'ın açık olduğundan ve proje klasöründe 'docker compose up -d' komutunun çalıştırıldığından emin olun.\n" +
                $"• {UygulamaAyarlari.DosyaAdi} dosyasındaki kullanıcı adı, parola ve veritabanı adının .env dosyasıyla aynı olduğunu kontrol edin.\n\n" +
                $"Ayrıntı: {ex.Message}", ex);
        }
        catch (ArgumentException ex)
        {
            throw new YapilandirmaException(
                $"{UygulamaAyarlari.DosyaAdi} dosyasındaki bağlantı dizesi geçersiz.\n\nAyrıntı: {ex.Message}", ex);
        }
    }
}
