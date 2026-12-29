namespace AkilliKiler.Entities.Istisnalar;

/// <summary>
/// Uygulamaya özgü tüm istisnaların ortak atası. Mesajı kullanıcıya
/// doğrudan gösterilebilecek Türkçe bir açıklamadır.
/// </summary>
public abstract class KilerException : Exception
{
    protected KilerException(string mesaj, Exception? icHata = null)
        : base(mesaj, icHata)
    {
    }

    /// <summary>Hata penceresinin başlığı. Her istisna türü kendi başlığını verir.</summary>
    public abstract string Baslik { get; }
}
