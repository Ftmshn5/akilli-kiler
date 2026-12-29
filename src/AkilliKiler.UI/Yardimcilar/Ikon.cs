using DevExpress.Images;
using DevExpress.Utils.Svg;

namespace AkilliKiler.UI.Yardimcilar;

/// <summary>
/// Uygulamada kullanılan SVG ikonlar (DevExpress'in hazır ikon kütüphanesinden).
/// İkonlar renklerini seçili temaya göre otomatik ayarlar.
/// </summary>
internal static class Ikon
{
    public const string Ekle = "actions_add";
    public const string Duzenle = "actions_edit";
    public const string Sil = "actions_trash";
    public const string Yenile = "actions_refresh";
    public const string StokEkle = "actions_addcircled";
    public const string Tuket = "actions_removecircled";
    public const string Atik = "actions_deletecircled";
    public const string Kategori = "actions_label";
    public const string Kiler = "shopping_box";
    public const string Tarif = "actions_book";
    public const string Pisir = "travel_restaurant";
    public const string Sepet = "shopping_shoppingcart";
    public const string YapayZeka = "business_idea";
    public const string Onay = "actions_check";
    public const string OnayDaire = "actions_checkcircled";
    public const string Temizle = "actions_clear";
    public const string Saat = "actions_clock";
    public const string Uyari = "security_warningcircled1";
    public const string Liste = "actions_list";
    public const string Kullanici = "actions_user";
    public const string Sut = "travel_cafe";
    public const string Sebze = "travel_forest";
    public const string Paket = "shopping_package";
    public const string Donuk = "weather_snow";
    public const string Tablo = "actions_table";
    public const string Kartlar = "actions_window";
    public const string Ara = "actions_zoom";
    public const string Partiler = "actions_list";
    public const string Rapor = "business_report";
    public const string Yazdir = "actions_print";

    private static readonly Dictionary<string, SvgImage?> Onbellek = new();

    /// <summary>"icon builder" grubundaki ikonu getirir; bulunamazsa null.</summary>
    public static SvgImage? Al(string ad)
    {
        if (!Onbellek.TryGetValue(ad, out var ikon))
        {
            ikon = ImageResourceCache.Default.GetSvgImage($"svgimages/icon%20builder/{ad}.svg");
            Onbellek[ad] = ikon;
        }
        return ikon;
    }
}
