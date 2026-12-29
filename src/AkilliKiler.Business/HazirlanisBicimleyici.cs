using System.Text.RegularExpressions;

namespace AkilliKiler.Business;

/// <summary>
/// Tarifin hazırlanış metnini ekranda göstermek için biçimlendirir: her adım ayrı satırda ve numaralı.
/// </summary>
public static class HazirlanisBicimleyici
{
    private static readonly Regex BastakiNumara = new(@"^\s*(\d+\s*[.)]|[-•*])\s*", RegexOptions.Compiled);
    private static readonly Regex CumleSonu = new(@"(?<=[.!?])\s+(?=\p{Lu})", RegexOptions.Compiled);

    /// <summary>
    /// Adımları ayrı satırlara böler ve "1. ", "2. " diye numaralar. Metin satırlara bölünmemişse
    /// (tek paragraf) adımlar cümle sonlarından ayrılır. Metindeki eski numaralar atılıp yeniden verilir.
    /// </summary>
    public static IReadOnlyList<string> Adimlar(string? metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
            return [];

        var satirlar = metin.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (satirlar.Length == 1)
            satirlar = CumleSonu.Split(satirlar[0]);

        return satirlar
            .Select(s => BastakiNumara.Replace(s, string.Empty).Trim())
            .Where(s => s.Length > 0)
            .ToList();
    }

    /// <summary>Her adım ayrı satırda, numaralı metin (ör. "1. Soğanı kavurun.\r\n2. ...").</summary>
    public static string Numarala(string? metin) =>
        string.Join(Environment.NewLine, Adimlar(metin).Select((adim, i) => $"{i + 1}. {adim}"));
}
