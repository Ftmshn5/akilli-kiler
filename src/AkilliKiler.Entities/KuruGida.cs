using AkilliKiler.Entities.Enumlar;

namespace AkilliKiler.Entities;

/// <summary>
/// Uzun ömürlü malzeme (un, pirinç, makarna...). Durumu minimum stoğa göre belirlenir.
/// </summary>
public class KuruGida : Malzeme
{
    public override StokDurumu DurumHesapla(IEnumerable<StokPartisi> partiler)
    {
        var toplam = ToplamMiktar(partiler);

        if (toplam <= 0)
            return StokDurumu.Bitti;
        if (toplam <= MinStok)
            return StokDurumu.Azaliyor;
        return StokDurumu.Yeterli;
    }
}
