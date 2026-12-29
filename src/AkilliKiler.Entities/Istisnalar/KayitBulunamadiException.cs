namespace AkilliKiler.Entities.Istisnalar;

/// <summary>
/// İstenen kayıt veritabanında bulunamadığında (ör. başka bir pencerede silinmişse) fırlatılır.
/// </summary>
public class KayitBulunamadiException : KilerException
{
    public KayitBulunamadiException(string kayitTuru, int id)
        : base($"{kayitTuru} bulunamadı (Id: {id}). Kayıt silinmiş olabilir; listeyi yenileyip tekrar deneyin.")
    {
    }

    public override string Baslik => "Kayıt bulunamadı";
}
