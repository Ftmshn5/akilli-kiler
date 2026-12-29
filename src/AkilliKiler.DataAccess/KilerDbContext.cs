using AkilliKiler.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliKiler.DataAccess;

public class KilerDbContext : DbContext
{
    public KilerDbContext(DbContextOptions<KilerDbContext> options)
        : base(options)
    {
    }

    public DbSet<Kategori> Kategoriler => Set<Kategori>();
    public DbSet<Malzeme> Malzemeler => Set<Malzeme>();
    public DbSet<StokPartisi> StokPartileri => Set<StokPartisi>();
    public DbSet<StokHareketi> StokHareketleri => Set<StokHareketi>();
    public DbSet<Tarif> Tarifler => Set<Tarif>();
    public DbSet<TarifMalzeme> TarifMalzemeleri => Set<TarifMalzeme>();
    public DbSet<AlisverisKalemi> AlisverisKalemleri => Set<AlisverisKalemi>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Yapilandirmalar klasöründeki tüm IEntityTypeConfiguration sınıflarını uygular.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(KilerDbContext).Assembly);
    }
}
