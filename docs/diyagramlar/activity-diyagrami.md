# Aktivite diyagramı: "Tarifi pişir"

Kaynak: `TarifPaneli.BtnPisir_Click`, `TarifServisi.EksikleriGetirAsync`, `TarifServisi.TarifiPisirAsync`, `StokDusumu`,
`AlisverisServisi.EksikleriEkleAsync`, `VeriBirimi.IslemIcindeCalistirAsync`.

Akış: stok kontrolü onaydan **önce** yapılır. Eksik varsa onay sorulmadan "Stok yetersiz" uyarısı çıkar ve
"Eksikleri alışveriş listesine ekle" seçeneği sunulur. Stok yeterliyse onay alınır ve pişirme tek transaction içinde yapılır;
yarış durumunda (kontrol ile pişirme arasında stok değişirse) `YetersizStokException` fırlatılır, transaction geri alınır ve
hiçbir miktar düşülmez.

![Aktivite diyagramı](activity-diyagrami.png)

```mermaid
flowchart TD
  basla(((" "))) --> sec["Kullanıcı listeden bir tarif seçer"]
  sec --> pisir["'Tarifi pişir' düğmesine basar"]
  pisir --> eksik["TarifServisi.EksikleriGetirAsync(tarifId)<br/>stok kontrolü (onaydan ÖNCE)"]
  eksik --> eksikMi{"Eksik malzeme var mı?"}

  eksikMi -- Evet --> uyari["'Stok yetersiz' uyarısı<br/>eksik malzemeler listelenir<br/>(onay sorulmaz)"]
  uyari --> secim{"Kullanıcı seçimi"}
  secim -- Kapat --> yenileA["Liste yenilenir"]
  secim -- "Eksikleri alışveriş<br/>listesine ekle" --> ekle["AlisverisServisi.EksikleriEkleAsync<br/>yeni kalem ekle / mevcut kalemde<br/>max(mevcut, eksik) değerini koru"]
  ekle --> bildirim["Bildirim: kaç kalem eklendi,<br/>güncellendi, zaten listede"]
  bildirim --> yenileA
  yenileA --> bitisEksik(((" ")))

  eksikMi -- Hayır --> onay{"Onay penceresi:<br/>devam edilsin mi?"}
  onay -- Vazgeç --> bitisIptal(((" ")))
  onay -- Tamam --> getir["TarifServisi.TarifiPisirAsync(tarifId)<br/>tarif ve malzemeleri okunur"]
  getir --> bosMu{"Tarifte malzeme var mı?"}
  bosMu -- Hayır --> dogErr["DogrulamaException"]
  bosMu -- Evet --> tx["Transaction başlat<br/>(IslemIcindeCalistirAsync)"]

  tx --> dongu["Her tarif malzemesi için:<br/>SKT'si geçmemiş, miktarı &gt; 0 partileri<br/>FEFO sırasıyla getir<br/>(StokDusumu.HazirlaAsync)"]
  dongu --> kontrol{"Herhangi bir malzemede<br/>kullanılabilir stok &lt; gereken mi?<br/>(yarış durumu kontrolü)"}

  kontrol -- "Evet" --> exc["YetersizStokException fırlat<br/>(tüm eksikler listelenir)"]
  exc --> geri["Transaction geri alınır (Rollback)<br/>değişiklik izleyici temizlenir<br/>→ HİÇBİR ŞEY DÜŞÜLMEZ"]
  geri --> hataMsg["Kullanıcıya Türkçe 'Stok yetersiz' mesajı"]
  dogErr --> hataMsg
  hataMsg --> bitisHata(((" ")))

  kontrol -- "Hayır" --> uygula["Her malzeme için StokDusumu.Uygula():<br/>önce SKT'si en yakın partiden düş,<br/>yetmezse sıradaki partiye geç (FEFO)"]
  uygula --> hareket["Her malzeme için Tüketim hareketi kaydet<br/>(StokHareketi, açıklama: 'Tarif: …')"]
  hareket --> kaydet["KaydetAsync() → SaveChanges"]
  kaydet --> commit["Transaction onaylanır (Commit)"]
  commit --> basari["'Afiyet olsun!' bildirimi<br/>liste ve durumlar yenilenir"]
  basari --> bitis(((" ")))
```
