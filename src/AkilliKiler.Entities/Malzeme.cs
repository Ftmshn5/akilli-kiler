using AkilliKiler.Entities.Enumlar;

namespace AkilliKiler.Entities;

/// <summary>
/// Kilerdeki bir malzeme türü. Stok miktarı malzemede değil,
/// <see cref="StokPartisi"/> kayıtlarında tutulur.
/// </summary>
public abstract class Malzeme : BaseEntity
{
    private string _ad = string.Empty;
    private decimal _minStok;

    public string Ad
    {
        get => _ad;
        set => _ad = Dogrula.BosOlamaz(value, nameof(Ad));
    }

    public int KategoriId { get; set; }
    public Kategori Kategori { get; set; } = null!;

    public Birim Birim { get; set; }

    public decimal MinStok
    {
        get => _minStok;
        set => _minStok = Dogrula.NegatifOlamaz(value, "Minimum stok");
    }

    public ICollection<StokPartisi> Partiler { get; set; } = new List<StokPartisi>();
    public ICollection<StokHareketi> Hareketler { get; set; } = new List<StokHareketi>();

    /// <summary>
    /// Malzemenin verilen partilere göre stok durumunu hesaplar.
    /// Her alt sınıf kendi kuralını uygular (çok biçimlilik).
    /// </summary>
    public abstract StokDurumu DurumHesapla(IEnumerable<StokPartisi> partiler);

    protected static decimal ToplamMiktar(IEnumerable<StokPartisi> partiler) =>
        partiler.Sum(p => p.Miktar);

    public override string ToString() => Ad;
}
