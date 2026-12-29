namespace AkilliKiler.Entities.Istisnalar;

/// <summary>
/// Ayar dosyası eksik ya da hatalı olduğunda fırlatılır.
/// </summary>
public class YapilandirmaException : KilerException
{
    public YapilandirmaException(string mesaj, Exception? icHata = null)
        : base(mesaj, icHata)
    {
    }

    public override string Baslik => "Ayar hatası";
}
