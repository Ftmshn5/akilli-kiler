using AkilliKiler.Entities.Enumlar;

namespace AkilliKiler.Entities;

/// <summary>
/// Stoğa giriş, tüketim veya atık kaydı (geçmiş ve raporlar için).
/// </summary>
public class StokHareketi : BaseEntity
{
    private decimal _miktar;
    private string? _aciklama;
    private DateTime _tarih = DateTime.UtcNow;

    public int MalzemeId { get; set; }
    public Malzeme Malzeme { get; set; } = null!;

    public HareketTuru Tur { get; set; }

    public decimal Miktar
    {
        get => _miktar;
        set => _miktar = Dogrula.Pozitif(value, nameof(Miktar));
    }

    /// <summary>Hareketin gerçekleştiği an (UTC).</summary>
    public DateTime Tarih
    {
        get => _tarih;
        set => _tarih = Dogrula.Utc(value);
    }

    public string? Aciklama
    {
        get => _aciklama;
        set => _aciklama = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
