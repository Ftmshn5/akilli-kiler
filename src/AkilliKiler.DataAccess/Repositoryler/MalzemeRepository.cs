using AkilliKiler.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliKiler.DataAccess.Repositoryler;

public interface IMalzemeRepository : IRepository<Malzeme>
{
    Task<bool> TarifteKullaniliyorMuAsync(int malzemeId, CancellationToken iptal = default);
}

/// <summary>
/// Malzemeleri kategorisi ve stok partileriyle birlikte yükler
/// (stok durumu hesabı partilere ihtiyaç duyar).
/// </summary>
public class MalzemeRepository : Repository<Malzeme>, IMalzemeRepository
{
    public MalzemeRepository(KilerDbContext context) : base(context)
    {
    }

    protected override IQueryable<Malzeme> Sorgu =>
        Set.Include(m => m.Kategori)
           .Include(m => m.Partiler);

    public override Task<List<Malzeme>> TumunuGetirAsync(CancellationToken iptal = default) =>
        Sorgu.OrderBy(m => m.Ad).ToListAsync(iptal);

    public Task<bool> TarifteKullaniliyorMuAsync(int malzemeId, CancellationToken iptal = default) =>
        Context.TarifMalzemeleri.AnyAsync(tm => tm.MalzemeId == malzemeId, iptal);
}
