# Use case (kullanım durumu) diyagramı

Mermaid'de resmî UML use case şablonu olmadığı için aktörler ve kullanım durumları `flowchart` ile çizilmiştir.
Düz ok: aktörün başlattığı işlev; kesikli ok: `«include»` (her zaman çalışır) ya da `«extend»` (isteğe bağlı) ilişkisi.

![Use case diyagramı](use-case-diyagrami.png)

```mermaid
flowchart LR
  K(["Kullanıcı"])
  O(["Ollama<br/>(dış aktör, yerel YZ servisi)"])
  C(["Claude API<br/>(isteğe bağlı dış aktör)"])

  subgraph S["Akıllı Kiler ve Tarif Yönetim Sistemi"]
    direction TB
    subgraph G1["Kiler"]
      UC1(["Malzeme ekle / düzenle / sil"])
      UC1b(["Kategori yönet"])
      UC2(["Stok ekle"])
      UC3(["Stok tüket"])
      UC4(["Bozulan partiyi atığa ayır"])
      UC4b(["Partileri ve SKT'leri görüntüle"])
    end
    subgraph G2["Tarifler"]
      UC5(["Tarif ekle / düzenle / sil"])
      UC6(["Tarifi pişir"])
      UC6a(["Stok yeterliliğini kontrol et<br/>(FEFO)"])
    end
    subgraph G3["Yapay zeka"]
      UC7(["YZ tarif önerisi al<br/>(Ne pişirsem?)"])
      UC7a(["Öneriyi doğrula<br/>(TarifDogrulayici)"])
      UC7b(["Öneriyi tariflerime kaydet"])
      UC7c(["Sağlayıcı seç"])
    end
    subgraph G4["Alışveriş"]
      UC8(["Alışveriş listesini yönet"])
      UC8a(["Eksik malzemeleri listeye ekle"])
    end
    subgraph G5["Raporlar"]
      UC9(["PDF rapor al<br/>(kiler durumu / alışveriş listesi / tarif kartı)"])
    end
  end

  K --- UC1 & UC1b & UC2 & UC3 & UC4 & UC4b
  K --- UC5 & UC6 & UC7 & UC7b & UC7c & UC8 & UC9

  UC6 -.->|include| UC6a
  UC7 -.->|include| UC7a
  UC7b -.->|extend| UC7
  UC8a -.->|extend| UC6
  UC8a -.->|extend| UC7
  UC8a -.-> UC8
  UC4 -.->|include| UC4b

  UC7 --- O
  UC7 -. "Claude seçiliyse" .- C
```
