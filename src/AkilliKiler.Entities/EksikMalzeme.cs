using AkilliKiler.Entities.Enumlar;

namespace AkilliKiler.Entities;

/// <summary>
/// Bir işlem için stokta yetmeyen malzeme ve eksik miktarı.
/// </summary>
public record EksikMalzeme(int MalzemeId, string MalzemeAdi, Birim Birim, decimal GerekenMiktar, decimal MevcutMiktar)
{
    public decimal EksikMiktar => GerekenMiktar - MevcutMiktar;

    public override string ToString() =>
        $"{MalzemeAdi}: {Birim.Yaz(GerekenMiktar)} gerekli, {Birim.Yaz(MevcutMiktar)} var";
}
