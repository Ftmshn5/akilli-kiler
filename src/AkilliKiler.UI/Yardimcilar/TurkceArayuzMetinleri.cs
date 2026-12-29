using DevExpress.XtraEditors.Controls;

namespace AkilliKiler.UI.Yardimcilar;

/// <summary>
/// DevExpress bileşenlerinin uygulamada görünen İngilizce metinlerini Türkçeye çevirir
/// (mesaj kutusu düğmeleri, tarih seçici).
/// </summary>
internal class TurkceArayuzMetinleri : Localizer
{
    public override string GetLocalizedString(StringId id) => id switch
    {
        StringId.XtraMessageBoxOkButtonText => "Tamam",
        StringId.XtraMessageBoxCancelButtonText => "Vazgeç",
        StringId.XtraMessageBoxYesButtonText => "Evet",
        StringId.XtraMessageBoxNoButtonText => "Hayır",
        StringId.DateEditToday => "Bugün",
        StringId.DateEditClear => "Temizle",
        _ => base.GetLocalizedString(id)
    };
}
