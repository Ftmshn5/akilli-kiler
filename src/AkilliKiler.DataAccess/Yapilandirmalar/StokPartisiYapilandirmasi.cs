using AkilliKiler.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AkilliKiler.DataAccess.Yapilandirmalar;

public class StokPartisiYapilandirmasi : IEntityTypeConfiguration<StokPartisi>
{
    public void Configure(EntityTypeBuilder<StokPartisi> builder)
    {
        builder.ToTable("StokPartileri");

        // SonKullanmaTarihi (DateOnly) PostgreSQL'de otomatik olarak "date" sütunu olur.
        builder.Property(p => p.Miktar).HasPrecision(18, 3);

        // FEFO (önce SKT'si en yakın parti) sorguları için.
        builder.HasIndex(p => new { p.MalzemeId, p.SonKullanmaTarihi });

        builder.HasOne(p => p.Malzeme)
            .WithMany(m => m.Partiler)
            .HasForeignKey(p => p.MalzemeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
