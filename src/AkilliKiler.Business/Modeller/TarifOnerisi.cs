using AkilliKiler.Entities;

namespace AkilliKiler.Business.Modeller;

/// <summary>
/// Yapay zekanın önerdiği, doğrulanmış ama henüz kaydedilmemiş tarif.
/// </summary>
/// <param name="Tarif">Kaydedilmeye hazır tarif (Kaynak: YapayZeka). Kaydetmek için <see cref="TarifServisi.EkleAsync"/>.</param>
/// <param name="Ozet">Malzemelerin şu anki stokla karşılaştırması ve eksikler.</param>
/// <param name="Neden">Yapay zekanın bu tarifi neden önerdiği.</param>
public record TarifOnerisi(Tarif Tarif, TarifOzeti Ozet, string Neden)
{
    public string Ad => Ozet.Ad;
    public int HazirlamaSuresiDk => Ozet.HazirlamaSuresiDk;
    public int Porsiyon => Ozet.Porsiyon;
    public string DurumMetni => Ozet.DurumMetni;
    public bool PisirilebilirMi => Ozet.PisirilebilirMi;
}
