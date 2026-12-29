# Sıra (sequence) diyagramı: "Ne pişirsem?"

Kaynak: `TarifOneriFormu`, `OneriServisi.OnerileriAlAsync`, `TarifOneriServisiTabani`, `OllamaTarifServisi`, `TarifDogrulayici`.
Not: yanıt akışlı gelir; yazımı biten her tarif doğrulanıp hemen listeye eklenir. Tarif miktarları makul değilse
(`TarifDogrulayici`, porsiyon başına birim üst sınırı) tarif listeye alınmaz.

![Sıra diyagramı](sequence-diyagrami.png)

```mermaid
sequenceDiagram
  autonumber
  actor K as Kullanıcı
  participant F as TarifOneriFormu
  participant S as OneriServisi
  participant DA as IVeriBirimi (DataAccess)
  participant Y as OllamaTarifServisi
  participant API as Ollama API<br/>(localhost:11434)
  participant D as TarifDogrulayici

  K->>F: "Öneri al" (tarif sayısı, isteğe bağlı tercih)
  F->>F: Bekleme göstergesi, düğme "Vazgeç" olur
  F->>S: OnerileriAlAsync(sayı, istek, ilerleme, iptal)
  S->>S: Sağlayıcı hazır mı? Sayı/istek doğrulama
  S->>DA: Malzemeler + kullanılabilir miktarlar + SKT'si geçmiş miktarlar
  DA-->>S: Kiler verisi (SKT bilgisiyle)
  alt Kilerde kullanılabilir malzeme yok
    S-->>F: DogrulamaException
    F-->>K: Türkçe uyarı mesajı
  else Kiler dolu
    S->>Y: OnerileriAlAsync(OneriIstegi, ilerleme)
    Y->>Y: Talimat + kiler JSON'u + SKT'si yaklaşanlar + JSON şeması hazırlanır
    Y->>API: POST /api/chat (stream, format = JSON şeması)
    loop Yanıt parçaları
      API-->>Y: {"message":{"content":"…"}}
      Y->>S: ilerleme.Report(karakter sayısı, biten tarif)
      S->>D: Dogrula(tarif)
      D-->>S: null (makul) / hata metni (reddet)
      S-->>F: Makul tarif hemen listeye eklenir
    end
    API-->>Y: done = true
    Y-->>S: HamTarifOnerisi listesi
    S->>D: Dogrula(tarif) (henüz gösterilmemişler için)
    D-->>S: sonuç
    S->>S: Kilerde olmayan malzemeleri ayıkla, aynı adlıları tek göster
    alt Kullanılabilir tarif yok
      S-->>F: YapayZekaException (ör. miktarlar makul değil)
    else Tarifler var
      S-->>F: List<TarifOnerisi>
      F-->>K: Öneriler, malzemelerin stok durumu ve numaralı adımlar
    end
  end
  opt Bağlantı hatası, zaman aşımı veya bozuk yanıt
    Y-->>F: YapayZekaException (Türkçe mesaj, uygulama çökmez)
  end
  K->>F: "Tariflerime kaydet" / "Eksikleri ekle"
```
