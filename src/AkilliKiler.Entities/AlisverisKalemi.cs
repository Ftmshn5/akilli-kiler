namespace AkilliKiler.Entities;

public class AlisverisKalemi : BaseEntity
{
    private decimal _miktar;

    public int MalzemeId { get; set; }
    public Malzeme Malzeme { get; set; } = null!;

    public decimal Miktar
    {
        get => _miktar;
        set => _miktar = Dogrula.Pozitif(value, nameof(Miktar));
    }

    public bool AlindiMi { get; set; }
}
