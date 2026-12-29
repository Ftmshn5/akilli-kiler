# Sınıf diyagramı 3/3: İş katmanı (Business)

Kaynak: `src/AkilliKiler.Business`. Veri erişim ve varlık sınıfları bu diyagramda yalnızca başvuru kutusu olarak yer alır
(bkz. [1/3](class-1-varliklar.md), [2/3](class-2-veri-erisim.md)).

![Sınıf diyagramı 3/3](class-3-is-katmani.png)

```mermaid
classDiagram
direction TB

class IVeriBirimiFabrikasi {
  <<interface>>
  DataAccess (2/3)
}
class IVeriBirimi {
  <<interface>>
  DataAccess (2/3)
}
class YetersizStokException {
  Entities (1/3)
}
class YapayZekaException {
  Entities (1/3)
}
class DogrulamaException {
  Entities (1/3)
}
class Tarif {
  Entities (1/3)
}

class ServisTabani {
  <<abstract>>
  #CalistirAsync(islem) Task~T~
  #Bugun$ DateOnly
  #PozitifOlmali(miktar)$
}
class KategoriServisi
class MalzemeServisi
class StokServisi {
  +StokEkleAsync() Task~StokPartisi~
  +TuketAsync() Task
  +AtigaAyirAsync() Task
}
class TarifServisi {
  +TarifiPisirAsync(tarifId) Task
  +EksikleriGetirAsync() Task
  +OzetleriGetirAsync() Task
}
class AlisverisServisi {
  +EksikleriEkleAsync() Task~EksikEklemeSonucu~
}
class OneriServisi {
  +int EnFazlaDeneme = 3$
  +OnerileriAlAsync() Task~List~TarifOnerisi~~
  +SaglayiciSec(saglayici)
}
class KilerServisleri {
  +Olustur()$ KilerServisleri
}
class EksikEklemeSonucu {
  <<record>>
  +int Eklenen
  +int Guncellenen
  +int ZatenListede
}
class StokDusumu {
  <<internal>>
  +HazirlaAsync()$ Task~StokDusumu~
  +Uygula()
  +EksikMalzeme? Eksik
}
class TarifDogrulayici {
  <<static>>
  +Dogrula(tarif)$ string?
  +PorsiyonBasinaUstSinir(birim)$ decimal
}

class ITarifOneriServisi {
  <<interface>>
  +OnerileriAlAsync(istek, ilerleme) Task
  +OnIsitAsync(istek) Task
}
class TarifOneriServisiTabani {
  <<abstract>>
  #JsonYanitAlAsync()* Task~string~
  -SistemTalimati
  -YanitSemasi
}
class OllamaTarifServisi {
  <<sealed>>
}
class ClaudeTarifServisi {
  <<sealed>>
}
class YapayZekaSaglayici {
  <<enumeration>>
  Ollama
  Claude
}
class OneriIstegi {
  <<record>>
}
class HamTarifOnerisi {
  <<record>>
}

ServisTabani <|-- KategoriServisi
ServisTabani <|-- MalzemeServisi
ServisTabani <|-- StokServisi
ServisTabani <|-- TarifServisi
ServisTabani <|-- AlisverisServisi
ServisTabani <|-- OneriServisi
ServisTabani --> IVeriBirimiFabrikasi

KilerServisleri *-- KategoriServisi
KilerServisleri *-- MalzemeServisi
KilerServisleri *-- StokServisi
KilerServisleri *-- TarifServisi
KilerServisleri *-- AlisverisServisi
KilerServisleri *-- OneriServisi

StokServisi ..> StokDusumu
TarifServisi ..> StokDusumu
StokDusumu ..> IVeriBirimi
TarifServisi ..> YetersizStokException : fırlatır
StokServisi ..> YetersizStokException : fırlatır
StokServisi ..> DogrulamaException
AlisverisServisi ..> EksikEklemeSonucu

OneriServisi o-- ITarifOneriServisi
OneriServisi ..> TarifDogrulayici
TarifDogrulayici ..> Tarif
ITarifOneriServisi <|.. TarifOneriServisiTabani
TarifOneriServisiTabani <|-- OllamaTarifServisi
TarifOneriServisiTabani <|-- ClaudeTarifServisi
ITarifOneriServisi ..> OneriIstegi
ITarifOneriServisi ..> HamTarifOnerisi
ITarifOneriServisi ..> YapayZekaSaglayici
TarifOneriServisiTabani ..> YapayZekaException : fırlatır
```
