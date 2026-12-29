using AkilliKiler.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AkilliKiler.DataAccess.Yapilandirmalar;

public class KategoriYapilandirmasi : IEntityTypeConfiguration<Kategori>
{
    public void Configure(EntityTypeBuilder<Kategori> builder)
    {
        builder.ToTable("Kategoriler");

        builder.Property(k => k.Ad).IsRequired().HasMaxLength(50);
        builder.HasIndex(k => k.Ad).IsUnique();
    }
}
