# Pac-Man: Agave Games Case Study

[English](README.md) | **Türkçe**

Emir Mut tarafından, Agave Games'in teslim ettiği projenin üzerine Unity ile geliştirilmiş, Pac-Man benzeri bir oyun.

Çalışma iki branch'e ayrılmıştır:

| Branch | İçeriği |
|---|---|
| [`main`](../../tree/main) | **Case study.** Case study dokümanında istenen her şey ve yalnızca birkaç küçük ekleme. Gereklilikleri kontrol etmek için buradan başlayabilirsiniz. |
| [`extras`](../../tree/extras) | **Case study ve ek özellikler.** Oyunu oynaması daha keyifli hale getirmek için eklenen bölümler, coin'ler, kazanma koşulu, menüler, müzikler, efektler ve daha fazlası. |

İki branch, istenen çalışma tek başına okunup değerlendirilebilsin diye ayrı tutulmuştur. `extras`, `main` üzerinden başlatılmış ve özellikleri pull request'ler ile adım adım eklenmiştir.

**İçindekiler**

- [İndirme ve oynama](#indirme-ve-oynama)
- [Projeyi çalıştırma](#projeyi-çalıştırma)
- [Kontroller](#kontroller)
- [`main` branch'i](#main-branchi)
- [`extras` branch'i](#extras-branchi)
- [Kısaca farklar](#kısaca-farklar)
- [Testler](#testler)

<a id="indirme-ve-oynama"></a>

## İndirme ve oynama

Her iki sürüm de 64 bit Windows'ta, Unity olmadan oynanmaya hazırdır:

| Sürüm | İndirme | Başlatma |
|---|---|---|
| `main` | [EmirMut-Pacman-Main.zip](../../releases/download/v1.0/EmirMut-Pacman-Main.zip) (51 MB) | `AgaveGamesPacman.exe` |
| `extras` | [EmirMut-Pacman-Extras.zip](../../releases/download/v1.0/EmirMut-Pacman-Extras.zip) (66 MB) | `AgaveGamesPacmanExtras.exe` |

1. Zip dosyasının tamamını çıkarın. Oyun, yanındaki dosyalar olmadan çalışmaz.
2. `.exe` dosyasını açın. Oyun imzalı olmadığı için Windows bir uyarı gösterebilir; **Ek bilgi**, ardından **Yine de çalıştır** seçeneğine basın.
3. Oyunu kapatmak için `main` sürümünde Alt+F4'e basın, `extras` sürümünde ana menüdeki Quit butonunu kullanın.

## Projeyi çalıştırma

1. Projeyi klonlamadan önce [Git LFS](https://git-lfs.com) kurun. Görseller, sesler ve kütüphaneler onunla saklanır; kurulu değilse bu dosyalar eksik gelir.
2. Repository'yi klonlayın ve `main` ya da `extras` branch'ine geçin.
3. Projeyi Unity **6000.3.29f1** ile açın.
4. `main` branch'inde `Assets/Scenes/GameplayScene` sahnesini açıp Play'e basın. `extras` branch'inde herhangi bir sahnede Play'e basabilirsiniz: oyun her zaman ana menüden başlar.

Oyunun tüm kodları ve asset'leri `Assets/CMP/` klasöründedir. Oyunda URP, yeni Input System, uGUI ve TextMeshPro kullanılır. DOTween projeye dahildir ve `extras` branch'inde kullanılır.

## Kontroller

| Girdi | İşlev |
|---|---|
| Ekrandaki yön butonları | Pacman'i hareket ettirir |
| WASD veya ok tuşları | Aynı işlev, bilgisayarda test etmek için |

Dönüş tuşuna erken basılabilir. Basılan yön, Pacman o yöne dönebileceği bir hücreye gelene kadar hatırlanır.

---

## `main` branch'i

![main branch'inde oyun ve oyun sonu ekranı](Docs/Images/main.png)

### Gereklilikler

Case study dokümanındaki her gereklilik ve kodda karşılandığı yer:

| Gereklilik | Nasıl çalışıyor | Kod |
|---|---|---|
| Pacman, `GridData` içinde belirtilen başlangıç hücresinde başlar | `Pacman` hücresine yerleştirilir | `Pacman` |
| Pacman, Google'ın Pac-Man oyunundaki gibi hareket eder | Bir duvar durdurana kadar ilerler, erken basılan dönüşleri hatırlar ve her an geri dönebilir | `Pacman` |
| Pacman duvarlara, hayaletlerin evine ve kapıya giremez | Yalnızca `Empty`, `Pacman` ve `JoinGameCell` hücrelerine girebilir | `Extensions.GetIsMovable` |
| Hayaletler `AiSpawnZone` hücrelerinde başlar | Üç hayaletin her biri kendi başlangıç hücresini alır | `GameManager` |
| **InHouse:** bulundukları alanda yukarı aşağı hareket ederler | Her hayaletin ilk state'idir | `InHouseState` |
| **JoiningGame:** kapıdan geçerek `JoinGameCell` hücresine giderler | `AiGate` hücresinden geçebilen tek state'tir | `JoiningGameState` |
| Hayaletlerin hepsi oyuna aynı anda katılmaz | 3, 6 ve 9 saniye sonra evden çıkmaya başlarlar | `GameSettings.AiJoinDelays` |
| Oyuna katılan hayaletler bir daha eve dönemez | Kapı, oyuna katıldıktan sonra girebilecekleri hücreler arasında değildir | `GhostState.MazeCells` |
| **Scatter:** her köşede rastgele bir yön seçerler | Açık yönlerden biri rastgele seçilir | `ScatterState` |
| Tek yol olmadıkça geldikleri yöne dönmezler | Geldikleri yön, yalnızca başka açık yön yoksa kullanılır | `ScatterState` |
| **Chase:** bir hayalet yakındaki Pacman'i görünce başlar | Pacman, hayaletin hareket ettiği yönde, en fazla 5 hücre uzakta olmalı ve aralarında duvar bulunmamalıdır | `ScatterState` |
| Oyuna katılan bütün hayaletler birlikte chase moduna girer | Oyun modu ortaktır; bir hayaletin görmesi, katılan bütün hayaletleri etkiler | `GameManager.StartChase` |
| Pacman'e en kısa yoldan ulaşmaya çalışırlar | Grid üzerinde breadth-first search yapılır | `PathFinder` |
| Yalnızca köşelerde yön değiştirirler | Kovalayan hayalet, iki köşe arasında düz devam eder | `ChaseState` |
| Kaybetme: bir hayalet fazla yaklaşınca oyun durur ve "fail" animasyonu oynar | Her karede, 1 hücrelik mesafeye göre kontrol edilir | `GameManager`, `Pacman.Fail` |
| Kod basit ve anlaşılır tutulmalıdır | [Mimari](#mimari) bölümüne bakabilirsiniz | |

### Dokümanın açık bıraktığı noktalarda alınan kararlar

- **Köşe nedir?** Hayaletin sağa veya sola dönebildiği ya da önü kapalı olduğu için dönmek zorunda kaldığı hücredir.
- **Chase ne zaman biter?** Dokümanda belirtilmediği için `main` branch'inde Pacman yakalanana kadar sürer. Chase sırasında oyuna katılan bir hayalet de kovalamaya başlar.
- **Mesafeler ve süreler.** Doküman, görüş ve yakalama mesafeleri için kesin değer vermez; oyuna katılma sürelerini ise yalnızca örnek olarak verir. Bu değerlerin hepsi `GameSettings` içindedir.
- **Hız.** Pacman ve hayaletler aynı hızda, saniyede 4 hücre ilerler. Oyun fazla zor gelirse hayaletler `AiMovementDuration` ile yavaşlatılabilir.

### Küçük eklemeler

- Restart butonu olan bir **oyun sonu ekranı**. Önce fail animasyonu görülebilsin diye Pacman yakalandıktan 1 saniye sonra açılır.
- Bilgisayarda test etmek için **klavye kontrolleri**. Kodu basit tutmak için tuşlar doğrudan okunur. Kontrollerin değiştirilebilmesi veya gamepad desteği gerekseydi Input Actions daha iyi bir seçim olurdu.
- **Buton yerleşimi.** Yön butonları ekranla birlikte ölçeklenir, böylece farklı ekran oranlarında da görünür kalır. Üzerlerindeki varsayılan "Button" yazıları kaldırılmıştır.

### Mimari

| Parça | Görevi |
|---|---|
| `GameManager` | Bölümü oluşturur ve kuralları uygular: chase'in başlaması, yakalanma ve kaybetme |
| `LevelView` | Haritayı oluşturur ve kamerayı yerleştirir |
| `Pacman` | Oyuncunun hareketi ve fail animasyonu |
| `Ghost` | Hücre hücre ilerler ve sıradaki yönü o anki state'ine sorar |
| `AiStates/` | Her hayalet state'i için bir sınıf |
| `GhostBlackboard` | Bir hayaletin state'lerinin ortak ihtiyaçları: hayalet, Pacman, grid ve game manager |
| `PathFinder` | İki hücre arasındaki en kısa yolun ilk adımı |
| `InputManager` | Butonları ve tuşları yöne çevirir, son basılanı saklar |
| `GridData` | Bölüm verisi: boyutu ve her hücrenin tipi |
| `AssetDatabase` | Prefab'ları ve ayarları `Resources` klasöründen yükler |
| `GameSettings` | Oynanışı etkileyen bütün değerler |

**Hayalet state'leri.** Hayaletler bir state machine ile çalışır:

```mermaid
stateDiagram-v2
    direction LR
    [*] --> InHouse
    InHouse --> JoiningGame: bekleme süresi doldu
    JoiningGame --> Scatter: JoinGameCell hücresine ulaştı
    Scatter --> Chase: bir hayalet Pacman'i gördü
```

Her state iki soruya cevap verir: hayalet hangi hücrelere girebilir ve bulunduğu hücreden hangi yöne gitmelidir? Hareketin kendisi bütün state'lerde aynı olduğu için `Ghost` içindedir. Yeni bir davranış eklemek için yeni bir state sınıfı yazmak yeterlidir.

**Grid üzerinde hareket.** Bir hücre bir Unity birimidir ve karakterler bir hücrenin merkezinden diğerine sabit hızla ilerler. Bir karede merkez geçilirse kalan mesafe sonraki hücre için kullanılır, bu yüzden hız kare hızına bağlı değildir. Fizik veya collider gerekmez.

**Yol bulma.** Bu grid'de her adımın maliyeti aynıdır, bu yüzden breadth-first search, A*'ın getireceği ek kod olmadan da en kısa yolu bulur. Arama Pacman'den hayalete doğru yapılır. Hayalete ulaşan ilk bağlantı, atılması gereken adımdır; böylece yolun tamamını saklamaya gerek kalmaz.

**Performans.** Yol bulma ve scatter state'i koleksiyonlarını tekrar kullanır, bu yüzden yön seçmek garbage oluşturmaz. Editor'de yapılan ölçümler:

| | Önce | Sonra |
|---|---|---|
| Yol araması başına allocation | 14 | 0 |
| Scatter durumundaki 3 hayaletin bir karesi | 6,0 µs | 4,7 µs |

### Teslim edilen koddaki değişiklikler

Teslim edilen yapı korunmuş ve içi doldurulmuştur: `GameManager`, `Ghost`, `GhostState`, `GhostBlackboard`, `Pacman`, `GridData` ve `AssetDatabase`. `main` branch'inde `GridData`, editörü ve `MapTextureGenerator`, projenin bu repository'ye eklendiği haliyle aynıdır. Diğer değişiklikler:

- `GhostState.OnEnter` kaldırıldı. Yalnızca `InHouseState` için gerekliydi ve aynı işi artık onun constructor'ı yapıyor.
- `GhostState` enum'ının yerini state sınıfları aldı.
- Kullanılmayan `ToDirection` ve `GetNeighbours` yardımcı metotları kaldırıldı. `extras`, `GetNeighbours` metodunu hâlâ kullanıyor.
- Harita ve kamera kurulumu `GameManager` içinden `LevelView` içine taşındı.

---

## `extras` branch'i

![extras branch'inde ana menü, bölüm seçimi, bir bölüm, bölüm sonu ve ayarlar](Docs/Images/extras.png)

`extras`, dokümandaki kuralları korur ve etraflarına eksiksiz bir oyun kurar. İki davranış `main` branch'inden bilerek farklıdır: [Pacman'in ölümü](#efektler) ve [chase'in bitişi](#hayaletler-pacmani-kaybedebilir).

### Coin'ler ve kazanma

- Pacman'in ulaşabildiği her hücrede bir coin vardır ve hepsini yemek bölümü tamamlar. Dokümanda bir kazanma koşulu olmadığı için bu, oyuna bir hedef kazandırır.
- Skor yoktur.

### Beş bölüm

- 1. bölüm, Agave'in teslim ettiği haritadır. Diğer dördü yenidir.
- Bir bölümü tamamlamak sonrakini açar. İlerleme kaydedilir, yani oyun kapatıldığında kaybolmaz.
- Her bölümün kendi müziği ve arka plan görseli vardır. Görseller harita rahat okunsun diye karartılır ve her ekran oranında ekranı doldurur.

### Menüler ve ekranlar

- **Ana menü:** Play, Select Level, Settings ve Quit. Play, açılmış olan son bölümü başlatır.
- **Bölüm seçimi:** kilitli bölümler görünür ama açılamaz.
- **Oyun sırasında:** sol üstte Restart, Settings ve Main Menu butonları, sağ üstte bölüm numarası bulunur.
- **Bölüm sonu:** Next Level, Level Select, Return to Main Menu ve Exit Game. 5. bölümden sonra bütün bölümlerin tamamlandığı yazar.
- **Oyun sonu:** Restart, Main Menu ve Quit.
- **Geçişler:** bir bölüm açılırken ekran kararır ve yeniden aydınlanır. Bu sırada butonlar çalışmaz, böylece çift tıklama bir bölümü iki kez açamaz.

### Ayarlar ve zorluk

- Müzik ve ses efektlerinin ses düzeyleri ayrı ayrı ayarlanır.
- Zorluk yalnızca hayaletlerin hızını değiştirir ve bölümün ortasında bile hemen uygulanır:

| | Saniyede hücre |
|---|---|
| Pacman | 4,0 |
| Hayaletler, Easy | 2,9 |
| Hayaletler, Normal (varsayılan) | 3,3 |
| Hayaletler, Hard | 3,8 |

- Ayarlar açıkken oyun durur. Bu sırada klavye dikkate alınmaz, yani basılan bir tuş ayarlar kapanınca Pacman'i döndürmez.
- Ses düzeyleri ve zorluk kaydedilir.

### Sesler ve bölümün başlangıcı

- Ana menü, bölüm başlangıcı, her bölüm ve chase için müzikler; buton tıklaması, ölüm ve bölüm tamamlama için ses efektleri vardır.
- Bölüm başında "READY!" yazısı görünür ve açılış müziği bitene kadar herkes bekler. Restart bu beklemeyi atlar, böylece yeniden denemek hızlıdır.

### Hayaletler Pacman'i kaybedebilir

`main` branch'inde chase hiç bitmez. `extras` branch'inde ise **hiçbir hayalet Pacman'i kesintisiz 2 saniye boyunca görmezse** kovalamayı bırakırlar. `Scatter` state'ine dönerler ve bölümün müziği yeniden başlar.

- Pacman'i gören herhangi bir hayalet, 2 saniyeyi hepsi için baştan başlatır.
- Görme kuralı, chase'i başlatan kuralla aynıdır.
- Ayarlar ekranı açıkken süre işlemez.

Bu sayede kaçmak mümkün olur ve köşeleri iyi kullanan oyuncu ödüllendirilir. Süre, `GameSettings` içindeki `ChaseGiveUpTime` değeridir.

### Efektler

![Pacman'in parçacıklara ayrılıp kaybolması](Docs/Images/extras-vanish.png)

- **Ölüm:** Pacman tam kendi şeklindeki parçacıklara ayrılır; parçacıklar yukarı süzülüp kaybolur. Bu efekt, dokümandaki fail animasyonunun yerini alır; animasyon `main` branch'inde kullanılmaya devam eder. Efekt görülebilsin diye oyun sonu ekranı 1 yerine 1,5 saniye bekler.
- **Bölüm tamamlama:** bölüm sonu ekranının önünde konfeti yağar.

İkisi de Unity'nin Particle System'i ile yapılmıştır.

### Ek mimari

| Parça | Görevi |
|---|---|
| `Navigation` | Bütün sahne geçişleri: bölüm açma, yeniden başlatma, ana menü ve çıkış |
| `LevelProgress` | Şu anki bölüm ve hangi bölümlerin açık olduğu |
| `DifficultySetting` | Seçilen zorluk ve ona karşılık gelen hayalet hızı |
| `AudioManager` | Müzik, ses efektleri ve ses düzeyleri; sahneler arasında korunur |
| `ScreenFader` | Sahneler arasındaki kararma; sahneler arasında korunur |
| `LevelBackground` | Haritanın arkasındaki görsel |
| `MainMenu`, `LevelSelectScreen`, `SettingsScreen`, `GameHud`, `GameOverScreen`, `LevelCompletedScreen` | Her ekran için bir sınıf |

`extras` için ayrı bir performans çalışması yapılmıştır. Editor'de yapılan ölçümler:

| | Önce | Sonra | Neden |
|---|---|---|---|
| Scatter durumundaki 3 hayaletin bir karesi | 25,4 µs | 4,7 µs | Zorluk her karede kayıtlı ayarlardan okunmak yerine bellekte tutuluyor |
| Yol araması başına allocation | 14 | 0 | `main` branch'indeki gibi koleksiyonlar tekrar kullanılıyor |
| Bölüm sırasında bellekteki arka plan görselleri | 5 (19,4 MB) | 1 (14,1 MB) | Her bölüm yalnızca açıldığında yükleniyor |

---

## Kısaca farklar

| | `main` | `extras` |
|---|---|---|
| Amaç | Dokümandaki gereklilikler | Daha eksiksiz bir oyun |
| Bölüm sayısı | 1 | Sırayla açılan 5 bölüm |
| Hedef | Hayatta kalmak | Bütün coin'leri yemek |
| Chase'in bitişi | Pacman yakalanınca | Ayrıca hiçbir hayalet onu 2 saniye görmeyince |
| Ölüm | Fail animasyonu | Parçacıklara ayrılıp kaybolma |
| Hayaletlerin hızı | Pacman ile aynı | Pacman'den yavaş, zorluğa göre değişir |
| Bölümün başlangıcı | Hemen | Açılış müziğinden sonra |
| Menüler, ayarlar, ses ve kayıtlı ilerleme | Yok | Var |
| Başlangıç sahnesi | `GameplayScene` | `MainMenuScene` |

## Testler

Repository'de otomatik bir test paketi yoktur. Her iki branch de, Play Mode'da oyunu oynayan ve sonucu yukarıdaki kurallarla karşılaştıran script'lerle kontrol edilmiştir. Kontrol edilenler:

- **Hareket:** hız, erken basılan dönüşler, geri dönme ve hiçbir zaman duvara ya da eve girmeme.
- **Hayaletler:** oyuna katılma süreleri, gereksiz yere geri dönmeme, yalnızca Pacman'i gördükten sonra kovalama ve yalnızca köşelerde dönme.
- **Oyunun geri kalanı:** her iki branch'te kaybetme ve yeniden başlatma; `extras` branch'inde ayrıca beş bölümün tamamı, kayıt, menüler, zorluk, geçişler ve chase'in bitişi.

Her iki branch'in Windows build'i de alınmıştır; [İndirme ve oynama](#indirme-ve-oynama) bölümüne bakabilirsiniz.
