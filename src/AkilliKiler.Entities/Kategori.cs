namespace AkilliKiler.Entities;

public class Kategori : BaseEntity
{
    private string _ad = string.Empty;

    public string Ad
    {
        get => _ad;
        set => _ad = Dogrula.BosOlamaz(value, nameof(Ad), 50);
    }

    public ICollection<Malzeme> Malzemeler { get; set; } = new List<Malzeme>();

    public override string ToString() => Ad;
}
