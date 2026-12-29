using AkilliKiler.DataAccess;
using AkilliKiler.Entities;
using AkilliKiler.Entities.Istisnalar;

namespace AkilliKiler.Business;

public class KategoriServisi : ServisTabani
{
    public KategoriServisi(IVeriBirimiFabrikasi fabrika) : base(fabrika)
    {
    }

    public Task<List<Kategori>> TumunuGetirAsync() =>
        CalistirAsync(async vb =>
            (await vb.Kategoriler.TumunuGetirAsync())
                .OrderBy(k => k.Ad, Siralama.Turkce)
                .ToList());

    public Task<Kategori> EkleAsync(string ad) =>
        CalistirAsync(async vb =>
        {
            var kategori = new Kategori { Ad = ad };
            await AdKullanilmiyorOlmaliAsync(vb, kategori.Ad, haricId: null);

            await vb.Kategoriler.EkleAsync(kategori);
            await vb.KaydetAsync();
            return kategori;
        });

    public Task GuncelleAsync(int id, string yeniAd) =>
        CalistirAsync(async vb =>
        {
            var kategori = await vb.Kategoriler.GetirAsync(id)
                ?? throw new KayitBulunamadiException("Kategori", id);

            kategori.Ad = yeniAd;
            await AdKullanilmiyorOlmaliAsync(vb, kategori.Ad, haricId: id);
            await vb.KaydetAsync();
        });

    public Task SilAsync(int id) =>
        CalistirAsync(async vb =>
        {
            var kategori = await vb.Kategoriler.GetirAsync(id)
                ?? throw new KayitBulunamadiException("Kategori", id);

            if (await vb.Malzemeler.VarMiAsync(m => m.KategoriId == id))
                throw new DogrulamaException("Kategori",
                    $"'{kategori.Ad}' kategorisinde malzemeler var. Önce bu malzemeleri silin ya da başka bir kategoriye taşıyın.");

            vb.Kategoriler.Sil(kategori);
            await vb.KaydetAsync();
        });

    private static async Task AdKullanilmiyorOlmaliAsync(IVeriBirimi vb, string ad, int? haricId)
    {
        var kucukAd = ad.ToLower();
        if (await vb.Kategoriler.VarMiAsync(k => k.Ad.ToLower() == kucukAd && k.Id != haricId))
            throw new DogrulamaException("Ad", $"'{ad}' adında bir kategori zaten var.");
    }
}
