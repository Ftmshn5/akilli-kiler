using AkilliKiler.Business.Modeller;
using AkilliKiler.DataAccess;
using AkilliKiler.Entities;
using AkilliKiler.Entities.Enumlar;
using AkilliKiler.Entities.Istisnalar;

namespace AkilliKiler.Business;

public class TarifServisi : ServisTabani
{
    public TarifServisi(IVeriBirimiFabrikasi fabrika) : base(fabrika)
    {
    }

    public Task<List<Tarif>> TumunuGetirAsync() =>
        CalistirAsync(async vb =>
            (await vb.Tarifler.TumunuGetirAsync())
                .OrderBy(t => t.Ad, Siralama.Turkce)
                .ToList());

    /// <summary>
    /// Tüm tarifleri, her malzemenin kullanılabilir stoğu ve tarifin şu an pişirilebilir
    /// olup olmadığıyla birlikte getirir (iki sorguda).
    /// </summary>
    public Task<List<TarifOzeti>> OzetleriGetirAsync() =>
        CalistirAsync(async vb =>
        {
            var tarifler = await vb.Tarifler.TumunuGetirAsync();
            var miktarlar = await vb.StokPartileri.KullanilabilirMiktarlariGetirAsync(Bugun);
            var sktGecmis = await vb.StokPartileri.SktGecmisMiktarlariGetirAsync(Bugun);

            return tarifler
                .Select(t => TarifOzeti.Olustur(t, miktarlar, sktGecmis))
                .OrderBy(o => o.Ad, Siralama.Turkce)
                .ToList();
        });

    public Task<Tarif> GetirAsync(int id) =>
        CalistirAsync(async vb =>
            await vb.Tarifler.GetirAsync(id) ?? throw new KayitBulunamadiException("Tarif", id));

    /// <summary>
    /// Yeni tarif ekler. Tarifin <see cref="Tarif.Malzemeler"/> listesinde her satır için
    /// yalnızca MalzemeId ve Miktar doldurulmuş olması yeterlidir.
    /// </summary>
    public Task<int> EkleAsync(Tarif tarif) =>
        CalistirAsync(async vb =>
        {
            await MalzemeListesiGecerliOlmaliAsync(vb, tarif.Malzemeler);

            var yeni = new Tarif
            {
                Ad = tarif.Ad,
                Aciklama = tarif.Aciklama,
                HazirlamaSuresiDk = tarif.HazirlamaSuresiDk,
                Porsiyon = tarif.Porsiyon,
                Kaynak = tarif.Kaynak
            };
            foreach (var satir in tarif.Malzemeler)
                yeni.Malzemeler.Add(new TarifMalzeme { MalzemeId = satir.MalzemeId, Miktar = satir.Miktar });

            await vb.Tarifler.EkleAsync(yeni);
            await vb.KaydetAsync();
            return yeni.Id;
        });

    /// <summary>Tarifin bilgilerini ve malzeme listesini, verilen tarif nesnesine göre günceller.</summary>
    public Task GuncelleAsync(Tarif guncel) =>
        CalistirAsync(async vb =>
        {
            var tarif = await vb.Tarifler.GetirAsync(guncel.Id)
                ?? throw new KayitBulunamadiException("Tarif", guncel.Id);

            await MalzemeListesiGecerliOlmaliAsync(vb, guncel.Malzemeler);

            tarif.Ad = guncel.Ad;
            tarif.Aciklama = guncel.Aciklama;
            tarif.HazirlamaSuresiDk = guncel.HazirlamaSuresiDk;
            tarif.Porsiyon = guncel.Porsiyon;

            var yeniMiktarlar = guncel.Malzemeler.ToDictionary(s => s.MalzemeId, s => s.Miktar);

            foreach (var satir in tarif.Malzemeler.ToList())
            {
                if (yeniMiktarlar.Remove(satir.MalzemeId, out var miktar))
                    satir.Miktar = miktar;
                else
                    tarif.Malzemeler.Remove(satir);
            }
            foreach (var (malzemeId, miktar) in yeniMiktarlar)
                tarif.Malzemeler.Add(new TarifMalzeme { MalzemeId = malzemeId, Miktar = miktar });

            await vb.KaydetAsync();
        });

    public Task SilAsync(int id) =>
        CalistirAsync(async vb =>
        {
            var tarif = await vb.Tarifler.GetirAsync(id)
                ?? throw new KayitBulunamadiException("Tarif", id);

            vb.Tarifler.Sil(tarif);
            await vb.KaydetAsync();
        });

    /// <summary>Tarifi pişirmek için stokta yetmeyen malzemeler. Boş liste: tarif pişirilebilir.</summary>
    public Task<List<EksikMalzeme>> EksikleriGetirAsync(int tarifId) =>
        CalistirAsync(async vb =>
        {
            var tarif = await vb.Tarifler.GetirAsync(tarifId)
                ?? throw new KayitBulunamadiException("Tarif", tarifId);

            var dusumler = await DusumleriHazirlaAsync(vb, tarif);
            return dusumler.Select(d => d.Eksik).OfType<EksikMalzeme>().ToList();
        });

    /// <summary>
    /// Tarifi pişirir: her malzeme stoktan FEFO kuralıyla (önce SKT'si en yakın parti) düşülür
    /// ve tüketim hareketi kaydedilir. Malzemelerden biri bile yetmezse tüm eksiklerle birlikte
    /// <see cref="YetersizStokException"/> fırlatılır ve hiçbir şey düşülmez (transaction geri alınır).
    /// </summary>
    public Task TarifiPisirAsync(int tarifId) =>
        CalistirAsync(async vb =>
        {
            var tarif = await vb.Tarifler.GetirAsync(tarifId)
                ?? throw new KayitBulunamadiException("Tarif", tarifId);

            if (tarif.Malzemeler.Count == 0)
                throw new DogrulamaException("Malzemeler", $"'{tarif.Ad}' tarifinde hiç malzeme yok.");

            await vb.IslemIcindeCalistirAsync(async () =>
            {
                var dusumler = await DusumleriHazirlaAsync(vb, tarif);

                var eksikler = dusumler.Select(d => d.Eksik).OfType<EksikMalzeme>().ToList();
                if (eksikler.Count > 0)
                    throw new YetersizStokException(eksikler);

                foreach (var dusum in dusumler)
                {
                    dusum.Uygula();
                    await vb.StokHareketleri.EkleAsync(new StokHareketi
                    {
                        MalzemeId = dusum.Malzeme.Id,
                        Tur = HareketTuru.Tuketim,
                        Miktar = dusum.GerekenMiktar,
                        Aciklama = $"Tarif: {tarif.Ad}"
                    });
                }

                await vb.KaydetAsync();
            });
        });

    private static async Task<List<StokDusumu>> DusumleriHazirlaAsync(IVeriBirimi vb, Tarif tarif)
    {
        var dusumler = new List<StokDusumu>();
        foreach (var satir in tarif.Malzemeler)
            dusumler.Add(await StokDusumu.HazirlaAsync(vb, satir.Malzeme, satir.Miktar, Bugun));
        return dusumler;
    }

    private static async Task MalzemeListesiGecerliOlmaliAsync(IVeriBirimi vb, ICollection<TarifMalzeme> satirlar)
    {
        if (satirlar.Count == 0)
            throw new DogrulamaException("Malzemeler", "Tarife en az bir malzeme eklenmelidir.");

        if (satirlar.GroupBy(s => s.MalzemeId).Any(g => g.Count() > 1))
            throw new DogrulamaException("Malzemeler", "Aynı malzeme tarife birden fazla kez eklenemez.");

        var idler = satirlar.Select(s => s.MalzemeId).ToList();
        var bulunanlar = await vb.Malzemeler.BulAsync(m => idler.Contains(m.Id));
        if (bulunanlar.Count != idler.Count)
            throw new DogrulamaException("Malzemeler", "Tarifteki malzemelerden biri bulunamadı. Listeyi yenileyip tekrar deneyin.");
    }
}
