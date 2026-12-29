using AkilliKiler.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliKiler.DataAccess.Repositoryler;

public interface IAlisverisRepository : IRepository<AlisverisKalemi>
{
}

/// <summary>
/// Alışveriş kalemlerini malzemesi ve kategorisiyle birlikte; alınmamışlar önce gelecek şekilde yükler.
/// </summary>
public class AlisverisRepository : Repository<AlisverisKalemi>, IAlisverisRepository
{
    public AlisverisRepository(KilerDbContext context) : base(context)
    {
    }

    protected override IQueryable<AlisverisKalemi> Sorgu =>
        Set.Include(a => a.Malzeme)
           .ThenInclude(m => m.Kategori);

    public override Task<List<AlisverisKalemi>> TumunuGetirAsync(CancellationToken iptal = default) =>
        Sorgu.OrderBy(a => a.AlindiMi)
             .ThenBy(a => a.Malzeme.Ad)
             .ToListAsync(iptal);
}
