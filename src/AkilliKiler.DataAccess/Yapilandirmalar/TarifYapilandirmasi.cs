using AkilliKiler.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AkilliKiler.DataAccess.Yapilandirmalar;

public class TarifYapilandirmasi : IEntityTypeConfiguration<Tarif>
{
    public void Configure(EntityTypeBuilder<Tarif> builder)
    {
        builder.ToTable("Tarifler");

        builder.Property(t => t.Ad).IsRequired().HasMaxLength(150);
        builder.Property(t => t.Aciklama).HasMaxLength(4000);
        builder.Property(t => t.Kaynak).HasConversion<string>().HasMaxLength(20);
    }
}
