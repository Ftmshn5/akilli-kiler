namespace AkilliKiler.Entities;

/// <summary>
/// Tüm varlıkların ortak atası.
/// </summary>
public abstract class BaseEntity
{
    private DateTime _olusturmaTarihi = DateTime.UtcNow;

    public int Id { get; set; }

    /// <summary>Kaydın oluşturulma anı (UTC).</summary>
    public DateTime OlusturmaTarihi
    {
        get => _olusturmaTarihi;
        set => _olusturmaTarihi = Dogrula.Utc(value);
    }
}
