using AkilliKiler.Entities.Istisnalar;
using Microsoft.Extensions.Configuration;

namespace AkilliKiler.DataAccess;

/// <summary>
/// Gizli ayarları (bağlantı dizesi vb.) repoya girmeyen appsettings.Local.json dosyasından okur.
/// </summary>
public static class UygulamaAyarlari
{
    public const string DosyaAdi = "appsettings.Local.json";
    private const string BaglantiAnahtari = "KilerDb";

    private static readonly Lazy<IConfiguration> _ayarlar = new(Yukle);

    public static string BaglantiDizesi
    {
        get
        {
            var deger = _ayarlar.Value.GetConnectionString(BaglantiAnahtari);
            if (string.IsNullOrWhiteSpace(deger))
                throw new YapilandirmaException(
                    $"{DosyaAdi} dosyasında 'ConnectionStrings:{BaglantiAnahtari}' bağlantı dizesi boş. " +
                    "Lütfen PostgreSQL bağlantı bilgilerini girin.");
            return deger;
        }
    }

    /// <summary>
    /// Ayar dosyasından bir değer okur (ör. "YapayZeka:Saglayici"). Değer yoksa ya da boşsa null döner.
    /// </summary>
    public static string? Oku(string anahtar)
    {
        var deger = _ayarlar.Value[anahtar];
        return string.IsNullOrWhiteSpace(deger) ? null : deger.Trim();
    }

    private static IConfiguration Yukle()
    {
        var yol = DosyaBul() ?? throw new YapilandirmaException(
            $"{DosyaAdi} dosyası bulunamadı. src/AkilliKiler.UI klasöründeki appsettings.example.json " +
            $"dosyasını {DosyaAdi} adıyla kopyalayıp bağlantı dizesini doldurun.");

        try
        {
            return new ConfigurationBuilder()
                .AddJsonFile(yol, optional: false, reloadOnChange: false)
                .Build();
        }
        catch (Exception ex) when (ex is FormatException or InvalidDataException)
        {
            throw new YapilandirmaException($"{DosyaAdi} dosyası geçerli bir JSON değil: {yol}", ex);
        }
    }

    /// <summary>
    /// Önce uygulamanın çalıştığı klasöre, sonra solution kökünden UI projesinin klasörüne bakar.
    /// İkincisi "dotnet ef" komutları çalışırken dosyanın bulunmasını sağlar.
    /// </summary>
    private static string? DosyaBul()
    {
        var calismaKlasorundeki = Path.Combine(AppContext.BaseDirectory, DosyaAdi);
        if (File.Exists(calismaKlasorundeki))
            return calismaKlasorundeki;

        foreach (var baslangic in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            for (var klasor = new DirectoryInfo(baslangic); klasor is not null; klasor = klasor.Parent)
            {
                if (!File.Exists(Path.Combine(klasor.FullName, "AkilliKiler.sln")))
                    continue;

                var uiKlasorundeki = Path.Combine(klasor.FullName, "src", "AkilliKiler.UI", DosyaAdi);
                if (File.Exists(uiKlasorundeki))
                    return uiKlasorundeki;
                break;
            }
        }

        return null;
    }
}
