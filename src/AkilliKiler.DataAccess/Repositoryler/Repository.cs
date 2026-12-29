using System.Linq.Expressions;
using AkilliKiler.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliKiler.DataAccess.Repositoryler;

/// <summary>
/// <see cref="IRepository{T}"/>'nin EF Core ile genel uygulaması. İlişkili verileri
/// birlikte yüklemesi gereken repository'ler bu sınıftan türeyip
/// <see cref="Sorgu"/> özelliğini ezer.
/// </summary>
public class Repository<T> : IRepository<T> where T : BaseEntity
{
    protected KilerDbContext Context { get; }
    protected DbSet<T> Set { get; }

    public Repository(KilerDbContext context)
    {
        Context = context;
        Set = context.Set<T>();
    }

    /// <summary>Getir/TumunuGetir/Bul işlemlerinin temel sorgusu.</summary>
    protected virtual IQueryable<T> Sorgu => Set;

    public Task<T?> GetirAsync(int id, CancellationToken iptal = default) =>
        Sorgu.FirstOrDefaultAsync(v => v.Id == id, iptal);

    public virtual Task<List<T>> TumunuGetirAsync(CancellationToken iptal = default) =>
        Sorgu.ToListAsync(iptal);

    public Task<List<T>> BulAsync(Expression<Func<T, bool>> kosul, CancellationToken iptal = default) =>
        Sorgu.Where(kosul).ToListAsync(iptal);

    public Task<bool> VarMiAsync(Expression<Func<T, bool>> kosul, CancellationToken iptal = default) =>
        Set.AnyAsync(kosul, iptal);

    public async Task EkleAsync(T varlik, CancellationToken iptal = default) =>
        await Set.AddAsync(varlik, iptal);

    public void Sil(T varlik) => Set.Remove(varlik);
}
