namespace AkilliKiler.Entities.Enumlar;

/// <summary>
/// Bir malzemenin stok durumu. Bozulabilir malzemeler ilk üç değeri,
/// kuru gıdalar son üç değeri kullanır.
/// </summary>
public enum StokDurumu
{
    Taze,
    Yaklasiyor,
    Bozuk,
    Yeterli,
    Azaliyor,
    Bitti
}
