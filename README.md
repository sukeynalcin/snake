# Game Design Document (GDD): ChronoSnake

> **Tür:** 2D Grid Tabanlı Arcade / Strateji
>
> **Platform:** PC (Klavye & Fare — New Input System)
>
> **Motor:** Unity (C#, 2D, `Unity.InputSystem`, Unity 2023+ uyumlu `FindAnyObjectByType` desteği)
>
> **Geliştirme Kapsamı:** Tek Kişilik — Oynanabilir Sürüm

---

## 1. High Concept

**ChronoSnake**, klasik 2D yılan oyununu **Zaman Pusulası** (son ~3 saniyeyi geri sarma), **Ters Yem / Portal** (yılanı baştan kuyruğa ters çevirme), **süreli bonus yemler**, oyun öncesi **Çamur Editörü** (Undo / Redo destekli) ve canlı **sıralama algoritması karşılaştırmasıyla** birleştiren 2D ızgara (*grid*) tabanlı arcade-strateji oyunudur.

Arka plandaki tüm veri yapıları ve sıralama algoritmaları, hazır C# koleksiyonları (`List<T>`, `Stack<T>`, `Queue<T>`, `Dictionary<,>` vb.), `LINQ` ve hazır sıralama API'leri (`Array.Sort`, `List.Sort`, `OrderBy`) kullanılmadan **`ChronoSnake.VeriYapilari`** isim alanında (**`ChronoSnake.Collections`** assembly'si, `noEngineReferences: true`) saf C# olarak sıfırdan yazılmıştır.

---

## 2. Core Loops (Temel Oyun Döngüsü)

### Anlık Döngü (Micro Loop)

1. **Gözlemle:** Varsayılan `20 × 15` ızgarada sabit normal yemleri, süresi bitişe `2 sn` kala yanıp sönen bonus yemleri (Altın, Hız, Ters/Portal), harita sınırlarını ve oyun öncesi yerleştirilen çamur karelerini takip et.
2. **Yönlen & Tepki Ver:** Yılanı 4 yönde hareket ettir. Çamur kareleri hareket süresini yavaşlatır (`camurMaliyeti = 2.5`); **Hız Yemi** `5 sn` boyunca `2x` hız ve `2x` puan verir; **Ters Yem (Portal)** yılanı `O(n)` ile baştan kuyruğa ters çevirir.
3. **Tehlikeden Kurtul (`Zaman Pusulası`):** Varsayılan olarak duvar veya kendi gövdesiyle `3` karelik tehlike mesafesine girildiğinde `[R]` göstergesi aktifleşir; `R` tuşuna basılarak sabit fizik adımlarında kaydedilen son `~3` saniye animasyonlu olarak geri sarılır (`1` hak).
4. **Skor Kazan:** Normal (`10`), Ters (`20`), Hız (`30`) ve Altın (`50`) yem puanlarını topla (hız efekti aktifken puanlar ikiye katlanır) ve mevcut yüksek skoru geçmeye çalış.

### Genel Döngü (Macro Loop)

1. **Hazırlık Aşaması (Çamur Editörü):** Oyun başlamadan önce (`Space` basılana kadar yılan bekler) fareyle haritaya en fazla `4` çamur karesi ekle veya kaldır; `Ctrl + Z` / `Ctrl + Y` ile düzenlemeleri geri veya ileri al.
2. **Oyun Süreci:** `Space` ile oyunu başlat; çamurdan, duvarlardan ve kendi gövdesinden kaçınarak bonus yemlerle en yüksek skora ulaş.
3. **Oyun Sonu & Analiz:** Oyun bittiğinde `PlayerPrefs` ile kaydedilen skor otomatik olarak **En İyi Skorlar** tablosuna eklenir (`Tab` ile açılıp kapanır). İstenirse `K` tuşuyla **Insertion Sort**, **Merge Sort** ve **Quick Sort** algoritmaları aynı rastgele veri kümesi üzerinde karşılaştırılır; `Space` ile yeni deneme başlatılır.

---

## 3. MVP (Kontroller ve Temel Mekanikler)

### Kontroller

| Tuş / Girdi | İşlev |
| :--- | :--- |
| `W / A / S / D` veya Yön Tuşları | Yılanı 4 yönde hareket ettirme (`180°` ani ters dönüş engelli) |
| `Space` | Hazırlık aşamasında oyunu başlatma; oyun bitince sahneyi yeniden başlatma |
| `Sol Fare Tıkı` *(Hazırlık aşaması)* | Izgarada boş kareye çamur ekleme veya mevcut çamuru kaldırma (en fazla `4` çamur; duvar ve yılan karesi hariç) |
| `Ctrl + Z` / `Ctrl + Y` *(macOS: `Cmd`)* | Çamur editöründe düzenlemeleri Geri Al (Undo) ve İleri Al (Redo) |
| `R` | Zaman Pusulası ile son `~3` saniyeyi geri sarma (varsayılan: `1` hak, tehlike mesafesinde aktif) |
| `Tab` | En İyi Skorlar tablosunu açma / kapatma |
| `K` | 3 sıralama algoritması karşılaştırma testini (`2000` veri) açma / kapatma |
| `1 / 2 / 3` *(Panel açıkken)* | Aktif sıralama algoritmasını seçme (`1`: Insertion, `2`: Merge, `3`: Quick; ölçüm Konsola yazılır) |

### Temel Mekanikler ve Veri Yapısı Eşleştirmesi

Tüm veri yapıları ve sıralama algoritmaları Unity bağımlılığı olmadan `ChronoSnake.Collections` assembly'sinde yer alır; `BannedApiTests` ile yasaklı API kullanımları otomatik olarak denetlenir.

| Mekanik | Veri Yapısı / Sınıf | Oyun İçi Davranış ve Karmaşıklık |
| :--- | :--- | :--- |
| **Dinamik Yılan Gövdesi** | `YilanGovdeZinciri<T>` *(Çift Yönlü Bağlı Liste + Freelist)* | `BasaEkle`, `SonaEkle`, `KuyruktanSil`: $O(1)$. Normal hareket kuyruktan çıkarıp başa ekler; **Ters Yem** ile `TersCevir()` ($O(n)$) çalışır. Çıkan düğümler dahili *freelist* havuzunda yeniden kullanılır. |
| **Parça Havuzu (Object Pool)** | `ArrayStack<T>` *(Sabit Kapasiteli Yığın)* | `YilanHareketi` içinde `basHavuzu`, `govdeHavuzu`, `koseHavuzu` ve `kuyrukHavuzu` olarak kullanılır (`Ekle`, `Cikar`: $O(1)$). Ön ısıtmayla (`16` gövde, `8` köşe) `Instantiate`/`Destroy` maliyeti azaltılır. |
| **Sıradaki Bonus Yem Kuyruğu** | `YemKuyrugu<T>` *(Dairesel Kuyruk / Ring Queue)* | `YemYoneticisi` içinde bonus yem yuvası (`bonusYuvaSayisi = 1`) için ağırlıklı rastgele seçilen yemleri (`40` Altın, `30` Ters, `30` Hız) sıraya alır (`Ekle`, `Cikar`: $O(1)$). |
| **Süreli Özel Yemler** | `SureliYemYigini<T>` *(İkili Min-Heap)* | Altın ve Hız yemlerinin (`7 sn`) bitiş zamanını takip eder (`EnKucugeBak`: $O(1)$, `Ekle` / `EnKucuguCikar`: $O(\log n)$). Süresi dolmadan yenen yemler `YemId` eşleşmesiyle *lazy deletion* olarak atlanır. |
| **Zamanı Geri Sarma** | `ZamanTamponu<T>` *(Dairesel Tampon / Ring Buffer)* | `FixedUpdate` içinde `ZamanKaydi` struct'ı ve önceden ayrılmış tek boyutlu `kareHavuzu` dizisine kayıt alır (`SonaEkle`, `SondanCikar`: $O(1)$). `R` ile `0.45 sn` süren animasyonlu geri sarma yapar. |
| **Çamur Editörü (Undo / Redo)** | `KomutGecmisi` *(Çift `ArrayStack`)* + `CamurDegistirKomutu` | `IEditorCommand` tabanlı Geri Al / İleri Al yöneticisi (varsayılan kapasite: `200`). `GeriAl`, `IleriAl`: $O(1)$ · `Uygula`: $O(\text{IleriAlSayisi})$ · `Temizle`: $O(\text{GeriAl} + \text{IleriAl})$. |
| **Skor Tablosu & Kıyaslama** | `SkorSiralamalari` *(Insertion / Merge / Quick Sort)* | En fazla `50` skoru (ekranda ilk `10`) azalan puan sırasına dizer. `MergeSort` yeniden kullanılabilir tamponla ($O(n)$ ek bellek), `QuickSort` medyan-üç pivot + Hoare bölme + küçük yarımda özyinelemeyle çalışır. |

### Teknik Mimari ve Test Doğrulaması

- **Assembly Ayrımı (`.asmdef`):** `ChronoSnake.Collections` (saf C# veri yapıları) → `ChronoSnake.Game` (oyun scriptleri) → `Tests` (EditMode) ve `PlayModeTests` (PlayMode).
- **Zero-GC Yaklaşımı:** Düğüm havuzu (*freelist*), `ArrayStack` parça havuzu, önceden ayrılmış `kareHavuzu`, `bosKareler` ve `mergeTamponu` dizileri, `OrijinalRenkler` yeniden kullanımı, `static` karşılaştırıcı delegate'i, `Awake`'te önbelleklenen `kareDegistirCallback`, `SetActive` tabanlı çamur görselleri ve önbellekli HUD/panel metinleri.
- **Otomatik Testler:**
  - **EditMode (87/87 geçti):** `BannedApiTests` + 7 özel veri yapısının birim testleri.
  - **PlayMode (5/5 geçti):** Izgara/çamur dönüşümleri, havuzdan başlatma ve hareket sırasında yeni parça üretmeme, duvara çarpma, tehlike mesafesinde geri sarma hazırlığı ve Min-Heap süreli yem yenileme testleri.

---

## 4. Win / Lose Conditions (Kazanma ve Kaybetme Koşulları)

- **Kazanma / Hedef Döngüsü (Sonsuz Arcade):** Sabit bir bölüm sonu ekranı yoktur; temel hedef hayatta kalarak **`ChronoSnake_HighScore`** rekorunu kırmak (`YENİ REKOR!`) ve **En İyi Skorlar** tablosunda (`50` kayıt kapasitesi) üst sıralara yükselmektir.
- **Kaybetme Koşulu (Lose):**
  - Yılanın başının harita sınırlarına veya `Duvar` karesine çarpması,
  - Yılanın başının kendi gövdesine çarpması *(varsayılan `kuyrukUcuOldursun = false` olduğu için kuyruğun terk edeceği kareye girmek serbesttir; ancak uzama adımında kuyruk karesi dolu sayılıp oyun biter)*.
  - Oyuncu çarpışmadan önce tehlike mesafesinde `R` tuşunu kullanarak tek seferlik **Zaman Pusulası** hakkıyla geri sarabilir; çarpışma gerçekleştiğinde oyun doğrudan biter.

---

## 5. Visual and Auditory Style (Görsel ve İşitsel Stil)

### Görsel Stil

- Prefab ve sprite tabanlı **2D ızgara** görünümü (`basPrefab`, `govdePrefab`, `kosePrefab`, `kuyrukPrefab`, yem prefabları ve isteğe bağlı çamur/duvar sprite'ları).
- Prefab veya sprite atanmadığında kod içi yedek renkler ve durum efektleri devreye girer:
  - **Yılan (yedek renkler):** Baş parlak yeşil, gövde orta yeşil, kuyruk koyu yeşil.
  - **Durum Efektleri:** **Hız** aktifken açık camgöbeği/buz mavisi, **Zaman Pusulası (`R`)** sırasında altın sarısı, **Çamur** üzerinde açık kahverengi ton + hafif sallanma/nabız animasyonu, **Ters Yem (Portal)** yendiğinde `0.25 sn` ölçek nabzı, **Ölüm** anında kırmızı.
  - **Yemler:** Varsayılan `2` sabit normal yem + `1` bonus yem yuvası (Altın, Hız, Ters/Portal); süreli yemler bitişe `2 sn` kala şeffaflık değişimiyle yanıp sönerek uyarır.
  - **Çamur ve Çerçeve:** Çamur kareleri özel sprite veya yarı saydam koyu kahverengi dolgu; oyun alanı çerçevesi özel duvar sprite'ı veya antik altın tonlu kenarlık.
  - **Arayüz (`OnGUI`):** Sol üstte koyu yarı saydam HUD (`Score`, `High Score`, hız `2x` süresi ve `[R] Geri Sar` göstergesi), hazırlık aşamasında alt ortada çamur/Undo/Redo bilgi şeridi, sağ üstte `Tab`/`K` ile açılan Skor ve Sıralama Testi panelleri ile tam ekran **OYUN BİTTİ** katmanı.

### İşitsel Stil

- Mevcut oyun scriptlerinde ses çalma/tetikleme entegrasyonu bu sürümde yer almamaktadır.

---

## 6. Out of Scope (Kapsam Dışı Olanlar)

Odak noktasını saf C# veri yapıları, bellek yönetimi ve otomatik testlerde tutmak için aşağıdaki özellikler bu sürümde kapsam dışı bırakılmıştır:

- **İlk taslaktan çıkarılan mekanikler:** En kısa yol / oto-pilot (`BFS` / `Dijkstra`, `H` tuşu — `YolBulma.cs` temizlendi), gövdeyi ortadan bölme (`SplitAfter`), duvar çizme editörü, `UIScreenStack` / `ESC` duraklatma menüsü, VHS geri sarma filtresi, oyun içi bildirim kuyruğu ve anlık yem geçmişi sıralaması.
- **Genel kapsam dışı kalemler:** 3D grafik ve Unity 3D fizik motoru (`Rigidbody`), çok oyunculu / çevrimiçi liderlik tablosu, hikâye modu ve ara sahneler, mobil dokunmatik / gamepad desteği, ses entegrasyonu, ağır shader / iskelet animasyonları ve mağaza / ekonomi sistemleri.
