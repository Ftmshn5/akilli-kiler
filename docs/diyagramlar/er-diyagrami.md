# Varlık-ilişki (ER) diyagramı

Kaynak: `KilerDbContext`, `src/AkilliKiler.DataAccess/Yapilandirmalar/*`, migration `20261022155755_IlkOlusturma` ve çalışan PostgreSQL şeması.
Tüm `Id` sütunları `integer`, identity; `OlusturmaTarihi` `timestamp with time zone` (UTC).

![ER diyagramı](er-diyagrami.png)

```mermaid
erDiagram
  Kategoriler ||--o{ Malzemeler : "içerir (Restrict)"
  Malzemeler ||--o{ StokPartileri : "partileri (Cascade)"
  Malzemeler ||--o{ StokHareketleri : "hareketleri (Cascade)"
  Malzemeler ||--o{ TarifMalzemeleri : "tarifte kullanılır (Restrict)"
  Tarifler ||--|{ TarifMalzemeleri : "malzemeleri (Cascade)"
  Malzemeler ||--o{ AlisverisKalemleri : "alınacak (Cascade)"

  Kategoriler {
    int Id PK
    varchar50 Ad UK "NOT NULL"
    timestamptz OlusturmaTarihi
  }
  Malzemeler {
    int Id PK
    varchar100 Ad UK "NOT NULL"
    int KategoriId FK
    varchar20 Birim "enum: Adet Gram Kilogram Mililitre Litre Paket"
    numeric18_3 MinStok
    varchar30 Tur "TPH ayırıcı: BozulabilirMalzeme | KuruGida"
    timestamptz OlusturmaTarihi
  }
  StokPartileri {
    int Id PK
    int MalzemeId FK "IX (MalzemeId, SonKullanmaTarihi)"
    numeric18_3 Miktar
    timestamptz EklenmeTarihi
    date SonKullanmaTarihi "NULL olabilir"
    timestamptz OlusturmaTarihi
  }
  StokHareketleri {
    int Id PK
    int MalzemeId FK
    varchar20 Tur "enum: Giris Tuketim Atik"
    numeric18_3 Miktar
    timestamptz Tarih "IX"
    varchar250 Aciklama "NULL olabilir"
    timestamptz OlusturmaTarihi
  }
  Tarifler {
    int Id PK
    varchar150 Ad
    varchar4000 Aciklama "hazırlanış adımları, NULL olabilir"
    int HazirlamaSuresiDk
    int Porsiyon
    varchar20 Kaynak "enum: Kullanici YapayZeka"
    timestamptz OlusturmaTarihi
  }
  TarifMalzemeleri {
    int TarifId PK,FK
    int MalzemeId PK,FK
    numeric18_3 Miktar
  }
  AlisverisKalemleri {
    int Id PK
    int MalzemeId FK
    numeric18_3 Miktar
    bool AlindiMi
    timestamptz OlusturmaTarihi
  }
```

## İlişki türleri

| İlişki | Tür | Silme davranışı |
|---|---|---|
| Kategoriler → Malzemeler | bire-çok | Restrict (içinde malzeme olan kategori silinemez) |
| Malzemeler → StokPartileri | bire-çok | Cascade |
| Malzemeler → StokHareketleri | bire-çok | Cascade |
| Tarifler ↔ Malzemeler | çoka-çok, ara tablo `TarifMalzemeleri` (bileşik PK: TarifId + MalzemeId) | Tarif silinince satırlar silinir (Cascade); tarifte kullanılan malzeme silinemez (Restrict) |
| Malzemeler → AlisverisKalemleri | bire-çok | Cascade |

`Malzemeler` tablosu TPH (tablo başına hiyerarşi) ile tutulur: `BozulabilirMalzeme` ve `KuruGida` aynı tabloda, `Tur` sütunuyla ayrılır.
`TarifMalzemeleri` `BaseEntity`'den türemediği için `Id` ve `OlusturmaTarihi` sütunu yoktur. Ayrıca EF Core'un `__EFMigrationsHistory` tablosu vardır.
