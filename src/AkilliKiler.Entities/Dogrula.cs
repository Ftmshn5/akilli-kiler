using AkilliKiler.Entities.Istisnalar;

namespace AkilliKiler.Entities;

/// <summary>
/// Varlık property'lerinde ortak kullanılan doğrulama kuralları.
/// </summary>
internal static class Dogrula
{
    public static string BosOlamaz(string? deger, string alanAdi, int enFazlaUzunluk = 100)
    {
        if (string.IsNullOrWhiteSpace(deger))
            throw new DogrulamaException(alanAdi, $"{alanAdi} boş bırakılamaz.");

        var temiz = deger.Trim();
        if (temiz.Length > enFazlaUzunluk)
            throw new DogrulamaException(alanAdi, $"{alanAdi} en fazla {enFazlaUzunluk} karakter olabilir.");

        return temiz;
    }

    /// <summary>
    /// Tarihi UTC'ye çevirir. PostgreSQL (timestamp with time zone) yalnızca UTC kabul eder.
    /// Türü belirtilmemiş tarihler yerel saat kabul edilir.
    /// </summary>
    public static DateTime Utc(DateTime deger) => deger.Kind switch
    {
        DateTimeKind.Utc => deger,
        DateTimeKind.Local => deger.ToUniversalTime(),
        _ => DateTime.SpecifyKind(deger, DateTimeKind.Local).ToUniversalTime()
    };

    public static T Pozitif<T>(T deger, string alanAdi) where T : struct, IComparable<T>
    {
        if (deger.CompareTo(default) <= 0)
            throw new DogrulamaException(alanAdi, $"{alanAdi} sıfırdan büyük olmalıdır.");
        return deger;
    }

    public static T NegatifOlamaz<T>(T deger, string alanAdi) where T : struct, IComparable<T>
    {
        if (deger.CompareTo(default) < 0)
            throw new DogrulamaException(alanAdi, $"{alanAdi} negatif olamaz.");
        return deger;
    }
}
