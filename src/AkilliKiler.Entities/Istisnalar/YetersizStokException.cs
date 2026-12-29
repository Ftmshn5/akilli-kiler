namespace AkilliKiler.Entities.Istisnalar;

/// <summary>
/// Bir işlem için stokta yeterli malzeme olmadığında fırlatılır.
/// Yetmeyen tüm malzemeler <see cref="Eksikler"/> listesinde bulunur.
/// </summary>
public class YetersizStokException : KilerException
{
    public IReadOnlyList<EksikMalzeme> Eksikler { get; }

    public YetersizStokException(IReadOnlyList<EksikMalzeme> eksikler)
        : base(MesajOlustur(eksikler))
    {
        Eksikler = eksikler;
    }

    public YetersizStokException(EksikMalzeme eksik)
        : this(new[] { eksik })
    {
    }

    private static string MesajOlustur(IReadOnlyList<EksikMalzeme> eksikler) =>
        "Stok yetersiz:\n" + string.Join("\n", eksikler.Select(e => $"• {e}"));

    public override string Baslik => "Stok yetersiz";
}
