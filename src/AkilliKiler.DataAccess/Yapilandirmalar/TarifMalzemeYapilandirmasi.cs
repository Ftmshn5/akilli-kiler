using AkilliKiler.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AkilliKiler.DataAccess.Yapilandirmalar;

public class TarifMalzemeYapilandirmasi : IEntityTypeConfiguration<TarifMalzeme>
{
    public void Configure(EntityTypeBuilder<TarifMalzeme> builder)
    {
        builder.ToTable("TarifMalzemeleri");

        // Bileşik anahtar: bir tarifte aynı malzeme bir kez yer alır.
        builder.HasKey(tm => new { tm.TarifId, tm.MalzemeId });

        builder.Property(tm => tm.Miktar).HasPrecision(18, 3);

        // Tarif silinince malzeme satırları da silinir.
        builder.HasOne(tm => tm.Tarif)
            .WithMany(t => t.Malzemeler)
            .HasForeignKey(tm => tm.TarifId)
            .OnDelete(DeleteBehavior.Cascade);

        // Bir tarifte kullanılan malzeme silinemez.
        builder.HasOne(tm => tm.Malzeme)
            .WithMany()
            .HasForeignKey(tm => tm.MalzemeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
