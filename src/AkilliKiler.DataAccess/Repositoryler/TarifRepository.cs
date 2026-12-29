using AkilliKiler.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliKiler.DataAccess.Repositoryler;

public interface ITarifRepository : IRepository<Tarif>
{
}

/// <summary>
/// Tarifleri malzeme listeleriyle (ve her malzemenin kendisiyle) birlikte yükler.
/// </summary>
public class TarifRepository : Repository<Tarif>, ITarifRepository
{
    public TarifRepository(KilerDbContext context) : base(context)
    {
    }

    protected override IQueryable<Tarif> Sorgu =>
        Set.Include(t => t.Malzemeler)
           .ThenInclude(tm => tm.Malzeme);

    public override Task<List<Tarif>> TumunuGetirAsync(CancellationToken iptal = default) =>
        Sorgu.OrderBy(t => t.Ad).ToListAsync(iptal);
}
