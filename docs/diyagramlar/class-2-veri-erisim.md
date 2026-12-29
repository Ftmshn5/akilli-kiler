# Sınıf diyagramı 2/3: Veri erişim (DataAccess)

Kaynak: `src/AkilliKiler.DataAccess`. Varlıklar bu diyagramda yalnızca `BaseEntity` kutusuyla gösterilir (bkz. [1/3 Varlıklar](class-1-varliklar.md)).
Repository'ler ve `VeriBirimi` (Unit of Work) üzerinden iş katmanı veritabanına ulaşır; arayüz katmanı bu katmanı doğrudan kullanmaz.

![Sınıf diyagramı 2/3](class-2-veri-erisim.png)

```mermaid
classDiagram
direction TB

class BaseEntity {
  <<abstract>>
  Varlıklar (1/3)
}
class IRepository~T~ {
  <<interface>>
  +GetirAsync(id) Task~T~
  +TumunuGetirAsync() Task~List~
  +BulAsync(kosul) Task~List~
  +VarMiAsync(kosul) Task~bool~
  +EkleAsync(varlik) Task
  +Sil(varlik)
}
class Repository~T~ {
  #KilerDbContext Context
  #DbSet~T~ Set
  #IQueryable~T~ Sorgu
}
class IMalzemeRepository {
  <<interface>>
  +TarifteKullaniliyorMuAsync()
}
class IStokPartisiRepository {
  <<interface>>
  +KullanilabilirPartileriGetirAsync()
  +MalzemeninPartileriniGetirAsync()
  +KullanilabilirMiktarlariGetirAsync()
  +SktGecmisMiktarlariGetirAsync()
}
class ITarifRepository {
  <<interface>>
}
class IAlisverisRepository {
  <<interface>>
}
class MalzemeRepository
class StokPartisiRepository
class TarifRepository
class AlisverisRepository

class IVeriBirimi {
  <<interface>>
  +Kategoriler
  +Malzemeler
  +StokPartileri
  +StokHareketleri
  +Tarifler
  +AlisverisKalemleri
  +KaydetAsync() Task
  +IslemIcindeCalistirAsync(islem) Task
}
class VeriBirimi
class IVeriBirimiFabrikasi {
  <<interface>>
  +Olustur() IVeriBirimi
}
class VeriBirimiFabrikasi
class KilerDbContext {
  +DbSet~Kategori~ Kategoriler
  +DbSet~Malzeme~ Malzemeler
  +DbSet~StokPartisi~ StokPartileri
  +DbSet~StokHareketi~ StokHareketleri
  +DbSet~Tarif~ Tarifler
  +DbSet~TarifMalzeme~ TarifMalzemeleri
  +DbSet~AlisverisKalemi~ AlisverisKalemleri
}
class DbContext {
  <<EF Core>>
}

IRepository~T~ <|.. Repository~T~
IRepository~T~ <|-- IMalzemeRepository
IRepository~T~ <|-- IStokPartisiRepository
IRepository~T~ <|-- ITarifRepository
IRepository~T~ <|-- IAlisverisRepository
Repository~T~ <|-- MalzemeRepository
Repository~T~ <|-- StokPartisiRepository
Repository~T~ <|-- TarifRepository
Repository~T~ <|-- AlisverisRepository
IMalzemeRepository <|.. MalzemeRepository
IStokPartisiRepository <|.. StokPartisiRepository
ITarifRepository <|.. TarifRepository
IAlisverisRepository <|.. AlisverisRepository

IVeriBirimi <|.. VeriBirimi
IVeriBirimiFabrikasi <|.. VeriBirimiFabrikasi
DbContext <|-- KilerDbContext

IVeriBirimi o-- IRepository~T~ : 6 repository
VeriBirimi --> KilerDbContext
VeriBirimiFabrikasi ..> VeriBirimi : üretir
Repository~T~ --> KilerDbContext
Repository~T~ ..> BaseEntity : T türü kısıtı
KilerDbContext ..> BaseEntity : tablolar
```
