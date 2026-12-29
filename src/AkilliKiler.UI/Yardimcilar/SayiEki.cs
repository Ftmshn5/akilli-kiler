namespace AkilliKiler.UI.Yardimcilar;

/// <summary>
/// Rakamla yazılan sayılara Türkçe ek getirir. Ek, sayının okunuşundaki son kelimeye göre
/// ünlü uyumuyla belirlenir (3 → "3'ünün", 6 → "6'sının", 40 → "40'ının").
/// </summary>
internal static class SayiEki
{
    // Okunuştaki son kelimeye göre iyelik + tamlayan eki ("-in" / "-nin" biçimleri).
    private static readonly string[] Birler = ["", "inin", "sinin", "ünün", "ünün", "inin", "sının", "sinin", "inin", "unun"];
    private static readonly string[] Onlar = ["", "unun", "sinin", "unun", "ının", "sinin", "ının", "inin", "inin", "ının"];

    /// <summary>"3'ünün SKT'si geçti" gibi kullanımlar için: sayı + kesme işareti + ek.</summary>
    public static string Iyelik(int sayi)
    {
        var n = Math.Abs(sayi);
        string ek;
        if (n == 0) ek = "ının";                          // sıfır
        else if (n % 10 != 0) ek = Birler[n % 10];
        else if (n % 100 != 0) ek = Onlar[n / 10 % 10];
        else if (n % 1000 != 0) ek = "ünün";               // yüz
        else if (n % 1_000_000 != 0) ek = "inin";          // bin
        else ek = "unun";                                  // milyon
        return $"{sayi}'{ek}";
    }
}
