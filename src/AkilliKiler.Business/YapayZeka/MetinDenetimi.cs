namespace AkilliKiler.Business.YapayZeka;

/// <summary>
/// Yapay zekanın ürettiği metinleri denetler. Küçük yerel modeller (ör. Qwen) zaman zaman
/// Türkçe metnin ortasında başka bir dile/alfabeye (çoğunlukla Çince) kayabiliyor.
/// </summary>
internal static class MetinDenetimi
{
    /// <summary>Latin alfabesi (Türkçe harfler dahil) dışında bir harf ya da Doğu Asya işareti varsa true.</summary>
    public static bool YabanciYaziVarMi(string? metin) =>
        metin is not null && metin.Any(YabanciMi);

    /// <summary>
    /// Hazırlanış adımlarını temizler: boş adımlar atılır; yabancı yazının başladığı adımdan itibaren
    /// (o adım dahil) hepsi kesilir. Geriye en az iki adım kalmazsa tarif kullanılamaz sayılır ve null döner.
    /// Adımlar satır sonuyla ayrılmış tek metin olarak döner (numaralandırma arayüzde yapılır).
    /// </summary>
    public static string? HazirlanisiTemizle(IReadOnlyList<string>? adimlar)
    {
        var temiz = new List<string>();
        foreach (var ham in adimlar ?? [])
        {
            if (string.IsNullOrWhiteSpace(ham))
                continue;
            if (YabanciYaziVarMi(ham))
                break;

            // Model numara yazdıysa ("1. ", "2) ") atılır; numaralandırmayı arayüz yapar.
            var adim = System.Text.RegularExpressions.Regex.Replace(ham.Trim(), @"^\d+\s*[.)]\s*", string.Empty);
            if (adim.Length > 0)
                temiz.Add(adim.Replace('\n', ' '));
        }

        return temiz.Count >= 2 ? string.Join('\n', temiz) : null;
    }

    private static bool YabanciMi(char c) =>
        // Latin Extended-B (U+024F) sonrası harfler: Kiril, Arap, Çince, Japonca, Korece...
        (char.IsLetter(c) && c > 'ɏ') ||
        // Doğu Asya noktalama işaretleri ve tam genişlikli karakterler (，。！ gibi).
        c is >= '　' and <= '〿' or >= '＀' and <= '￯';
}
