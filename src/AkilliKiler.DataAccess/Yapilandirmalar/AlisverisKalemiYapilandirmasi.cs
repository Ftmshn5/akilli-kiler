using AkilliKiler.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AkilliKiler.DataAccess.Yapilandirmalar;

public class AlisverisKalemiYapilandirmasi : IEntityTypeConfiguration<AlisverisKalemi>
{
    public void Configure(EntityTypeBuilder<AlisverisKalemi> builder)
    {
        builder.ToTable("AlisverisKalemleri");

        builder.Property(a => a.Miktar).HasPrecision(18, 3);

        builder.HasOne(a => a.Malzeme)
            .WithMany()
            .HasForeignKey(a => a.MalzemeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
