using AkilliKiler.Business.Modeller;
using AkilliKiler.DataAccess;
using AkilliKiler.Entities;
using AkilliKiler.Entities.Enumlar;
using AkilliKiler.Entities.Istisnalar;

namespace AkilliKiler.Business;

public class StokServisi : ServisTabani
{
    public StokServisi(IVeriBirimiFabrikasi fabrika) : base(fabrika)
    {
    }

    /// <summary>Malzemenin içinde ürün kalan partileri, SKT'si en yakın olan önce gelecek şekilde.</summary>
    public Task<List<PartiOzeti>> PartileriGetirAsync(int malzemeId) =>
        CalistirAsync(async vb =>
        {
            var malzeme = await vb.Malzemeler.GetirAsync(malzemeId)
                ?? throw new KayitBulunamadiException("Malzeme", malzemeId);

            var bugun = Bugun;
            return (await vb.StokPartileri.MalzemeninPartileriniGetirAsync(malzemeId))
                .Select(p => PartiOzeti.Olustur(p, malzeme.Birim, bugun))
                .ToList();
        });

    /// <summary>
    /// Stoğa yeni parti ekler ve giriş hareketi kaydeder.
    /// Miktar pozitif olmalı; SKT geçmiş olamaz; bozulabilir malzemelerde SKT zorunludur.
    /// </summary>
    public Task<StokPartisi> StokEkleAsync(int malzemeId, decimal miktar, DateOnly? sonKullanmaTarihi, string? aciklama = null)
    {
        PozitifOlmali(miktar);
        if (sonKullanmaTarihi < Bugun)
            throw new DogrulamaException("Son kullanma tarihi",
                "Son kullanma tarihi geçmiş bir ürün stoğa eklenemez.");

        return CalistirAsync(async vb =>
        {
            var malzeme = await vb.Malzemeler.GetirAsync(malzemeId)
                ?? throw new KayitBulunamadiException("Malzeme", malzemeId);

            if (malzeme is BozulabilirMalzeme && sonKullanmaTarihi is null)
                throw new DogrulamaException("Son kullanma tarihi",
                    $"'{malzeme.Ad}' bozulabilir bir malzeme; son kullanma tarihi girilmelidir.");

            var parti = new StokPartisi
            {
                MalzemeId = malzemeId,
                Miktar = miktar,
                SonKullanmaTarihi = sonKullanmaTarihi
            };
            await vb.StokPartileri.EkleAsync(parti);
            await vb.StokHareketleri.EkleAsync(new StokHareketi
            {
                MalzemeId = malzemeId,
                Tur = HareketTuru.Giris,
                Miktar = miktar,
                Aciklama = aciklama
            });

            await vb.KaydetAsync();
            return parti;
        });
    }

    /// <summary>
    /// Malzemeden belirtilen miktarı FEFO kuralıyla düşer. SKT'si geçmiş partiler kullanılmaz.
    /// Stok yetmezse <see cref="YetersizStokException"/> fırlatılır ve hiçbir şey düşülmez.
    /// </summary>
    public Task TuketAsync(int malzemeId, decimal miktar, string? aciklama = null)
    {
        PozitifOlmali(miktar);

        return CalistirAsync(async vb =>
        {
            var malzeme = await vb.Malzemeler.GetirAsync(malzemeId)
                ?? throw new KayitBulunamadiException("Malzeme", malzemeId);

            var dusum = await StokDusumu.HazirlaAsync(vb, malzeme, miktar, Bugun);
            if (dusum.Eksik is { } eksik)
                throw new YetersizStokException(eksik);

            dusum.Uygula();
            await vb.StokHareketleri.EkleAsync(new StokHareketi
            {
                MalzemeId = malzemeId,
                Tur = HareketTuru.Tuketim,
                Miktar = miktar,
                Aciklama = aciklama
            });
            await vb.KaydetAsync();
        });
    }

    /// <summary>Partide kalan miktarın tamamını atık olarak kaydeder (bozulan ürünler için).</summary>
    public Task AtigaAyirAsync(int partiId, string? aciklama = null) =>
        CalistirAsync(async vb =>
        {
            var parti = await vb.StokPartileri.GetirAsync(partiId)
                ?? throw new KayitBulunamadiException("Stok partisi", partiId);

            if (parti.Miktar == 0)
                throw new DogrulamaException("Miktar", "Bu partide atılacak ürün kalmamış.");

            await vb.StokHareketleri.EkleAsync(new StokHareketi
            {
                MalzemeId = parti.MalzemeId,
                Tur = HareketTuru.Atik,
                Miktar = parti.Miktar,
                Aciklama = aciklama ?? (parti.SonKullanmaTarihi < Bugun ? "SKT geçti" : null)
            });
            parti.Miktar = 0;
            await vb.KaydetAsync();
        });
}
