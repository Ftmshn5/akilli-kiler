using System.Linq.Expressions;
using AkilliKiler.Entities;

namespace AkilliKiler.DataAccess.Repositoryler;

/// <summary>
/// Tüm varlıklar için ortak veri erişim işlemleri. Değişiklikler
/// <see cref="IVeriBirimi.KaydetAsync"/> çağrılana kadar veritabanına yazılmaz.
/// </summary>
public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetirAsync(int id, CancellationToken iptal = default);
    Task<List<T>> TumunuGetirAsync(CancellationToken iptal = default);
    Task<List<T>> BulAsync(Expression<Func<T, bool>> kosul, CancellationToken iptal = default);
    Task<bool> VarMiAsync(Expression<Func<T, bool>> kosul, CancellationToken iptal = default);
    Task EkleAsync(T varlik, CancellationToken iptal = default);
    void Sil(T varlik);
}
