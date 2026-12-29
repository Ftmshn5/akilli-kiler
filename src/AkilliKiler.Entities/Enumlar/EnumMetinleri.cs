namespace AkilliKiler.Entities.Enumlar;

/// <summary>
/// Enum değerlerinin kullanıcıya gösterilecek Türkçe karşılıkları
/// (kod adlarında Türkçe karakter kullanılmadığı için).
/// </summary>
public static class EnumMetinleri
{
    public static string Metin(this StokDurumu durum) => durum switch
    {
        StokDurumu.Taze => "Taze",
        StokDurumu.Yaklasiyor => "SKT yaklaşıyor",
        StokDurumu.Bozuk => "SKT geçti",
        StokDurumu.Yeterli => "Yeterli",
        StokDurumu.Azaliyor => "Azalıyor",
        StokDurumu.Bitti => "Bitti",
        _ => durum.ToString()
    };

    public static string Metin(this TarifKaynagi kaynak) => kaynak switch
    {
        TarifKaynagi.Kullanici => "Kullanıcı",
        TarifKaynagi.YapayZeka => "Yapay zeka",
        _ => kaynak.ToString()
    };
}
