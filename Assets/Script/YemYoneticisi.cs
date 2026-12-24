using UnityEngine;
using ChronoSnake.Izgara;
using ChronoSnake.VeriYapilari;

namespace ChronoSnake.Oyun
{
    public enum YemTipi
    {
        Normal,
        TersYem,
        AltinYem
    }

    // Haritada duran bir yemin tum bilgileri
    public struct AktifYem
    {
        public int Id;              // Her yemin kendi kimlik numarasi
        public bool VarMi;          // Bu yuvada su an yem var mi?
        public Vector2Int Kare;     // Hangi karede duruyor?
        public YemTipi Tip;         // Normal mi, Altin mi, Ters mi?
        public GameObject Obje;     // Sahnedeki gorseli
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

        [Header("Yem Prefablari")]
        public GameObject normalYemPrefab;
        public GameObject tersYemPrefab;
        public GameObject altinYemPrefab;

        [Header("Yem Boyutlari (1 = tam 1 izgara karesi)")]
        public float normalYemBoyutu = 0.85f;
        public float altinYemBoyutu = 0.85f;
        public float tersYemBoyutu = 0.85f;

        [Header("Ayarlar")]
        public int ayniAndaYemSayisi = 2;
        public int kuyrukBoyutu = 3;
        public float altinYemSuresi = 7f;
        public int sortingOrder = 2;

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

            if (ayniAndaYemSayisi < 1) ayniAndaYemSayisi = 1;

            yemYuvalari = new AktifYem[ayniAndaYemSayisi];
            yemKuyrugu = new YemKuyrugu<YemTipi>(8);
            sureliYigin = new SureliYemYigini<SureliKayit>(8);

            KuyruguDoldur();
        }

        private void Update()
        {
            SuresiBitenleriKontrolEt();
        }

        // =====================================================================
        // 1. DISARIDAN CAGRILAN ANA FONKSIYONLAR (YilanHareketi bunlari cagirir)
        // =====================================================================

        // Yilanin basi bu kareye girdiginde orada yem var mi?
        public bool YemVarMi(Vector2Int kare)
        {
            for (int i = 0; i < yemYuvalari.Length; i++)
            {
                if (yemYuvalari[i].VarMi && yemYuvalari[i].Kare == kare)
                {
                    yenenYuva = i;                      // Hangi yuvadaki yem yendi, not al
                    SonYenenTip = yemYuvalari[i].Tip;   // Hangi tip yem yendi, not al
                    return true;
                }
            }
            return false;
        }

        // Yenen yemi siler ve bos kalan tum yuvalara yeni yem koyar
        public void YeniYemOlustur(bool[,] doluMatris)
        {
            if (IzgaraYoneticisi.Ornek == null) return;

            yilanMatrisi = doluMatris;

            // 1) Az once yenen yemi temizle
            if (yenenYuva != -1)
            {
                YuvayiTemizle(yenenYuva);
                yenenYuva = -1;
            }

            // 2) Bos olan her yuvaya (ornek: yuva 0 ve yuva 1) yeni yem koy
            for (int i = 0; i < yemYuvalari.Length; i++)
            {
                if (!yemYuvalari[i].VarMi)
                    YuvayaYeniYemKoy(i);
            }
        }

        // =====================================================================
        // 2. MIN-HEAP (SURELI YEM TAKIBI)
        // =====================================================================

        private void SuresiBitenleriKontrolEt()
        {
            // Sadece en tepedeki (suresi en erken bitecek) yeme bak -> O(1)
            while (!sureliYigin.BosMu && sureliYigin.EnKucugeBak().Oncelik <= Time.time)
            {
                // Suresi dolani yigindan cikar -> O(log n)
                YiginElemani<SureliKayit> biten = sureliYigin.EnKucuguCikar();
                int yuva = biten.Veri.Yuva;

                // Eger oyuncu bu yemi daha once yemediyse (hala ayni Id duruyorsa) sil ve yenisini koy
                if (yemYuvalari[yuva].VarMi && yemYuvalari[yuva].Id == biten.Veri.YemId)
                {
                    YuvayiTemizle(yuva);
                    YuvayaYeniYemKoy(yuva);
                }
            }
        }

        // =====================================================================
        // 3. YEM KOYMA VE SILME ISLEMLERI
        // =====================================================================

        private void YuvayaYeniYemKoy(int yuva)
        {
            // 1) Haritada bos bir kare bul
            if (!RastgeleBosKareBul(out Vector2Int secilenKare))
                return;

            // 2) Kuyruktan siradaki yem tipini cek -> O(1)
            KuyruguDoldur();
            YemTipi tip = yemKuyrugu.Cikar();
            KuyruguDoldur();

            // 3) Sahneye gorselini koy (kendi boyut ayarina gore olcekler)
            GameObject obje = GorselOlustur(tip, secilenKare, yuva);
            int yeniId = sayacId++;

            // 4) Yuvaya kaydet
            yemYuvalari[yuva] = new AktifYem
            {
                Id = yeniId,
                VarMi = true,
                Kare = secilenKare,
                Tip = tip,
                Obje = obje
            };

            // 5) Altin yem ise bitis zamanini Min-Heap'e ekle -> O(log n)
            if (tip == YemTipi.AltinYem)
            {
                float bitisZamani = Time.time + altinYemSuresi;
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
        }

        // =====================================================================
        // 4. KUCUK YARDIMCI FONKSIYONLAR
        // =====================================================================

        private void KuyruguDoldur()
        {
            while (yemKuyrugu.Sayi < kuyrukBoyutu)
            {
                int zar = Random.Range(0, 100);

                // Prefablari bagliysa %20 Ters, %30 Altin, %50 Normal yem siraya girer
                if (tersYemPrefab != null && zar < 20)
                    yemKuyrugu.Ekle(YemTipi.TersYem);
                else if (altinYemPrefab != null && zar >= 20 && zar < 50)
                    yemKuyrugu.Ekle(YemTipi.AltinYem);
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

            int bosSayisi = 0;

            for (int x = 0; x < genislik; x++)
            {
                for (int y = 0; y < yukseklik; y++)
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

        private GameObject GorselOlustur(YemTipi tip, Vector2Int kare, int yuva)
        {
            GameObject prefab = PrefabGetir(tip);
            if (prefab == null) return null;

            Vector3 konum = IzgaraYoneticisi.Ornek.KareyiDunyaKonumunaCevir(kare.x, kare.y);
            GameObject obje = Instantiate(prefab, konum, Quaternion.identity, transform);
            obje.name = "Yem_" + tip + "_" + yuva;

            // Bu yem tipine ozel boyut oranini alip izgara karesine gore olcekle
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

            foreach (var sr in obje.GetComponentsInChildren<SpriteRenderer>(true))
                sr.sortingOrder = sortingOrder;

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

        private GameObject PrefabGetir(YemTipi tip)
        {
            if (tip == YemTipi.TersYem && tersYemPrefab != null) return tersYemPrefab;
            if (tip == YemTipi.AltinYem && altinYemPrefab != null) return altinYemPrefab;
            return normalYemPrefab;
        }

        private float BoyutOraniGetir(YemTipi tip)
        {
            if (tip == YemTipi.TersYem) return tersYemBoyutu;
            if (tip == YemTipi.AltinYem) return altinYemBoyutu;
            return normalYemBoyutu;
        }
    }
}