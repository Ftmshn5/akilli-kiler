using AkilliKiler.Entities.Enumlar;

namespace AkilliKiler.Entities;

/// <summary>
/// Son kullanma tarihi olan malzeme (süt, et, sebze...). Durumu SKT'ye göre belirlenir.
/// </summary>
public class BozulabilirMalzeme : Malzeme
{
    /// <summary>SKT'ye bu kadar gün veya daha az kalmışsa "Yaklaşıyor" sayılır.</summary>
    public const int YaklasmaGunSayisi = 3;

    public override StokDurumu DurumHesapla(IEnumerable<StokPartisi> partiler)
    {
        var dolu = partiler.Where(p => p.Miktar > 0).ToList();
        if (dolu.Count == 0)
            return StokDurumu.Bitti;

        // SKT kullanıcının yerel takvimine göre değerlendirilir.
        var bugun = DateOnly.FromDateTime(DateTime.Now);
        var tarihler = dolu
            .Where(p => p.SonKullanmaTarihi.HasValue)
            .Select(p => p.SonKullanmaTarihi!.Value)
            .ToList();

        if (tarihler.Count == 0)
            return StokDurumu.Taze;

        var enYakin = tarihler.Min();
        if (enYakin < bugun)
            return StokDurumu.Bozuk;
        if (enYakin.DayNumber - bugun.DayNumber <= YaklasmaGunSayisi)
            return StokDurumu.Yaklasiyor;
        return StokDurumu.Taze;
    }
}
