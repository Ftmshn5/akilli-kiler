using AkilliKiler.Business.Modeller;
using AkilliKiler.DataAccess;
using AkilliKiler.Entities;
using AkilliKiler.Entities.Enumlar;
using AkilliKiler.Entities.Istisnalar;

namespace AkilliKiler.Business;

public class MalzemeServisi : ServisTabani
{
    public MalzemeServisi(IVeriBirimiFabrikasi fabrika) : base(fabrika)
    {
    }

    /// <summary>Tüm malzemeleri toplam miktar, en yakın SKT ve stok durumuyla getirir.</summary>
    public Task<List<MalzemeOzeti>> TumunuGetirAsync() =>
        CalistirAsync(async vb =>
            (await vb.Malzemeler.TumunuGetirAsync())
                .Select(MalzemeOzeti.Olustur)
                .OrderBy(o => o.Ad, Siralama.Turkce)
                .ToList());

    public Task<MalzemeOzeti> GetirAsync(int id) =>
        CalistirAsync(async vb =>
        {
            var malzeme = await vb.Malzemeler.GetirAsync(id)
                ?? throw new KayitBulunamadiException("Malzeme", id);
            return MalzemeOzeti.Olustur(malzeme);
        });

    /// <summary>
    /// Yeni malzeme ekler. <paramref name="bozulabilir"/> değerine göre
    /// <see cref="BozulabilirMalzeme"/> ya da <see cref="KuruGida"/> oluşturulur.
    /// </summary>
    public Task<int> EkleAsync(string ad, int kategoriId, Birim birim, decimal minStok, bool bozulabilir) =>
        CalistirAsync(async vb =>
        {
            Malzeme malzeme = bozulabilir ? new BozulabilirMalzeme() : new KuruGida();
            malzeme.Ad = ad;
            malzeme.Birim = birim;
            malzeme.MinStok = minStok;
            malzeme.KategoriId = kategoriId;

            await KategoriVarOlmaliAsync(vb, kategoriId);
            await AdKullanilmiyorOlmaliAsync(vb, malzeme.Ad, haricId: null);

            await vb.Malzemeler.EkleAsync(malzeme);
            await vb.KaydetAsync();
            return malzeme.Id;
        });

    /// <summary>Malzemenin bilgilerini günceller. Türü (bozulabilir/kuru) sonradan değiştirilemez.</summary>
    public Task GuncelleAsync(int id, string ad, int kategoriId, Birim birim, decimal minStok) =>
        CalistirAsync(async vb =>
        {
            var malzeme = await vb.Malzemeler.GetirAsync(id)
                ?? throw new KayitBulunamadiException("Malzeme", id);

            malzeme.Ad = ad;
            malzeme.Birim = birim;
            malzeme.MinStok = minStok;
            if (malzeme.KategoriId != kategoriId)
            {
                await KategoriVarOlmaliAsync(vb, kategoriId);
                malzeme.KategoriId = kategoriId;
            }

            await AdKullanilmiyorOlmaliAsync(vb, malzeme.Ad, haricId: id);
            await vb.KaydetAsync();
        });

    /// <summary>Malzemeyi stok partileri, hareketleri ve alışveriş kalemleriyle birlikte siler.</summary>
    public Task SilAsync(int id) =>
        CalistirAsync(async vb =>
        {
            var malzeme = await vb.Malzemeler.GetirAsync(id)
                ?? throw new KayitBulunamadiException("Malzeme", id);

            if (await vb.Malzemeler.TarifteKullaniliyorMuAsync(id))
                throw new DogrulamaException("Malzeme",
                    $"'{malzeme.Ad}' en az bir tarifte kullanılıyor. Önce tariflerden çıkarın.");

            vb.Malzemeler.Sil(malzeme);
            await vb.KaydetAsync();
        });

    private static async Task KategoriVarOlmaliAsync(IVeriBirimi vb, int kategoriId)
    {
        if (!await vb.Kategoriler.VarMiAsync(k => k.Id == kategoriId))
            throw new DogrulamaException("Kategori", "Lütfen geçerli bir kategori seçin.");
    }

    private static async Task AdKullanilmiyorOlmaliAsync(IVeriBirimi vb, string ad, int? haricId)
    {
        var kucukAd = ad.ToLower();
        if (await vb.Malzemeler.VarMiAsync(m => m.Ad.ToLower() == kucukAd && m.Id != haricId))
            throw new DogrulamaException("Ad", $"'{ad}' adında bir malzeme zaten var.");
    }
}
