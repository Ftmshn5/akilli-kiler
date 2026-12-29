using AkilliKiler.Entities;
using AkilliKiler.Entities.Enumlar;

namespace AkilliKiler.Business.Modeller;

/// <summary>
/// Kiler ekranında bir malzemenin tek satırda gösterilecek özeti.
/// </summary>
public record MalzemeOzeti(
    int Id,
    string Ad,
    int KategoriId,
    string KategoriAdi,
    Birim Birim,
    bool BozulabilirMi,
    decimal MinStok,
    decimal ToplamMiktar,
    DateOnly? EnYakinSkt,
    StokDurumu Durum)
{
    public string TurAdi => BozulabilirMi ? "Bozulabilir" : "Kuru gıda";
    public string MiktarYazisi => Birim.Yaz(ToplamMiktar);
    public string MinStokYazisi => Birim.Yaz(MinStok);
    public string DurumMetni => Durum.Metin();

    internal static MalzemeOzeti Olustur(Malzeme malzeme)
    {
        var doluPartiler = malzeme.Partiler.Where(p => p.Miktar > 0).ToList();

        return new MalzemeOzeti(
            malzeme.Id,
            malzeme.Ad,
            malzeme.KategoriId,
            malzeme.Kategori.Ad,
            malzeme.Birim,
            malzeme is BozulabilirMalzeme,
            malzeme.MinStok,
            doluPartiler.Sum(p => p.Miktar),
            doluPartiler.Min(p => p.SonKullanmaTarihi),
            // Çok biçimlilik: hangi alt sınıfsa onun kuralı çalışır.
            malzeme.DurumHesapla(doluPartiler));
    }
}
