using AkilliKiler.DataAccess.Repositoryler;
using AkilliKiler.Entities;

namespace AkilliKiler.DataAccess;

/// <summary>
/// Tek bir iş için kullanılan repository'leri ve bunların ortak kaydetme/transaction
/// işlemlerini bir arada tutar (Unit of Work). Her iş için yenisi oluşturulup atılır.
/// </summary>
public interface IVeriBirimi : IAsyncDisposable
{
    IRepository<Kategori> Kategoriler { get; }
    IMalzemeRepository Malzemeler { get; }
    IStokPartisiRepository StokPartileri { get; }
    IRepository<StokHareketi> StokHareketleri { get; }
    ITarifRepository Tarifler { get; }
    IAlisverisRepository AlisverisKalemleri { get; }

    /// <summary>Bekleyen tüm değişiklikleri tek seferde veritabanına yazar.</summary>
    Task KaydetAsync(CancellationToken iptal = default);

    /// <summary>
    /// Verilen işi bir veritabanı transaction'ı içinde çalıştırır. İş istisna fırlatırsa
    /// transaction geri alınır ve bekleyen değişiklikler unutulur.
    /// </summary>
    Task IslemIcindeCalistirAsync(Func<Task> islem, CancellationToken iptal = default);
}

public interface IVeriBirimiFabrikasi
{
    IVeriBirimi Olustur();
}
