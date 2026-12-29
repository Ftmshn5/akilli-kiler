namespace AkilliKiler.Business.YapayZeka;

/// <summary>Tarif önerisi alınabilecek yapay zeka sağlayıcıları.</summary>
public enum YapayZekaSaglayici
{
    /// <summary>Bilgisayarda yerel çalışan Ollama (internet ve anahtar gerekmez).</summary>
    Ollama,

    /// <summary>Anthropic Claude API (internet ve API anahtarı gerekir).</summary>
    Claude
}

/// <summary>
/// Kilerdeki malzemelere göre tarif öneren yapay zeka servisi. Farklı sağlayıcılar
/// (<see cref="OllamaTarifServisi"/>, <see cref="ClaudeTarifServisi"/>) bu arayüzü uygulayarak
/// birbirinin yerine kullanılabilir.
/// </summary>
public interface ITarifOneriServisi
{
    YapayZekaSaglayici Saglayici { get; }

    /// <summary>Kullanıcıya gösterilecek ad (ör. "Ollama – qwen2.5:7b (yerel)").</summary>
    string Ad { get; }

    /// <summary>Servis kullanıma hazır mı (ör. API anahtarı girilmiş mi).</summary>
    bool HazirMi { get; }

    /// <summary><see cref="HazirMi"/> false ise kullanıcıya gösterilecek açıklama.</summary>
    string HazirDegilAciklamasi { get; }

    /// <summary>Verilen kiler listesine göre tarif önerileri ister.</summary>
    /// <param name="ilerleme">
    /// Yanıtı parça parça alan sağlayıcılar, o ana kadar üretilen karakter sayısını ve
    /// yazımı biten her tarifi (bitmesini beklemeden) bildirir.
    /// </param>
    /// <exception cref="Entities.Istisnalar.YapayZekaException">Servise ulaşılamazsa ya da yanıt kullanılamazsa.</exception>
    Task<IReadOnlyList<HamTarifOnerisi>> OnerileriAlAsync(
        OneriIstegi istek, IProgress<SaglayiciIlerlemesi>? ilerleme = null, CancellationToken iptal = default);

    /// <summary>
    /// İsteği önceden hazırlar (ön ısıtma): yerel model belleğe yüklenir ve kiler listesini okuyup
    /// önbelleğe alır. Asıl istekte model doğrudan yazmaya başlar. Hata olursa sessizce geçilir.
    /// </summary>
    Task OnIsitAsync(OneriIstegi istek, CancellationToken iptal = default);
}

/// <param name="UretilenKarakter">Modelin o ana kadar yazdığı karakter sayısı.</param>
/// <param name="TamamlananTarif">Yazımı yeni biten tarif; yoksa null.</param>
public record SaglayiciIlerlemesi(int UretilenKarakter, HamTarifOnerisi? TamamlananTarif = null);

/// <summary>Yapay zekaya gönderilen kilerdeki bir malzeme.</summary>
/// <param name="Birim">Kısaltma (g, kg, adet...); önerideki miktarlar bu birimle verilir.</param>
/// <param name="KullanilabilirMiktar">SKT'si geçmemiş partilerin toplamı; 0 ise stokta yok.</param>
/// <param name="EnYakinSkt">Kullanılabilir partiler içinde en yakın son kullanma tarihi.</param>
/// <param name="SktyeKalanGun">Bugünden <paramref name="EnYakinSkt"/>'ye kalan gün.</param>
public record KilerKalemi(
    int MalzemeId,
    string Ad,
    string Kategori,
    string Birim,
    decimal KullanilabilirMiktar,
    DateOnly? EnYakinSkt,
    int? SktyeKalanGun);

/// <param name="KullaniciIstegi">Kullanıcının ek isteği (ör. "vejetaryen, 30 dakikadan kısa"); boş olabilir.</param>
/// <param name="Duzeltme">Yeniden denemede, önceki yanıttaki tarifin neden reddedildiği (modele geri bildirim); ilk denemede null.</param>
/// <param name="Deneme">Kaçıncı deneme (1 = ilk istek).</param>
public record OneriIstegi(
    DateOnly Bugun,
    IReadOnlyList<KilerKalemi> Kiler,
    int TarifSayisi,
    string? KullaniciIstegi,
    string? Duzeltme = null,
    int Deneme = 1);

/// <summary>Yapay zekanın döndürdüğü, henüz doğrulanmamış tarif önerisi.</summary>
public record HamTarifOnerisi(
    string Ad,
    string Neden,
    IReadOnlyList<string> Hazirlanis,
    int HazirlamaSuresiDk,
    int Porsiyon,
    IReadOnlyList<HamTarifMalzemesi> Malzemeler);

public record HamTarifMalzemesi(int MalzemeId, decimal Miktar);
