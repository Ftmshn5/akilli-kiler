namespace AkilliKiler.Business.Modeller;

/// <summary>Öneri sürerken arayüze verilen bilgi.</summary>
/// <param name="UretilenKarakter">Yapay zekanın o ana kadar yazdığı karakter sayısı.</param>
/// <param name="YeniTarif">Yazımı yeni biten ve doğrulanan tarif; yoksa null.</param>
/// <param name="Durum">Yeniden deneme gibi özel bir aşamada bekleme göstergesine yazılacak metin; normal akışta null.</param>
public record OneriIlerlemesi(int UretilenKarakter, TarifOnerisi? YeniTarif = null, string? Durum = null);
