using System.Data.Common;
using AkilliKiler.DataAccess;
using AkilliKiler.Entities.Istisnalar;

namespace AkilliKiler.Business;

/// <summary>
/// Tüm servislerin ortak atası. Her işlem için yeni bir veri birimi açar, iş bitince kapatır
/// ve bağlantı hatalarını kullanıcıya gösterilebilecek <see cref="VeritabaniException"/>'a çevirir.
/// </summary>
public abstract class ServisTabani
{
    private readonly IVeriBirimiFabrikasi _fabrika;

    protected ServisTabani(IVeriBirimiFabrikasi fabrika)
    {
        _fabrika = fabrika;
    }

    /// <summary>SKT karşılaştırmaları için kullanıcının yerel takvimindeki bugün.</summary>
    protected static DateOnly Bugun => DateOnly.FromDateTime(DateTime.Now);

    protected async Task<T> CalistirAsync<T>(Func<IVeriBirimi, Task<T>> islem)
    {
        try
        {
            await using var veriBirimi = _fabrika.Olustur();
            return await islem(veriBirimi);
        }
        catch (DbException ex)
        {
            throw new VeritabaniException(
                "Veritabanına ulaşılamadı. Docker Desktop'ın açık ve 'akillikiler-db' konteynerinin çalışır durumda olduğundan emin olun.", ex);
        }
    }

    protected Task CalistirAsync(Func<IVeriBirimi, Task> islem) =>
        CalistirAsync(async veriBirimi =>
        {
            await islem(veriBirimi);
            return true;
        });

    protected static void PozitifOlmali(decimal miktar, string alanAdi = "Miktar")
    {
        if (miktar <= 0)
            throw new DogrulamaException(alanAdi, $"{alanAdi} sıfırdan büyük olmalıdır.");
    }
}
