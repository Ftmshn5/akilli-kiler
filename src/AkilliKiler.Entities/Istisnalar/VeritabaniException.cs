namespace AkilliKiler.Entities.Istisnalar;

/// <summary>
/// Veritabanına bağlanılamadığında ya da veritabanı hazırlanamadığında fırlatılır.
/// </summary>
public class VeritabaniException : KilerException
{
    public VeritabaniException(string mesaj, Exception? icHata = null)
        : base(mesaj, icHata)
    {
    }

    public override string Baslik => "Veritabanı hatası";
}
