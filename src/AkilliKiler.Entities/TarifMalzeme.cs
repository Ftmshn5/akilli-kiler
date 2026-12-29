namespace AkilliKiler.Entities;

/// <summary>
/// Tarif ile malzeme arasındaki çoka-çok ilişki. Anahtarı (TarifId, MalzemeId)
/// bileşik anahtar olduğu için <see cref="BaseEntity"/>'den türemez.
/// </summary>
public class TarifMalzeme
{
    private decimal _miktar;

    public int TarifId { get; set; }
    public Tarif Tarif { get; set; } = null!;

    public int MalzemeId { get; set; }
    public Malzeme Malzeme { get; set; } = null!;

    public decimal Miktar
    {
        get => _miktar;
        set => _miktar = Dogrula.Pozitif(value, nameof(Miktar));
    }
}
