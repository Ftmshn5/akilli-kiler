using AkilliKiler.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AkilliKiler.DataAccess.Yapilandirmalar;

public class MalzemeYapilandirmasi : IEntityTypeConfiguration<Malzeme>
{
    public void Configure(EntityTypeBuilder<Malzeme> builder)
    {
        builder.ToTable("Malzemeler");

        // Tablo başına hiyerarşi (TPH): iki alt sınıf aynı tabloda, "Tur" sütunuyla ayrılır.
        builder.HasDiscriminator<string>("Tur")
            .HasValue<BozulabilirMalzeme>("BozulabilirMalzeme")
            .HasValue<KuruGida>("KuruGida");
        builder.Property("Tur").HasMaxLength(30);

        builder.Property(m => m.Ad).IsRequired().HasMaxLength(100);
        builder.HasIndex(m => m.Ad).IsUnique();

        builder.Property(m => m.Birim).HasConversion<string>().HasMaxLength(20);
        builder.Property(m => m.MinStok).HasPrecision(18, 3);

        // İçinde malzeme olan bir kategori silinemez.
        builder.HasOne(m => m.Kategori)
            .WithMany(k => k.Malzemeler)
            .HasForeignKey(m => m.KategoriId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
