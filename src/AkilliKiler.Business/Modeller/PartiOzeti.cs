using AkilliKiler.Entities;
using AkilliKiler.Entities.Enumlar;

namespace AkilliKiler.Business.Modeller;

/// <summary>
/// Bir stok partisinin ekranda gösterilecek özeti.
/// </summary>
public record PartiOzeti(int Id, decimal Miktar, Birim Birim, DateOnly? SonKullanmaTarihi, DateTime EklenmeTarihi, int? KalanGun)
{
    public string MiktarYazisi => Birim.Yaz(Miktar);

    public string SktDurumu => KalanGun switch
    {
        null => "SKT yok",
        < 0 => "SKT geçti",
        0 => "Bugün son gün",
        int gun => $"{gun} gün kaldı"
    };

    internal static PartiOzeti Olustur(StokPartisi parti, Birim birim, DateOnly bugun) =>
        new(parti.Id,
            parti.Miktar,
            birim,
            parti.SonKullanmaTarihi,
            parti.EklenmeTarihi.ToLocalTime(),
            parti.SonKullanmaTarihi?.DayNumber - bugun.DayNumber);
}
