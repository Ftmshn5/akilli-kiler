using System.Text.Json;

namespace AkilliKiler.Business.YapayZeka;

/// <summary>
/// Model JSON'u parça parça yazarken, "tarifler" dizisinde yazımı tamamlanan her tarifi
/// hemen ayıklar. Böylece kullanıcı ilk tarifi, diğerleri yazılmaya devam ederken görebilir.
/// </summary>
internal sealed class ArtimliTarifOkuyucu
{
    private readonly JsonSerializerOptions _ayarlar;
    private int _bildirilen;

    public ArtimliTarifOkuyucu(JsonSerializerOptions ayarlar)
    {
        _ayarlar = ayarlar;
    }

    /// <summary>Şimdiye kadar gelen metinde yeni tamamlanan tarifleri döndürür.</summary>
    public IReadOnlyList<HamTarifOnerisi> YenileriAl(string metin)
    {
        var parcalar = TamamlananOgeler(metin);
        var yeniler = new List<HamTarifOnerisi>();

        for (; _bildirilen < parcalar.Count; _bildirilen++)
        {
            try
            {
                if (JsonSerializer.Deserialize<HamTarifOnerisi>(parcalar[_bildirilen], _ayarlar) is { } tarif)
                    yeniler.Add(tarif);
            }
            catch (JsonException)
            {
                // Bozuk öğe atlanır; yanıtın tamamı sonunda yine ayrıştırılıp denetlenir.
            }
        }

        return yeniler;
    }

    /// <summary>"tarifler" dizisinin içinde kapanışı gelmiş nesnelerin JSON metinleri.</summary>
    private static List<string> TamamlananOgeler(string metin)
    {
        var sonuc = new List<string>();
        var anahtar = metin.IndexOf("\"tarifler\"", StringComparison.Ordinal);
        if (anahtar < 0)
            return sonuc;
        var diziBasi = metin.IndexOf('[', anahtar);
        if (diziBasi < 0)
            return sonuc;

        var derinlik = 0;
        var metinIcinde = false;
        var kacis = false;
        var ogeBasi = -1;

        for (var i = diziBasi + 1; i < metin.Length; i++)
        {
            var c = metin[i];
            if (metinIcinde)
            {
                if (kacis) kacis = false;
                else if (c == '\\') kacis = true;
                else if (c == '"') metinIcinde = false;
                continue;
            }

            switch (c)
            {
                case '"':
                    metinIcinde = true;
                    break;
                case '{' or '[':
                    if (derinlik == 0 && c == '{')
                        ogeBasi = i;
                    derinlik++;
                    break;
                case '}' or ']':
                    if (derinlik == 0)
                        return sonuc; // "tarifler" dizisi kapandı
                    derinlik--;
                    if (derinlik == 0 && c == '}' && ogeBasi >= 0)
                    {
                        sonuc.Add(metin[ogeBasi..(i + 1)]);
                        ogeBasi = -1;
                    }
                    break;
            }
        }

        return sonuc;
    }
}
