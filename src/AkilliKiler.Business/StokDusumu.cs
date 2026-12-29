using AkilliKiler.DataAccess;
using AkilliKiler.Entities;

namespace AkilliKiler.Business;

/// <summary>
/// Bir malzemeden belirli miktarın FEFO kuralıyla (önce SKT'si en yakın parti) düşülmesi.
/// Önce <see cref="HazirlaAsync"/> ile yeterlilik kontrol edilir, sonra <see cref="Uygula"/> çağrılır.
/// </summary>
internal sealed class StokDusumu
{
    private readonly List<StokPartisi> _partiler;

    private StokDusumu(Malzeme malzeme, decimal gerekenMiktar, List<StokPartisi> partiler)
    {
        Malzeme = malzeme;
        GerekenMiktar = gerekenMiktar;
        _partiler = partiler;
    }

    public Malzeme Malzeme { get; }
    public decimal GerekenMiktar { get; }
    public decimal MevcutMiktar => _partiler.Sum(p => p.Miktar);

    /// <summary>Stok yetmiyorsa eksik bilgisi, yetiyorsa null.</summary>
    public EksikMalzeme? Eksik =>
        MevcutMiktar < GerekenMiktar
            ? new EksikMalzeme(Malzeme.Id, Malzeme.Ad, Malzeme.Birim, GerekenMiktar, MevcutMiktar)
            : null;

    public static async Task<StokDusumu> HazirlaAsync(IVeriBirimi veriBirimi, Malzeme malzeme, decimal gerekenMiktar, DateOnly bugun)
    {
        var partiler = await veriBirimi.StokPartileri.KullanilabilirPartileriGetirAsync(malzeme.Id, bugun);
        return new StokDusumu(malzeme, gerekenMiktar, partiler);
    }

    /// <summary>Miktarı partilerden FEFO sırasıyla düşer.</summary>
    public void Uygula()
    {
        if (Eksik is not null)
            throw new InvalidOperationException("Stok yetersizken düşüm uygulanamaz; önce Eksik kontrol edilmelidir.");

        var kalan = GerekenMiktar;
        foreach (var parti in _partiler)
        {
            if (kalan == 0)
                break;

            var alinan = Math.Min(parti.Miktar, kalan);
            parti.Miktar -= alinan;
            kalan -= alinan;
        }
    }
}
