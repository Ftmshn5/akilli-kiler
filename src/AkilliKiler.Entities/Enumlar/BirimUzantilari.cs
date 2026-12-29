using System.Globalization;

namespace AkilliKiler.Entities.Enumlar;

public static class BirimUzantilari
{
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    /// <summary>Birimin kısa yazımı: kg, g, L, ml, adet, paket.</summary>
    public static string Kisaltma(this Birim birim) => birim switch
    {
        Birim.Adet => "adet",
        Birim.Gram => "g",
        Birim.Kilogram => "kg",
        Birim.Mililitre => "ml",
        Birim.Litre => "L",
        Birim.Paket => "paket",
        _ => birim.ToString()
    };

    /// <summary>Miktarı birimiyle birlikte okunur biçimde yazar (ör. "1,5 kg").</summary>
    public static string Yaz(this Birim birim, decimal miktar) =>
        $"{miktar.ToString("0.###", Turkce)} {birim.Kisaltma()}";
}
