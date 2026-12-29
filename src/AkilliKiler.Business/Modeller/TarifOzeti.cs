using AkilliKiler.Entities;
using AkilliKiler.Entities.Enumlar;

namespace AkilliKiler.Business.Modeller;

/// <summary>
/// Tarifin bir malzemesi ve o malzemenin şu an kullanılabilir (SKT'si geçmemiş) stoğu.
/// </summary>
/// <param name="MevcutMiktar">Kullanılabilir (SKT'si geçmemiş) miktar.</param>
/// <param name="SktGecmisMiktar">SKT'si geçtiği için hesaba katılmayan miktar.</param>
public record TarifMalzemeOzeti(
    int MalzemeId, string MalzemeAdi, Birim Birim, decimal GerekenMiktar, decimal MevcutMiktar, decimal SktGecmisMiktar = 0)
{
    public bool YeterliMi => MevcutMiktar >= GerekenMiktar;
    public string GerekenYazisi => Birim.Yaz(GerekenMiktar);

    /// <summary>"Stokta" sütunu; SKT'si geçmiş parti varsa ayrıca belirtilir (ör. "0 adet (4 adet SKT geçmiş)").</summary>
    public string MevcutYazisi => SktGecmisMiktar > 0
        ? $"{Birim.Yaz(MevcutMiktar)} ({Birim.Yaz(SktGecmisMiktar)} SKT geçmiş)"
        : Birim.Yaz(MevcutMiktar);
    public string DurumMetni => YeterliMi ? "Yeterli" : $"Eksik: {Birim.Yaz(GerekenMiktar - MevcutMiktar)}";
}

/// <summary>
/// Tarifler ekranında bir tarifin özeti: bilgileri, malzemeleri ve şu an pişirilebilir olup olmadığı.
/// </summary>
public record TarifOzeti(
    int Id,
    string Ad,
    string? Aciklama,
    int HazirlamaSuresiDk,
    int Porsiyon,
    TarifKaynagi Kaynak,
    IReadOnlyList<TarifMalzemeOzeti> Malzemeler)
{
    public int EksikSayisi => Malzemeler.Count(m => !m.YeterliMi);
    public bool PisirilebilirMi => EksikSayisi == 0;
    public string DurumMetni => PisirilebilirMi ? "Pişirilebilir" : $"{EksikSayisi} malzeme eksik";
    public string KaynakMetni => Kaynak.Metin();

    public IReadOnlyList<EksikMalzeme> Eksikler =>
        Malzemeler.Where(m => !m.YeterliMi)
                  .Select(m => new EksikMalzeme(m.MalzemeId, m.MalzemeAdi, m.Birim, m.GerekenMiktar, m.MevcutMiktar))
                  .ToList();

    internal static TarifOzeti Olustur(
        Tarif tarif,
        IReadOnlyDictionary<int, decimal> kullanilabilirMiktarlar,
        IReadOnlyDictionary<int, decimal>? sktGecmisMiktarlar = null) =>
        new(tarif.Id,
            tarif.Ad,
            tarif.Aciklama,
            tarif.HazirlamaSuresiDk,
            tarif.Porsiyon,
            tarif.Kaynak,
            tarif.Malzemeler
                .Select(tm => new TarifMalzemeOzeti(
                    tm.MalzemeId,
                    tm.Malzeme.Ad,
                    tm.Malzeme.Birim,
                    tm.Miktar,
                    kullanilabilirMiktarlar.GetValueOrDefault(tm.MalzemeId),
                    sktGecmisMiktarlar?.GetValueOrDefault(tm.MalzemeId) ?? 0))
                .OrderBy(m => m.MalzemeAdi, Siralama.Turkce)
                .ToList());
}
