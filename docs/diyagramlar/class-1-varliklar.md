# Sınıf diyagramı 1/3: Varlıklar (Entities)

Kaynak: `src/AkilliKiler.Entities`. Oklar: `<|--` kalıtım, `*--` bileşim (sahiplik), `-->` ilişki, `..>` bağımlılık.
Diğer bölümler: [2/3 Veri erişim](class-2-veri-erisim.md), [3/3 İş katmanı](class-3-is-katmani.md).

![Sınıf diyagramı 1/3](class-1-varliklar.png)

```mermaid
classDiagram
direction TB

class BaseEntity {
  <<abstract>>
  +int Id
  +DateTime OlusturmaTarihi
}
class Malzeme {
  <<abstract>>
  +string Ad
  +int KategoriId
  +Birim Birim
  +decimal MinStok
  +DurumHesapla(partiler)* StokDurumu
  #ToplamMiktar(partiler)$ decimal
}
class BozulabilirMalzeme {
  +int YaklasmaGunSayisi = 3$
  +DurumHesapla(partiler) StokDurumu
}
class KuruGida {
  +DurumHesapla(partiler) StokDurumu
}
class Kategori {
  +string Ad
}
class StokPartisi {
  +int MalzemeId
  +decimal Miktar
  +DateTime EklenmeTarihi
  +DateOnly? SonKullanmaTarihi
}
class StokHareketi {
  +int MalzemeId
  +HareketTuru Tur
  +decimal Miktar
  +DateTime Tarih
  +string? Aciklama
}
class Tarif {
  +string Ad
  +string? Aciklama
  +int HazirlamaSuresiDk
  +int Porsiyon
  +TarifKaynagi Kaynak
}
class TarifMalzeme {
  +int TarifId
  +int MalzemeId
  +decimal Miktar
}
class AlisverisKalemi {
  +int MalzemeId
  +decimal Miktar
  +bool AlindiMi
}
class EksikMalzeme {
  <<record>>
  +decimal EksikMiktar
}
class Dogrula {
  <<static, internal>>
  +BosOlamaz() string
  +Pozitif() T
  +NegatifOlamaz() T
  +Utc() DateTime
}
class StokDurumu {
  <<enumeration>>
  Taze
  Yaklasiyor
  Bozuk
  Yeterli
  Azaliyor
  Bitti
}
class HareketTuru {
  <<enumeration>>
  Giris
  Tuketim
  Atik
}
class TarifKaynagi {
  <<enumeration>>
  Kullanici
  YapayZeka
}
class Birim {
  <<enumeration>>
  Adet
  Gram
  Kilogram
  Mililitre
  Litre
  Paket
}

BaseEntity <|-- Malzeme
BaseEntity <|-- Kategori
BaseEntity <|-- StokPartisi
BaseEntity <|-- StokHareketi
BaseEntity <|-- Tarif
BaseEntity <|-- AlisverisKalemi
Malzeme <|-- BozulabilirMalzeme
Malzeme <|-- KuruGida

Kategori "1" *-- "0..*" Malzeme : içerir
Malzeme "1" *-- "0..*" StokPartisi : Partiler
Malzeme "1" *-- "0..*" StokHareketi : Hareketler
Tarif "1" *-- "0..*" TarifMalzeme : Malzemeler
TarifMalzeme "0..*" --> "1" Malzeme
AlisverisKalemi "0..*" --> "1" Malzeme

Malzeme ..> StokDurumu
Malzeme ..> Birim
StokHareketi ..> HareketTuru
Tarif ..> TarifKaynagi
Malzeme ..> Dogrula : özellik doğrulama
Tarif ..> Dogrula
StokPartisi ..> Dogrula

class KilerException {
  <<abstract>>
  +string Baslik*
}
class DogrulamaException {
  +string AlanAdi
}
class KayitBulunamadiException
class VeritabaniException
class YapayZekaException
class YapilandirmaException
class YetersizStokException {
  +IReadOnlyList~EksikMalzeme~ Eksikler
}
KilerException <|-- DogrulamaException
KilerException <|-- KayitBulunamadiException
KilerException <|-- VeritabaniException
KilerException <|-- YapayZekaException
KilerException <|-- YapilandirmaException
KilerException <|-- YetersizStokException
YetersizStokException o-- EksikMalzeme
Dogrula ..> DogrulamaException : fırlatır
```
