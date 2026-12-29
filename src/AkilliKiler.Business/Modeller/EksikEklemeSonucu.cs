namespace AkilliKiler.Business.Modeller;

/// <summary>
/// "Eksikleri listeye ekle" işleminin sonucu: kaç kalem yeni eklendi, kaçının miktarı artırıldı,
/// kaçı zaten yeterli miktarda listede olduğu için olduğu gibi bırakıldı.
/// </summary>
public record EksikEklemeSonucu(int Eklenen, int Guncellenen, int ZatenListede)
{
    /// <summary>Kullanıcıya gösterilecek özet (ör. "2 kalem eklendi, 1 kalemin miktarı güncellendi").</summary>
    public string Metin
    {
        get
        {
            var parcalar = new List<string>();
            if (Eklenen > 0) parcalar.Add($"{Eklenen} kalem eklendi");
            if (Guncellenen > 0) parcalar.Add($"{Guncellenen} kalemin miktarı güncellendi");
            if (ZatenListede > 0) parcalar.Add($"{ZatenListede} kalem zaten listede (değişmedi)");
            return string.Join(", ", parcalar);
        }
    }
}
