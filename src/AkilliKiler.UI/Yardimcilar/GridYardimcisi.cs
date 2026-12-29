using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace AkilliKiler.UI.Yardimcilar;

internal static class GridYardimcisi
{
    /// <summary>
    /// Koşula uyan ilk satıra (ya da karta) odaklanır; ör. listeyi yeniledikten sonra seçimi korumak için.
    /// </summary>
    public static void Odaklan<T>(ColumnView gorunum, Func<T, bool> kosul)
    {
        for (var satir = 0; satir < gorunum.DataRowCount; satir++)
        {
            if (gorunum.GetRow(satir) is T kayit && kosul(kayit))
            {
                gorunum.FocusedRowHandle = satir;
                if (gorunum is GridView tablo)
                    tablo.MakeRowVisible(satir);
                return;
            }
        }
    }
}
