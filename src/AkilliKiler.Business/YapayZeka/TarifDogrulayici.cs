using AkilliKiler.Entities;
using AkilliKiler.Entities.Enumlar;

namespace AkilliKiler.Business.YapayZeka;

/// <summary>
/// Yapay zekanın önerdiği tariflerin makul olup olmadığını denetler. Küçük yerel modeller
/// zaman zaman saçma miktarlar üretebiliyor (ör. 4 kişilik tarifte 100 kg şeker); bu sınıf
/// porsiyon başına düşen miktarı birime göre bir üst sınırla karşılaştırır.
/// </summary>
public static class TarifDogrulayici
{
    /// <summary>Bir porsiyon için bir malzemeden kullanılabilecek en fazla miktar (malzemenin kendi biriminde).</summary>
    public static decimal PorsiyonBasinaUstSinir(Birim birim) => birim switch
    {
        Birim.Gram => 1000m,
        Birim.Kilogram => 1m,
        Birim.Mililitre => 1000m,
        Birim.Litre => 1m,
        Birim.Adet => 12m,
        Birim.Paket => 2m,
        _ => decimal.MaxValue
    };

    /// <summary>
    /// Tarifteki miktarları denetler.
    /// </summary>
    /// <returns>Tarif makulse null; değilse kullanıcıya gösterilebilecek Türkçe açıklama.</returns>
    public static string? Dogrula(Tarif tarif)
    {
        var porsiyon = Math.Max(tarif.Porsiyon, 1);

        foreach (var satir in tarif.Malzemeler)
        {
            var birim = satir.Malzeme.Birim;
            var porsiyonBasina = satir.Miktar / porsiyon;
            var sinir = PorsiyonBasinaUstSinir(birim);

            if (porsiyonBasina > sinir)
                return $"'{tarif.Ad}' tarifinde {satir.Malzeme.Ad} miktarı makul değil: " +
                       $"{birim.Yaz(satir.Miktar)} ({tarif.Porsiyon} porsiyon için porsiyon başına en fazla {birim.Yaz(sinir)} beklenir).";
        }

        return null;
    }
}
