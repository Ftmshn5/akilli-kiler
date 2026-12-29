using AkilliKiler.DataAccess.Repositoryler;
using AkilliKiler.Entities;
using AkilliKiler.Entities.Istisnalar;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AkilliKiler.DataAccess;

public class VeriBirimi : IVeriBirimi
{
    private readonly KilerDbContext _context;

    public VeriBirimi(KilerDbContext context)
    {
        _context = context;
        Kategoriler = new Repository<Kategori>(context);
        Malzemeler = new MalzemeRepository(context);
        StokPartileri = new StokPartisiRepository(context);
        StokHareketleri = new Repository<StokHareketi>(context);
        Tarifler = new TarifRepository(context);
        AlisverisKalemleri = new AlisverisRepository(context);
    }

    public IRepository<Kategori> Kategoriler { get; }
    public IMalzemeRepository Malzemeler { get; }
    public IStokPartisiRepository StokPartileri { get; }
    public IRepository<StokHareketi> StokHareketleri { get; }
    public ITarifRepository Tarifler { get; }
    public IAlisverisRepository AlisverisKalemleri { get; }

    public async Task KaydetAsync(CancellationToken iptal = default)
    {
        try
        {
            await _context.SaveChangesAsync(iptal);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw new VeritabaniException("Aynı ada sahip bir kayıt zaten var.", ex);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            throw new VeritabaniException("Bu kayıt başka kayıtlarda kullanıldığı için bu işlem yapılamıyor.", ex);
        }
        catch (DbUpdateException ex)
        {
            throw new VeritabaniException("Değişiklikler veritabanına kaydedilemedi.", ex);
        }
    }

    public async Task IslemIcindeCalistirAsync(Func<Task> islem, CancellationToken iptal = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(iptal);
        try
        {
            await islem();
            await transaction.CommitAsync(iptal);
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            _context.ChangeTracker.Clear();
            throw;
        }
    }

    public ValueTask DisposeAsync() => _context.DisposeAsync();
}

/// <summary>
/// Ayar dosyasındaki bağlantıyla yeni bir <see cref="VeriBirimi"/> üretir.
/// </summary>
public class VeriBirimiFabrikasi : IVeriBirimiFabrikasi
{
    public IVeriBirimi Olustur() => new VeriBirimi(KilerDbContextFabrikasi.Olustur());
}
