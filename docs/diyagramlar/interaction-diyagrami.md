# Etkileşim (communication) diyagramı: stok ekleme

Kaynak: `KilerPaneli` → `StokIslemFormu` → `StokServisi.StokEkleAsync` → `VeriBirimi` / repository'ler → `KilerDbContext` → PostgreSQL.
Nesneler katmanlara göre gruplanmıştır; oklar üzerindeki numaralar mesajların sırasını gösterir (communication diagram tarzı).

![Etkileşim diyagramı](interaction-diyagrami.png)

```mermaid
flowchart TB
  K(["Kullanıcı"])

  subgraph UI["UI katmanı (AkilliKiler.UI)"]
    P["KilerPaneli"]
    F["StokIslemFormu"]
  end

  subgraph BL["Business katmanı"]
    SS["StokServisi"]
    ST["ServisTabani"]
  end

  subgraph DAL["DataAccess katmanı"]
    FB["VeriBirimiFabrikasi"]
    VB["VeriBirimi"]
    MR["MalzemeRepository"]
    PR["StokPartisiRepository"]
    HR["Repository&lt;StokHareketi&gt;"]
    DB["KilerDbContext"]
  end

  PG[("PostgreSQL 16<br/>akillikiler-db")]

  K -- "1: sağ tık → Stok ekle" --> P
  P -- "2: new StokIslemFormu(malzeme, Ekle, kaydet)" --> F
  K -- "3: miktar, SKT, açıklama → Tamam" --> F
  F -- "4: kaydet(miktar, skt, açıklama)" --> P
  P -- "5: Servisler.Stok.StokEkleAsync(...)" --> SS
  SS -- "6: PozitifOlmali, SKT geçmiş mi?" --> SS
  SS -- "7: CalistirAsync(işlem)" --> ST
  ST -- "8: Olustur()" --> FB
  FB -- "9: new VeriBirimi(new KilerDbContext)" --> VB
  SS -- "10: Malzemeler.GetirAsync(id)" --> MR
  MR -- "11: SELECT Malzemeler" --> DB
  SS -- "12: StokPartileri.EkleAsync(parti)" --> PR
  SS -- "13: StokHareketleri.EkleAsync(Giriş)" --> HR
  SS -- "14: KaydetAsync()" --> VB
  VB -- "15: SaveChangesAsync()" --> DB
  DB -- "16: INSERT StokPartileri, INSERT StokHareketleri" --> PG
  PG -. "17: tamam" .-> DB
  SS -. "18: StokPartisi döner" .-> P
  P -. "19: form kapanır, liste yenilenir" .-> K

  PR --- DB
  HR --- DB
```

**Hata durumu:** `DogrulamaException` (negatif miktar, geçmiş SKT, bozulabilirde SKT yok), `KayitBulunamadiException` ve
`VeritabaniException` form içinde Türkçe mesajla gösterilir; pencere açık kalır (`DialogTabani`).
