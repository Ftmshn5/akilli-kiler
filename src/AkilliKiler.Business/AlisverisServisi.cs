using AkilliKiler.Business.Modeller;
using AkilliKiler.DataAccess;
using AkilliKiler.Entities;
using AkilliKiler.Entities.Enumlar;
using AkilliKiler.Entities.Istisnalar;

namespace AkilliKiler.Business;

public class AlisverisServisi : ServisTabani
{
    public AlisverisServisi(IVeriBirimiFabrikasi fabrika) : base(fabrika)
    {
    }

    /// <summary>Alışveriş listesi; alınmamış kalemler önce, sonra malzeme adına göre.</summary>
    public Task<List<AlisverisKalemiOzeti>> TumunuGetirAsync() =>
        CalistirAsync(async vb =>
            (await vb.AlisverisKalemleri.TumunuGetirAsync())
                .Select(AlisverisKalemiOzeti.Olustur)
                .OrderBy(k => k.AlindiMi)
                .ThenBy(k => k.MalzemeAdi, Siralama.Turkce)
                .ToList());

    /// <summary>
    /// Listeye malzeme ekler. Aynı malzeme listede henüz alınmamış olarak duruyorsa
    /// yeni satır açılmaz, miktarı artırılır.
    /// </summary>
    public Task EkleAsync(int malzemeId, decimal miktar)
    {
        PozitifOlmali(miktar);

        return CalistirAsync(async vb =>
        {
            await ListeyeEkleAsync(vb, malzemeId, miktar);
            await vb.KaydetAsync();
        });
    }

    /// <summary>
    /// Bir tarif için eksik kalan malzemeleri listeye ekler. Aynı malzeme listede henüz alınmamış olarak
    /// varsa miktarlar TOPLANMAZ: yeni miktar, mevcut ile eksik miktarın büyüğü olur (tekrar tekrar
    /// basmak listeyi şişirmez). Listede yoksa yeni kalem açılır. Adet ve paket birimindeki miktarlar
    /// yukarı yuvarlanır (yarım yumurta alınamaz).
    /// </summary>
    public Task<EksikEklemeSonucu> EksikleriEkleAsync(IEnumerable<EksikMalzeme> eksikler)
    {
        var eklenecekler = eksikler
            .Where(e => e.EksikMiktar > 0)
            .GroupBy(e => e.MalzemeId)
            .Select(g => (MalzemeId: g.Key, Miktar: AlinacakMiktar(g.First().Birim, g.Sum(e => e.EksikMiktar))))
            .ToList();

        if (eklenecekler.Count == 0)
            throw new DogrulamaException("Eksikler", "Eklenecek eksik malzeme yok; tarifin tüm malzemeleri stokta var.");

        return CalistirAsync(async vb =>
        {
            int eklenen = 0, guncellenen = 0, zatenVar = 0;
            foreach (var (malzemeId, eksikMiktar) in eklenecekler)
            {
                if (!await vb.Malzemeler.VarMiAsync(m => m.Id == malzemeId))
                    throw new KayitBulunamadiException("Malzeme", malzemeId);

                var mevcut = (await vb.AlisverisKalemleri.BulAsync(a => a.MalzemeId == malzemeId && !a.AlindiMi))
                    .FirstOrDefault();

                if (mevcut is null)
                {
                    await vb.AlisverisKalemleri.EkleAsync(new AlisverisKalemi { MalzemeId = malzemeId, Miktar = eksikMiktar });
                    eklenen++;
                }
                else if (eksikMiktar > mevcut.Miktar)
                {
                    mevcut.Miktar = eksikMiktar;
                    guncellenen++;
                }
                else
                {
                    zatenVar++;
                }
            }

            await vb.KaydetAsync();
            return new EksikEklemeSonucu(eklenen, guncellenen, zatenVar);
        });
    }

    public Task AlindiOlarakIsaretleAsync(int kalemId, bool alindi) =>
        CalistirAsync(async vb =>
        {
            var kalem = await vb.AlisverisKalemleri.GetirAsync(kalemId)
                ?? throw new KayitBulunamadiException("Alışveriş kalemi", kalemId);

            kalem.AlindiMi = alindi;
            await vb.KaydetAsync();
        });

    public Task SilAsync(int kalemId) =>
        CalistirAsync(async vb =>
        {
            var kalem = await vb.AlisverisKalemleri.GetirAsync(kalemId)
                ?? throw new KayitBulunamadiException("Alışveriş kalemi", kalemId);

            vb.AlisverisKalemleri.Sil(kalem);
            await vb.KaydetAsync();
        });

    /// <summary>Alındı olarak işaretlenmiş tüm kalemleri listeden siler.</summary>
    /// <returns>Silinen kalem sayısı.</returns>
    public Task<int> AlinanlariTemizleAsync() =>
        CalistirAsync(async vb =>
        {
            var alinanlar = await vb.AlisverisKalemleri.BulAsync(a => a.AlindiMi);
            foreach (var kalem in alinanlar)
                vb.AlisverisKalemleri.Sil(kalem);

            await vb.KaydetAsync();
            return alinanlar.Count;
        });

    private static async Task ListeyeEkleAsync(IVeriBirimi vb, int malzemeId, decimal miktar)
    {
        if (!await vb.Malzemeler.VarMiAsync(m => m.Id == malzemeId))
            throw new KayitBulunamadiException("Malzeme", malzemeId);

        var mevcut = (await vb.AlisverisKalemleri.BulAsync(a => a.MalzemeId == malzemeId && !a.AlindiMi))
            .FirstOrDefault();

        if (mevcut is not null)
            mevcut.Miktar += miktar;
        else
            await vb.AlisverisKalemleri.EkleAsync(new AlisverisKalemi { MalzemeId = malzemeId, Miktar = miktar });
    }

    private static decimal AlinacakMiktar(Birim birim, decimal eksik) =>
        birim is Birim.Adet or Birim.Paket ? Math.Ceiling(eksik) : eksik;
}
