using AkilliKiler.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AkilliKiler.DataAccess.Yapilandirmalar;

public class StokHareketiYapilandirmasi : IEntityTypeConfiguration<StokHareketi>
{
    public void Configure(EntityTypeBuilder<StokHareketi> builder)
    {
        builder.ToTable("StokHareketleri");

        builder.Property(h => h.Tur).HasConversion<string>().HasMaxLength(20);
        builder.Property(h => h.Miktar).HasPrecision(18, 3);
        builder.Property(h => h.Aciklama).HasMaxLength(250);

        builder.HasIndex(h => h.Tarih);

        builder.HasOne(h => h.Malzeme)
            .WithMany(m => m.Hareketler)
            .HasForeignKey(h => h.MalzemeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
