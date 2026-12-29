using System.Globalization;

namespace AkilliKiler.Business;

internal static class Siralama
{
    /// <summary>Türkçe alfabe sırasına göre, büyük/küçük harf duyarsız karşılaştırma (Ç, Ğ, İ, Ö, Ş, Ü doğru yerde).</summary>
    public static readonly StringComparer Turkce = StringComparer.Create(CultureInfo.GetCultureInfo("tr-TR"), ignoreCase: true);
}
