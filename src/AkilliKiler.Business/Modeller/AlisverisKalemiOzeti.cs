using AkilliKiler.Entities;
using AkilliKiler.Entities.Enumlar;

namespace AkilliKiler.Business.Modeller;

/// <summary>
/// Alışveriş listesinde bir kalemin ekranda gösterilecek özeti.
/// </summary>
public record AlisverisKalemiOzeti(
    int Id,
    int MalzemeId,
    string MalzemeAdi,
    string KategoriAdi,
    Birim Birim,
    decimal Miktar,
    bool AlindiMi)
{
    public string MiktarYazisi => Birim.Yaz(Miktar);
    public string DurumMetni => AlindiMi ? "Alındı" : "Alınacak";

    internal static AlisverisKalemiOzeti Olustur(AlisverisKalemi kalem) =>
        new(kalem.Id,
            kalem.MalzemeId,
            kalem.Malzeme.Ad,
            kalem.Malzeme.Kategori.Ad,
            kalem.Malzeme.Birim,
            kalem.Miktar,
            kalem.AlindiMi);
}
