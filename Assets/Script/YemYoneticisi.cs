using UnityEngine;
using ChronoSnake.Izgara;
using ChronoSnake.VeriYapilari;

namespace ChronoSnake.Oyun
{
    public enum YemTipi
    {
        Normal,
        TersYem,
        AltinYem,
        HizYem
    }

    // Haritada duran bir yemin tum bilgileri
    public struct AktifYem
    {
        public int Id;                   // Her yemin kendi kimlik numarasi
        public bool VarMi;               // Bu yuvada su an yem var mi?
        public Vector2Int Kare;          // Hangi karede duruyor?
        public YemTipi Tip;              // Normal, Ters, Altin veya Hiz
        public GameObject Obje;          // Sahnedeki gorseli
        public SpriteRenderer[] Sprites; // Yanip sonme uyarisi icin referanslar
        public float BitisZamani;        // 0 ise suresiz; > 0 ise kaybolacagi Time.time degeri
    }

    // Min-Heap'e koyacagimiz kucuk not: "Hangi yuvadaki hangi yem?"
    public struct SureliKayit
    {
        public int Yuva;
        public int YemId;
    }

    public class YemYoneticisi : MonoBehaviour
    {
        public static YemYoneticisi Ornek { get; private set; }

        // YilanHareketi az once yenilen yemin tipini buradan okuyacak
        public YemTipi SonYenenTip { get; private set; }

        [Header("1. Yem Prefablari")]
        public GameObject normalYemPrefab;
        public GameObject tersYemPrefab;
        public GameObject altinYemPrefab;
        public GameObject hizYemPrefab;

        [Header("2. Yem Boyutlari (1 = tam 1 izgara karesi)")]
        public float normalYemBoyutu = 0.85f;
        public float altinYemBoyutu = 0.85f;
        public float tersYemBoyutu = 0.85f;
        public float hizYemBoyutu = 0.85f;

        [Header("3. Yuva ve Sinir Ayarlari")]
        public bool normalYemHepOlsun = true; // Acikken sabitNormalYemSayisi kadar yuva hep kirmizi kalp olur
        public int sabitNormalYemSayisi = 2;  // Sabit kirmizi kalp sayisi
        public int bonusYuvaSayisi = 1;       // En az kac bonus yuva (Altin/Portal/Hiz) acik tutulsun
        public int ayniAndaYemSayisi = 3;     // Toplam aktif yem sayisi (dusuk kalirsa Awake otomatik yukseltir)
        public int kenarBoslugu = 1;          // 1 = en dis 1 karelik cerceve seridinde yem cikmaz
        public int kuyrukBoyutu = 3;
        public int sortingOrder = 2;

        [Header("4. Sureli Yem Ayarlari (0 = suresiz)")]
        public float altinYemSuresi = 7f;
        public float hizYemSuresi = 7f;
        public float tersYemSuresi = 0f;
        public float bitmedenUyariSuresi = 2f; // Son kac saniyede yanip sonsun

        [Header("5. Bonus Yem Cikma Agirliklari")]
        public int altinYemAgirligi = 40;
        public int tersYemAgirligi = 30;
        public int hizYemAgirligi = 30;
        public int normalYemAgirligi = 50;    // Sadece normalYemHepOlsun kapaliyken kullanilir

        // --- KENDI VERI YAPILARIMIZ ---
        private YemKuyrugu<YemTipi> yemKuyrugu;           // Siradaki yemler (Ring Queue)
        private SureliYemYigini<SureliKayit> sureliYigin; // Suresi bitenler (Min-Heap)

        // --- SAHNE TAKIBI ---
        private AktifYem[] yemYuvalari;   // Haritadaki aktif yem yuvalari
        private Vector2Int[] bosKareler;  // Bos kareleri toplamak icin duz dizi
        private bool[,] yilanMatrisi;     // Yilanin oldugu kareler (true = dolu)
        private int yenenYuva = -1;       // Az once yenilen yemin yuvasi
        private int sayacId = 1;          // Her yeni yeme artan numara verir

        private void Awake()
        {
            if (Ornek != null && Ornek != this)
            {
                Destroy(gameObject);
                return;
            }
            Ornek = this;

            if (sabitNormalYemSayisi < 0) sabitNormalYemSayisi = 0;
            if (bonusYuvaSayisi < 0) bonusYuvaSayisi = 0;
            if (kuyrukBoyutu < 1) kuyrukBoyutu = 1;
            if (kenarBoslugu < 0) kenarBoslugu = 0;

            // Inspector'da eski deger (orn. 2) kalmissa bonus yemlerin kaybolmamasi icin otomatik duzelt
            int minimumYuva = normalYemHepOlsun
                ? Mathf.Max(1, sabitNormalYemSayisi + bonusYuvaSayisi)
                : 1;

            if (ayniAndaYemSayisi < minimumYuva)
            {
                ayniAndaYemSayisi = minimumYuva;
                Debug.Log("YemYoneticisi: Bonus yemlere yer acmak icin ayniAndaYemSayisi otomatik olarak " + ayniAndaYemSayisi + " yapildi.");
            }

            yemYuvalari = new AktifYem[ayniAndaYemSayisi];
            yemKuyrugu = new YemKuyrugu<YemTipi>(Mathf.Max(8, kuyrukBoyutu + 2));
            sureliYigin = new SureliYemYigini<SureliKayit>(Mathf.Max(64, ayniAndaYemSayisi * 16));

            KuyruguDoldur();
        }

        private void Update()
        {
            SuresiBitenleriKontrolEt();
            SureliYemleriYanipSondur();
        }

        // =====================================================================
        // 1. DISARIDAN CAGRILAN ANA FONKSIYONLAR (YilanHareketi bunlari cagirir)
        // =====================================================================

        public bool YemVarMi(Vector2Int kare)
        {
            if (yemYuvalari == null) return false;

            for (int i = 0; i < yemYuvalari.Length; i++)
            {
                if (yemYuvalari[i].VarMi && yemYuvalari[i].Kare == kare)
                {
                    yenenYuva = i;
                    SonYenenTip = yemYuvalari[i].Tip;
                    return true;
                }
            }
            return false;
        }

        public void YeniYemOlustur(bool[,] doluMatris)
        {
            if (IzgaraYoneticisi.Ornek == null || yemYuvalari == null) return;

            yilanMatrisi = doluMatris;

            if (yenenYuva != -1 && yenenYuva < yemYuvalari.Length)
            {
                YuvayiTemizle(yenenYuva);
                yenenYuva = -1;
            }

            for (int i = 0; i < yemYuvalari.Length; i++)
            {
                if (!yemYuvalari[i].VarMi)
                    YuvayaYeniYemKoy(i);
            }
        }

        // =====================================================================
        // 2. MIN-HEAP (SURELI YEM TAKIBI) VE UYARI EFEKTI
        // =====================================================================

        private void SuresiBitenleriKontrolEt()
        {
            if (sureliYigin == null || yemYuvalari == null) return;

            while (!sureliYigin.BosMu && sureliYigin.EnKucugeBak().Oncelik <= Time.time)
            {
                YiginElemani<SureliKayit> biten = sureliYigin.EnKucuguCikar();
                int yuva = biten.Veri.Yuva;

                if (yuva >= 0 && yuva < yemYuvalari.Length &&
                    yemYuvalari[yuva].VarMi && yemYuvalari[yuva].Id == biten.Veri.YemId)
                {
                    YuvayiTemizle(yuva);
                    YuvayaYeniYemKoy(yuva);
                }
            }
        }

        private void SureliYemleriYanipSondur()
        {
            if (bitmedenUyariSuresi <= 0f || yemYuvalari == null) return;

            for (int i = 0; i < yemYuvalari.Length; i++)
            {
                if (!yemYuvalari[i].VarMi || yemYuvalari[i].BitisZamani <= 0f) continue;
                SpriteRenderer[] sprites = yemYuvalari[i].Sprites;
                if (sprites == null) continue;

                float kalan = yemYuvalari[i].BitisZamani - Time.time;
                if (kalan <= bitmedenUyariSuresi)
                {
                    float hiz = kalan < 0.75f ? 22f : 12f;
                    float alfa = Mathf.Lerp(0.3f, 1f, 0.5f + 0.5f * Mathf.Sin(Time.time * hiz));
                    for (int s = 0; s < sprites.Length; s++)
                    {
                        if (sprites[s] == null) continue;
                        Color c = sprites[s].color;
                        c.a = alfa;
                        sprites[s].color = c;
                    }
                }
            }
        }

        // =====================================================================
        // 3. YEM KOYMA VE SILME ISLEMLERI
        // =====================================================================

        private void YuvayaYeniYemKoy(int yuva)
        {
            if (!RastgeleBosKareBul(out Vector2Int secilenKare))
                return;

            YemTipi tip;
            if (normalYemHepOlsun && yuva < sabitNormalYemSayisi)
            {
                tip = YemTipi.Normal;
            }
            else
            {
                KuyruguDoldur();
                tip = yemKuyrugu.Cikar();
                KuyruguDoldur();
            }

            GameObject obje = GorselOlustur(tip, secilenKare, yuva, out SpriteRenderer[] sprites);
            int yeniId = sayacId++;

            float sure = SureGetir(tip);
            float bitisZamani = sure > 0f ? Time.time + sure : 0f;

            yemYuvalari[yuva] = new AktifYem
            {
                Id = yeniId,
                VarMi = true,
                Kare = secilenKare,
                Tip = tip,
                Obje = obje,
                Sprites = sprites,
                BitisZamani = bitisZamani
            };

            if (bitisZamani > 0f)
            {
                SureliKayit kayit = new SureliKayit { Yuva = yuva, YemId = yeniId };
                sureliYigin.Ekle(kayit, bitisZamani);
            }
        }

        private void YuvayiTemizle(int yuva)
        {
            if (yemYuvalari[yuva].Obje != null)
                Destroy(yemYuvalari[yuva].Obje);

            yemYuvalari[yuva].VarMi = false;
            yemYuvalari[yuva].Obje = null;
            yemYuvalari[yuva].Sprites = null;
            yemYuvalari[yuva].BitisZamani = 0f;
        }

        // =====================================================================
        // 4. YARDIMCI FONKSIYONLAR
        // =====================================================================

        private void KuyruguDoldur()
        {
            while (yemKuyrugu.Sayi < kuyrukBoyutu)
            {
                int altin = altinYemPrefab != null ? Mathf.Max(0, altinYemAgirligi) : 0;
                int ters = tersYemPrefab != null ? Mathf.Max(0, tersYemAgirligi) : 0;
                int hiz = hizYemPrefab != null ? Mathf.Max(0, hizYemAgirligi) : 0;
                int normal = (normalYemHepOlsun && sabitNormalYemSayisi > 0)
                    ? 0
                    : Mathf.Max(0, normalYemAgirligi);

                int toplam = altin + ters + hiz + normal;
                if (toplam == 0)
                {
                    yemKuyrugu.Ekle(YemTipi.Normal);
                    continue;
                }

                int zar = Random.Range(0, toplam);
                if (zar < altin)
                    yemKuyrugu.Ekle(YemTipi.AltinYem);
                else if (zar < altin + ters)
                    yemKuyrugu.Ekle(YemTipi.TersYem);
                else if (zar < altin + ters + hiz)
                    yemKuyrugu.Ekle(YemTipi.HizYem);
                else
                    yemKuyrugu.Ekle(YemTipi.Normal);
            }
        }

        private bool RastgeleBosKareBul(out Vector2Int bulunanKare)
        {
            int genislik = IzgaraYoneticisi.Ornek.genislik;
            int yukseklik = IzgaraYoneticisi.Ornek.yukseklik;

            if (bosKareler == null || bosKareler.Length != genislik * yukseklik)
                bosKareler = new Vector2Int[genislik * yukseklik];

            int minX = kenarBoslugu;
            int maxX = genislik - kenarBoslugu;
            int minY = kenarBoslugu;
            int maxY = yukseklik - kenarBoslugu;

            if (minX >= maxX || minY >= maxY)
            {
                minX = 0;
                maxX = genislik;
                minY = 0;
                maxY = yukseklik;
            }

            int bosSayisi = 0;

            for (int x = minX; x < maxX; x++)
            {
                for (int y = minY; y < maxY; y++)
                {
                    if (IzgaraYoneticisi.Ornek.KareyiGetir(x, y) == KareTipi.Duvar) continue;
                    if (yilanMatrisi != null && yilanMatrisi[x, y]) continue;

                    Vector2Int kare = new Vector2Int(x, y);
                    if (KaredeBaskaYemVarMi(kare)) continue;

                    bosKareler[bosSayisi] = kare;
                    bosSayisi++;
                }
            }

            if (bosSayisi == 0)
            {
                bulunanKare = Vector2Int.zero;
                return false;
            }

            bulunanKare = bosKareler[Random.Range(0, bosSayisi)];
            return true;
        }

        private GameObject GorselOlustur(YemTipi tip, Vector2Int kare, int yuva, out SpriteRenderer[] sprites)
        {
            sprites = null;
            GameObject prefab = PrefabGetir(tip);
            if (prefab == null) return null;

            Vector3 konum = IzgaraYoneticisi.Ornek.KareyiDunyaKonumunaCevir(kare.x, kare.y);
            GameObject obje = Instantiate(prefab, konum, Quaternion.identity, transform);
            obje.name = "Yem_" + tip + "_" + yuva;

            float boyutOrani = BoyutOraniGetir(tip);
            SpriteRenderer ilkSr = obje.GetComponentInChildren<SpriteRenderer>(true);
            if (ilkSr != null && ilkSr.sprite != null)
            {
                float hedefBoyut = IzgaraYoneticisi.Ornek.kareBoyutu * boyutOrani;
                float enBuyukKenar = Mathf.Max(ilkSr.bounds.size.x, ilkSr.bounds.size.y);

                if (enBuyukKenar > 0.0001f)
                {
                    float carpan = hedefBoyut / enBuyukKenar;
                    Vector3 mevcut = obje.transform.localScale;
                    obje.transform.localScale = new Vector3(mevcut.x * carpan, mevcut.y * carpan, mevcut.z);
                }
            }

            sprites = obje.GetComponentsInChildren<SpriteRenderer>(true);
            for (int i = 0; i < sprites.Length; i++)
                sprites[i].sortingOrder = sortingOrder;

            return obje;
        }

        private bool KaredeBaskaYemVarMi(Vector2Int kare)
        {
            for (int i = 0; i < yemYuvalari.Length; i++)
            {
                if (yemYuvalari[i].VarMi && yemYuvalari[i].Kare == kare)
                    return true;
            }
            return false;
        }

        private float SureGetir(YemTipi tip)
        {
            if (tip == YemTipi.AltinYem) return Mathf.Max(0f, altinYemSuresi);
            if (tip == YemTipi.HizYem) return Mathf.Max(0f, hizYemSuresi);
            if (tip == YemTipi.TersYem) return Mathf.Max(0f, tersYemSuresi);
            return 0f;
        }

        private GameObject PrefabGetir(YemTipi tip)
        {
            if (tip == YemTipi.TersYem && tersYemPrefab != null) return tersYemPrefab;
            if (tip == YemTipi.AltinYem && altinYemPrefab != null) return altinYemPrefab;
            if (tip == YemTipi.HizYem && hizYemPrefab != null) return hizYemPrefab;
            return normalYemPrefab;
        }

        private float BoyutOraniGetir(YemTipi tip)
        {
            if (tip == YemTipi.TersYem) return tersYemBoyutu;
            if (tip == YemTipi.AltinYem) return altinYemBoyutu;
            if (tip == YemTipi.HizYem) return hizYemBoyutu;
            return normalYemBoyutu;
        }
    }
}