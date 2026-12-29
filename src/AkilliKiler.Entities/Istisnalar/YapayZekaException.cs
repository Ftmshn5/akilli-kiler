namespace AkilliKiler.Entities.Istisnalar;

/// <summary>
/// Yapay zeka servisine ulaşılamadığında ya da servisin yanıtı kullanılamadığında fırlatılır.
/// </summary>
public class YapayZekaException : KilerException
{
    public YapayZekaException(string mesaj, Exception? icHata = null)
        : base(mesaj, icHata)
    {
    }

    public override string Baslik => "Yapay zeka önerisi alınamadı";
}
