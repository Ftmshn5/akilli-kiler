using AkilliKiler.Entities.Enumlar;

namespace AkilliKiler.Entities;

public class Tarif : BaseEntity
{
    private string _ad = string.Empty;
    private int _hazirlamaSuresiDk;
    private int _porsiyon = 1;

    public string Ad
    {
        get => _ad;
        set => _ad = Dogrula.BosOlamaz(value, nameof(Ad), 150);
    }

    public string? Aciklama { get; set; }

    public int HazirlamaSuresiDk
    {
        get => _hazirlamaSuresiDk;
        set => _hazirlamaSuresiDk = Dogrula.NegatifOlamaz(value, "Hazırlama süresi");
    }

    public int Porsiyon
    {
        get => _porsiyon;
        set => _porsiyon = Dogrula.Pozitif(value, nameof(Porsiyon));
    }

    public TarifKaynagi Kaynak { get; set; } = TarifKaynagi.Kullanici;

    public ICollection<TarifMalzeme> Malzemeler { get; set; } = new List<TarifMalzeme>();

    public override string ToString() => Ad;
}
