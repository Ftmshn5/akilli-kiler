using AkilliKiler.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliKiler.DataAccess.Repositoryler;

public interface IStokPartisiRepository : IRepository<StokPartisi>
{
    /// <summary>
    /// Malzemenin tüketilebilir partilerini FEFO sırasıyla getirir:
    /// miktarı sıfırdan büyük, SKT'si geçmemiş; önce SKT'si en yakın olan,
    /// SKT'si olmayanlar en sonda, eşitlikte önce eklenen.
    /// </summary>
    Task<List<StokPartisi>> KullanilabilirPartileriGetirAsync(int malzemeId, DateOnly bugun, CancellationToken iptal = default);

    /// <summary>Malzemenin içinde ürün kalan tüm partileri (SKT'si geçmişler dahil).</summary>
    Task<List<StokPartisi>> MalzemeninPartileriniGetirAsync(int malzemeId, CancellationToken iptal = default);

    /// <summary>Her malzemenin tüketilebilir (SKT'si geçmemiş) toplam miktarı; anahtar MalzemeId.</summary>
    Task<Dictionary<int, decimal>> KullanilabilirMiktarlariGetirAsync(DateOnly bugun, CancellationToken iptal = default);

    /// <summary>Her malzemenin SKT'si geçmiş (kullanılamayan) partilerinin toplam miktarı; anahtar MalzemeId.</summary>
    Task<Dictionary<int, decimal>> SktGecmisMiktarlariGetirAsync(DateOnly bugun, CancellationToken iptal = default);
}

public class StokPartisiRepository : Repository<StokPartisi>, IStokPartisiRepository
{
    public StokPartisiRepository(KilerDbContext context) : base(context)
    {
    }

    protected override IQueryable<StokPartisi> Sorgu => Set.Include(p => p.Malzeme);

    public Task<List<StokPartisi>> KullanilabilirPartileriGetirAsync(int malzemeId, DateOnly bugun, CancellationToken iptal = default) =>
        Kullanilabilir(bugun)
           .Where(p => p.MalzemeId == malzemeId)
           .OrderBy(p => p.SonKullanmaTarihi == null)
           .ThenBy(p => p.SonKullanmaTarihi)
           .ThenBy(p => p.EklenmeTarihi)
           .ToListAsync(iptal);

    public Task<Dictionary<int, decimal>> KullanilabilirMiktarlariGetirAsync(DateOnly bugun, CancellationToken iptal = default) =>
        Kullanilabilir(bugun)
           .GroupBy(p => p.MalzemeId)
           .Select(g => new { MalzemeId = g.Key, Toplam = g.Sum(p => p.Miktar) })
           .ToDictionaryAsync(x => x.MalzemeId, x => x.Toplam, iptal);

    public Task<Dictionary<int, decimal>> SktGecmisMiktarlariGetirAsync(DateOnly bugun, CancellationToken iptal = default) =>
        Set.Where(p => p.Miktar > 0 && p.SonKullanmaTarihi != null && p.SonKullanmaTarihi < bugun)
           .GroupBy(p => p.MalzemeId)
           .Select(g => new { MalzemeId = g.Key, Toplam = g.Sum(p => p.Miktar) })
           .ToDictionaryAsync(x => x.MalzemeId, x => x.Toplam, iptal);

    /// <summary>İçinde ürün kalan ve SKT'si geçmemiş partiler.</summary>
    private IQueryable<StokPartisi> Kullanilabilir(DateOnly bugun) =>
        Set.Where(p => p.Miktar > 0 && (p.SonKullanmaTarihi == null || p.SonKullanmaTarihi >= bugun));

    public Task<List<StokPartisi>> MalzemeninPartileriniGetirAsync(int malzemeId, CancellationToken iptal = default) =>
        Set.Where(p => p.MalzemeId == malzemeId && p.Miktar > 0)
           .OrderBy(p => p.SonKullanmaTarihi == null)
           .ThenBy(p => p.SonKullanmaTarihi)
           .ThenBy(p => p.EklenmeTarihi)
           .ToListAsync(iptal);
}
