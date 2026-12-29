using AkilliKiler.DataAccess;
using AkilliKiler.Entities.Istisnalar;

namespace AkilliKiler.Business.YapayZeka;

/// <summary>Kullanılabilecek sağlayıcılar, ayarlarda seçilen (ya da onun yerine kullanılan) sağlayıcı ve varsa ayar uyarısı.</summary>
/// <param name="Uyari">Ayarlardaki seçim kullanılamadıysa kullanıcıya bir kez gösterilecek açıklama.</param>
public sealed record SaglayiciSecenekleri(
    IReadOnlyList<ITarifOneriServisi> Saglayicilar,
    ITarifOneriServisi Varsayilan,
    string? Uyari);

/// <summary>
/// Yapay zeka sağlayıcılarını appsettings.Local.json'daki "YapayZeka" bölümüne göre oluşturur.
/// "YapayZeka:Saglayici" Ollama (varsayılan) ya da Claude olabilir. Claude seçili ama API anahtarı
/// yoksa Claude kullanılmaz; Ollama'ya geçilir ve kullanıcı uyarılır.
/// </summary>
public static class YapayZekaYapilandirmasi
{
    public static SaglayiciSecenekleri AyarlardanOlustur() =>
        Olustur(
            UygulamaAyarlari.Oku("YapayZeka:Saglayici"),
            UygulamaAyarlari.Oku("YapayZeka:Ollama:Adres"),
            UygulamaAyarlari.Oku("YapayZeka:Ollama:Model"),
            UygulamaAyarlari.Oku("YapayZeka:Claude:ApiAnahtari"),
            UygulamaAyarlari.Oku("YapayZeka:Claude:Model"));

    public static SaglayiciSecenekleri Olustur(
        string? saglayici, string? ollamaAdresi, string? ollamaModeli, string? claudeAnahtari, string? claudeModeli)
    {
        var uyarilar = new List<string>();

        OllamaTarifServisi ollama;
        try
        {
            ollama = new OllamaTarifServisi(ollamaAdresi, ollamaModeli);
        }
        catch (YapilandirmaException ex)
        {
            uyarilar.Add($"{ex.Message}\nVarsayılan adres ({OllamaTarifServisi.VarsayilanAdres}) kullanılıyor.");
            ollama = new OllamaTarifServisi(null, ollamaModeli);
        }

        var claude = new ClaudeTarifServisi(claudeAnahtari, claudeModeli);
        ITarifOneriServisi varsayilan = ollama;

        if (saglayici is null)
        {
            // Ayar yoksa yerel Ollama kullanılır.
        }
        else if (!Enum.TryParse<YapayZekaSaglayici>(saglayici, ignoreCase: true, out var secim) || !Enum.IsDefined(secim))
        {
            uyarilar.Add($"\"YapayZeka:Saglayici\" ayarındaki '{saglayici}' tanınmadı (Ollama ya da Claude olmalı). Ollama kullanılıyor.");
        }
        else if (secim == YapayZekaSaglayici.Claude)
        {
            if (claude.HazirMi)
                varsayilan = claude;
            else
                uyarilar.Add("Ayarlarda Claude seçili ama \"YapayZeka:Claude:ApiAnahtari\" boş olduğu için Claude kullanılamıyor. " +
                             "Yerel Ollama kullanılıyor.");
        }

        return new SaglayiciSecenekleri(
            new ITarifOneriServisi[] { ollama, claude },
            varsayilan,
            uyarilar.Count == 0 ? null : string.Join("\n\n", uyarilar));
    }
}
