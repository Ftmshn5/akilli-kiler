namespace AkilliKiler.Entities;

/// <summary>
/// Bir malzemenin aynı SKT'ye sahip paketi. Tüketildikçe miktarı azalır.
/// </summary>
public class StokPartisi : BaseEntity
{
    private decimal _miktar;
    private DateTime _eklenmeTarihi = DateTime.UtcNow;

    public int MalzemeId { get; set; }
    public Malzeme Malzeme { get; set; } = null!;

    public decimal Miktar
    {
        get => _miktar;
        set => _miktar = Dogrula.NegatifOlamaz(value, nameof(Miktar));
    }

    /// <summary>Partinin kilere eklendiği an (UTC).</summary>
    public DateTime EklenmeTarihi
    {
        get => _eklenmeTarihi;
        set => _eklenmeTarihi = Dogrula.Utc(value);
    }

    /// <summary>Son kullanma tarihi; saat bilgisi gerekmediği için yalnızca tarih. Kuru gıdalarda boş olabilir.</summary>
    public DateOnly? SonKullanmaTarihi { get; set; }
}
