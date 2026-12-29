namespace AkilliKiler.Entities.Istisnalar;

/// <summary>
/// Bir alana geçersiz değer atanmaya çalışıldığında fırlatılır.
/// </summary>
public class DogrulamaException : KilerException
{
    public string AlanAdi { get; }

    public DogrulamaException(string alanAdi, string mesaj)
        : base(mesaj)
    {
        AlanAdi = alanAdi;
    }

    public override string Baslik => "Geçersiz bilgi";
}
