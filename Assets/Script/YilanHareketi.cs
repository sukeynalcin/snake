using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using ChronoSnake.Izgara;
using ChronoSnake.VeriYapilari;

namespace ChronoSnake.Oyun
{
    public enum ParcaRolu
    {
        Bas,
        Govde,
        Kose,
        Kuyruk
    }

    public class YilanParcasi
    {
        public Vector2Int Kare;
        public GameObject Obje;
        public ParcaRolu Rol;
        public GameObject KaynakPrefab;
        public Vector3 IlkPrefabOlcegi;
        public Vector3 BirimOlcek;
        public SpriteRenderer[] Sprites;
        public Color[] OrijinalRenkler;
    }

    public class YilanHareketi : MonoBehaviour
    {
        private struct ZamanKaydi
        {
            public int Slot;
            public int Uzunluk;
            public Vector2Int MevcutYon;
            public Vector2Int SiradakiYon;
            public int Skor;
            public float HizSayaci;
            public float PortalEfektSayaci;
            public float ZamanSayaci;
        }

        [Header("1. Yilan Prefablari (Inspector'dan surukle)")]
        public GameObject basPrefab;
        public GameObject govdePrefab;
        public GameObject kosePrefab;
        public GameObject kuyrukPrefab;

        [Header("2. Kodla Cagirma Yollari (Ustteki kutu bossa buradan yukler)")]
        public string basPrefabYolu = "Assets/Prefabs/YilanBas.prefab";
        public string govdePrefabYolu = "Assets/Prefabs/YilanGovde.prefab";
        public string kosePrefabYolu = "Assets/Prefabs/YilanKose.prefab";
        public string kuyrukPrefabYolu = "Assets/Prefabs/YilanKuyruk.prefab";

        [Header("3. Yedek Spritelar (Prefab kutusu bossa kullanilir)")]
        public Sprite basSprite;
        public Sprite govdeSprite;
        public Sprite koseSprite;
        public Sprite kuyrukSprite;

        [Header("4. Boyut Ayarlari (1 = bosluksuz tam 1 kare)")]
        public bool kareyeOtomatikSigdir = true;
        public float basBoyutu = 1.0f;
        public float govdeBoyutu = 1.0f;
        public float koseBoyutu = 1.0f;
        public float kuyrukBoyutu = 1.0f;
        public float kuyrukOfseti = 0.0f;

        [Header("5. Yon / Aci Duzeltmeleri")]
        public float basAciDuzeltmesi = 0f;
        public float govdeAciDuzeltmesi = 0f;
        public float koseAciDuzeltmesi = 0f;
        public float kuyrukAciDuzeltmesi = 0f;
        public int sortingOrder = 5;

        [Header("6. Hareket, Portal ve Puan Ayarlari")]
        public float adimSuresi = 0.16f;
        public int baslangicUzunlugu = 3;
        public bool tersYemUzatsin = false;
        public int cerceveKalinligi = 1;
        public bool kuyrukUcuOldursun = false;
        public bool portalEfektiAcik = true;
        public float portalEfektSuresi = 0.25f;
        public int normalYemPuani = 10;
        public int altinYemPuani = 50;
        public int tersYemPuani = 20;
        public bool hizYemUzatsin = false;
        public float hizCarpani = 2.0f;
        public float hizEfektSuresi = 5.0f;
        public int hizYemPuani = 30;
        public bool hizRengiAcik = true;

        [Header("7. Son Care Yedek Renkler (Prefab ve sprite yoksa)")]
        public Color basRengi = new Color(0.2f, 0.95f, 0.45f);
        public Color govdeRengi = new Color(0.1f, 0.7f, 0.3f);
        public Color kuyrukRengi = new Color(0.05f, 0.45f, 0.2f);

        [Header("8. Zaman Pusulasi (3 sn Geri Sarma - R)")]
        [SerializeField] private bool geriSarmaAcik = true;
        [SerializeField, Min(0)] private int geriSarmaHakki = 1;
        [SerializeField, Min(0.5f)] private float geriSarmaSuresi = 3f; // Kac saniye geri sarilacagi (Inspector'dan da guncelle)
        [SerializeField, Min(0.05f)] private float geriSarmaAnimasyonSuresi = 0.45f;
        [SerializeField] private bool sadeceTehlikedeyken = true;
        [SerializeField, Range(1, 5)] private int tehlikeMesafesi = 3;
        [SerializeField] private Color geriSarmaRengi = new Color(1f, 0.85f, 0.3f);

        [Header("9. Parca Havuzu (ArrayStack - ObjectPool)")]
        [SerializeField] private bool havuzlamaAcik = true;
        [SerializeField] private bool havuzOnIsitmaAcik = true;
        [SerializeField, Min(0)] private int onIsitmaGovde = 16;
        [SerializeField, Min(0)] private int onIsitmaKose = 8;

        [Header("10. Camur Editoru ve Yavaslama")]
        [SerializeField] private bool camurHazirliktaBekle = true;
        [SerializeField] private bool camurYavaslatmaAcik = true;
        [SerializeField] private bool camurEfektiAcik = true;
        [SerializeField] private Color camurRengi = new Color(0.76f, 0.58f, 0.42f);
        [SerializeField, Range(0f, 20f)] private float camurSallanmaAcisi = 7f;
        [SerializeField, Range(0f, 0.25f)] private float camurNabizOrani = 0.08f;

        public int Skor => skor;
        public bool OyunBittiMi => oyunBitti;
        public bool OyunBasladiMi => oyunBasladi;
        public int EnYuksekSkor => enYuksekSkor;
        public bool YeniRekorMu => yeniRekorMu;
        public float HizKalanSure => hizSayaci;

        public int KalanGeriSarmaHakki => kalanGeriSarmaHakki;
        public bool GeriSariyorMu => geriSariyor;
        public bool GeriSarmaHazirMi =>
            geriSarmaAcik && !oyunBitti && !geriSariyor && kalanGeriSarmaHakki > 0
            && zamanTamponu != null && !zamanTamponu.BosMu
            && (!sadeceTehlikedeyken || TehlikedeMi());

        public int ToplamUretilenParca => toplamUretilenParca;
        public int HavuzdanAlinanSayisi => havuzdanAlinanSayisi;
        public int HavuzdaBekleyenSayisi =>
            (basHavuzu != null ? basHavuzu.Sayi : 0) +
            (govdeHavuzu != null ? govdeHavuzu.Sayi : 0) +
            (koseHavuzu != null ? koseHavuzu.Sayi : 0) +
            (kuyrukHavuzu != null ? kuyrukHavuzu.Sayi : 0);

        // [LINKED LIST] Cift yonlu bagli liste - govde hareketi, uzama ve ters cevirme
        private readonly YilanGovdeZinciri<YilanParcasi> govde = new YilanGovdeZinciri<YilanParcasi>();

        // [RING BUFFER] Dairesel tampon - R ile 3 sn geri sarma
        private ZamanTamponu<ZamanKaydi> zamanTamponu;
        private Vector2Int[] kareHavuzu;
        private int maksGovdeUzunlugu;
        private int kalanGeriSarmaHakki;
        private bool geriSariyor;
        private int geriSarmaAdimHizi = 1;
        private ZamanKaydi sonUygulananKayit;
        private bool sonKayitVar;

        // [ARRAY STACK] ObjectPool - Instantiate/Destroy yerine parca yeniden kullanimi
        private ArrayStack<YilanParcasi> basHavuzu;
        private ArrayStack<YilanParcasi> govdeHavuzu;
        private ArrayStack<YilanParcasi> koseHavuzu;
        private ArrayStack<YilanParcasi> kuyrukHavuzu;
        private int toplamUretilenParca;
        private int havuzdanAlinanSayisi;

        private bool[,] doluMatris;
        private int genislik;
        private int yukseklik;
        private Vector2Int mevcutYon = Vector2Int.right;
        private Vector2Int siradakiYon = Vector2Int.right;
        private float zamanSayaci;
        private float hizSayaci;
        private float portalEfektSayaci;
        private int skor;
        private int enYuksekSkor;
        private bool yeniRekorMu;
        private bool oyunBitti;
        private bool oyunBasladi;
        private bool camurdaMi;
        private float camurEfektZamani;
        private Sprite varsayilanSprite;

        private const string HighScoreAnahtari = "ChronoSnake_HighScore";
        private static readonly Color HizRengi = new Color(0.55f, 0.95f, 1f);
        private static readonly Color OlumRengi = new Color(1f, 0.25f, 0.25f);

        private void Awake()
        {
            enYuksekSkor = PlayerPrefs.GetInt(HighScoreAnahtari, 0);
        }

        private void Start()
        {
            if (IzgaraYoneticisi.Ornek == null)
            {
                Debug.LogError("Sahnede IzgaraYoneticisi bulunamadi!");
                enabled = false;
                return;
            }

            PrefablariHazirla();

            genislik = IzgaraYoneticisi.Ornek.genislik;
            yukseklik = IzgaraYoneticisi.Ornek.yukseklik;
            doluMatris = new bool[genislik, yukseklik];

            ParcaHavuzunuHazirla();
            BaslangicYilaniniOlustur();
            ZamanTamponunuHazirla();
            oyunBasladi = !camurHazirliktaBekle;

            if (YemYoneticisi.Ornek != null)
                YemYoneticisi.Ornek.YeniYemOlustur(doluMatris);
        }

        [ContextMenu("Prefablari Yoldan Yukle")]
        public void PrefablariHazirla()
        {
            EksikPrefabiYukle(ref basPrefab, basPrefabYolu, "Bas");
            EksikPrefabiYukle(ref govdePrefab, govdePrefabYolu, "Govde");
            EksikPrefabiYukle(ref kosePrefab, kosePrefabYolu, "Kose");
            EksikPrefabiYukle(ref kuyrukPrefab, kuyrukPrefabYolu, "Kuyruk");
        }

        private void EksikPrefabiYukle(ref GameObject prefabAlani, string yol, string etiket)
        {
            if (prefabAlani != null || string.IsNullOrWhiteSpace(yol))
                return;

            string temizYol = yol.Trim().Replace("\\", "/");
            string resourcesYolu = ResourcesYolunaCevir(temizYol);
            if (!string.IsNullOrEmpty(resourcesYolu))
                prefabAlani = Resources.Load<GameObject>(resourcesYolu);

#if UNITY_EDITOR
            if (prefabAlani == null)
                prefabAlani = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(temizYol);
#endif

            if (prefabAlani == null && etiket != "Kose")
            {
                Debug.LogWarning(
                    etiket + " prefab kodla bulunamadi (" + temizYol + "). " +
                    "Inspector'daki kutuya surukleyebilir veya yol kutusuna gercek dosya adini yazabilirsin.");
            }
        }

        private string ResourcesYolunaCevir(string yol)
        {
            string sonuc = yol;
            int idx = sonuc.IndexOf("/Resources/", StringComparison.OrdinalIgnoreCase);

            if (idx >= 0)
                sonuc = sonuc.Substring(idx + "/Resources/".Length);
            else if (sonuc.StartsWith("Resources/", StringComparison.OrdinalIgnoreCase))
                sonuc = sonuc.Substring("Resources/".Length);

            if (sonuc.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
                sonuc = sonuc.Substring(0, sonuc.Length - ".prefab".Length);

            return sonuc;
        }

        private void FixedUpdate()
        {
            if (!geriSarmaAcik || oyunBitti || !oyunBasladi || zamanTamponu == null)
                return;

            if (geriSariyor)
            {
                GeriSarmaAdimiUygula();
                return;
            }

            if (kalanGeriSarmaHakki > 0)
                AnlikGoruntuKaydet();
        }

        private void Update()
        {
            if (oyunBitti)
            {
                if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
                    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                return;
            }

            if (!oyunBasladi)
            {
                if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
                {
                    oyunBasladi = true;
                    zamanSayaci = 0f;
                }
                return;
            }

            if (geriSariyor)
                return;

            YonGirisiniOku();
            GeriSarmaGirisiniOku();
            if (geriSariyor)
                return;

            if (portalEfektSayaci > 0f)
            {
                portalEfektSayaci = Mathf.Max(0f, portalEfektSayaci - Time.deltaTime);
                GorselOlcekleriYenile();
            }

            if (hizSayaci > 0f)
            {
                hizSayaci -= Time.deltaTime;
                if (hizSayaci <= 0f)
                {
                    hizSayaci = 0f;
                    if (hizRengiAcik && !(camurEfektiAcik && camurdaMi))
                        YilanOrijinalRengineDon();

                    Debug.Log("Hizlandirma bitti! Normal hiz ve renge donuldu.");
                }
            }

            float guncelAdimSuresi = (hizSayaci > 0f && hizCarpani > 0.01f)
                ? Mathf.Max(0.03f, adimSuresi / hizCarpani)
                : adimSuresi;

            bool suAnCamurda = false;
            if (camurYavaslatmaAcik && !govde.BosMu && IzgaraYoneticisi.Ornek != null)
            {
                Vector2Int basKare = govde.Bas.Veri.Kare;
                float maliyet = IzgaraYoneticisi.Ornek.KareMaliyetiGetir(basKare.x, basKare.y);
                if (maliyet > 1f && !float.IsInfinity(maliyet))
                {
                    guncelAdimSuresi *= maliyet;
                    suAnCamurda = true;
                }
            }

            CamurDurumunuGuncelle(suAnCamurda);

            zamanSayaci += Time.deltaTime;
            while (zamanSayaci >= guncelAdimSuresi)
            {
                zamanSayaci -= guncelAdimSuresi;
                AdimAt();

                if (oyunBitti)
                    break;
            }
        }

        private void OnDestroy()
        {
            if (basHavuzu != null) basHavuzu.Temizle();
            if (govdeHavuzu != null) govdeHavuzu.Temizle();
            if (koseHavuzu != null) koseHavuzu.Temizle();
            if (kuyrukHavuzu != null) kuyrukHavuzu.Temizle();

            if (varsayilanSprite != null)
            {
                Destroy(varsayilanSprite.texture);
                Destroy(varsayilanSprite);
            }
        }

        private void YonGirisiniOku()
        {
            Keyboard klavye = Keyboard.current;
            if (klavye == null) return;

            Vector2Int istenen = Vector2Int.zero;

            if (klavye.wKey.wasPressedThisFrame || klavye.upArrowKey.wasPressedThisFrame)
                istenen = Vector2Int.up;
            else if (klavye.sKey.wasPressedThisFrame || klavye.downArrowKey.wasPressedThisFrame)
                istenen = Vector2Int.down;
            else if (klavye.aKey.wasPressedThisFrame || klavye.leftArrowKey.wasPressedThisFrame)
                istenen = Vector2Int.left;
            else if (klavye.dKey.wasPressedThisFrame || klavye.rightArrowKey.wasPressedThisFrame)
                istenen = Vector2Int.right;

            if (istenen != Vector2Int.zero && istenen != -mevcutYon)
                siradakiYon = istenen;
        }

        #region [ARRAY STACK] Parca Havuzu (ObjectPool)
        private void ParcaHavuzunuHazirla()
        {
            int kapasite = Mathf.Max(16, genislik * yukseklik);
            basHavuzu = new ArrayStack<YilanParcasi>(kapasite);
            govdeHavuzu = new ArrayStack<YilanParcasi>(kapasite);
            koseHavuzu = new ArrayStack<YilanParcasi>(kapasite);
            kuyrukHavuzu = new ArrayStack<YilanParcasi>(kapasite);

            toplamUretilenParca = 0;
            havuzdanAlinanSayisi = 0;

            if (!havuzlamaAcik || !havuzOnIsitmaAcik)
                return;

            HavuzDoldur(ParcaRolu.Bas, Mathf.Min(2, kapasite));
            HavuzDoldur(ParcaRolu.Kuyruk, Mathf.Min(2, kapasite));
            HavuzDoldur(ParcaRolu.Govde, Mathf.Min(onIsitmaGovde, kapasite));

            if (kosePrefab != null || koseSprite != null)
                HavuzDoldur(ParcaRolu.Kose, Mathf.Min(onIsitmaKose, kapasite));
        }

        private void HavuzDoldur(ParcaRolu rol, int adet)
        {
            GameObject prefab = PrefabGetir(rol);
            string isim = RolAdiGetir(rol);

            for (int i = 0; i < adet; i++)
            {
                YilanParcasi parca = ParcaYeniUret(Vector2Int.zero, rol, isim, prefab, Vector3.zero);
                HavuzaGeriBirak(parca);
            }
        }

        private ArrayStack<YilanParcasi> HavuzGetir(ParcaRolu rol)
        {
            if (rol == ParcaRolu.Bas) return basHavuzu;
            if (rol == ParcaRolu.Kose) return koseHavuzu;
            if (rol == ParcaRolu.Kuyruk) return kuyrukHavuzu;
            return govdeHavuzu;
        }

        private void HavuzaGeriBirak(YilanParcasi parca)
        {
            if (parca == null || parca.Obje == null)
                return;

            if (!havuzlamaAcik)
            {
                Destroy(parca.Obje);
                return;
            }

            ArrayStack<YilanParcasi> havuz = HavuzGetir(parca.Rol);
            if (havuz != null && havuz.Ekle(in parca))
            {
                ParcaRengiSifirla(parca);
                parca.Obje.SetActive(false);
                return;
            }

            Destroy(parca.Obje);
        }

        private void ParcaRengiSifirla(YilanParcasi parca)
        {
            if (parca == null || parca.Sprites == null || parca.OrijinalRenkler == null)
                return;

            SpriteRenderer[] tumSr = parca.Sprites;
            Color[] ilkRenkler = parca.OrijinalRenkler;
            for (int i = 0; i < tumSr.Length; i++)
            {
                if (tumSr[i] != null && i < ilkRenkler.Length)
                    tumSr[i].color = ilkRenkler[i];
            }
        }

        [ContextMenu("Havuz Istatistiklerini Yazdir")]
        public void HavuzIstatistikleriniYazdir()
        {
            Debug.Log(
                "ArrayStack Havuz | Uretilen: " + toplamUretilenParca +
                " | Havuzdan Alinan: " + havuzdanAlinanSayisi +
                " | Bekleyen: " + HavuzdaBekleyenSayisi +
                " (Bas:" + (basHavuzu != null ? basHavuzu.Sayi : 0) +
                ", Govde:" + (govdeHavuzu != null ? govdeHavuzu.Sayi : 0) +
                ", Kose:" + (koseHavuzu != null ? koseHavuzu.Sayi : 0) +
                ", Kuyruk:" + (kuyrukHavuzu != null ? kuyrukHavuzu.Sayi : 0) + ")");
        }
        #endregion

        #region [RING BUFFER] Zaman Pusulasi (3 sn Geri Sarma - R)
        private void ZamanTamponunuHazirla()
        {
            kalanGeriSarmaHakki = Mathf.Max(0, geriSarmaHakki);
            geriSariyor = false;
            sonKayitVar = false;

            float sabitAdim = Mathf.Max(0.005f, Time.fixedDeltaTime);
            int kapasite = Mathf.Max(1, Mathf.RoundToInt(geriSarmaSuresi / sabitAdim));
            maksGovdeUzunlugu = Mathf.Max(1, genislik * yukseklik);

            zamanTamponu = new ZamanTamponu<ZamanKaydi>(kapasite);
            kareHavuzu = new Vector2Int[kapasite * maksGovdeUzunlugu];

            AnlikGoruntuKaydet();
        }

        private void AnlikGoruntuKaydet()
        {
            if (zamanTamponu == null || kareHavuzu == null || govde.BosMu)
                return;

            int slot = zamanTamponu.YazilacakIndeks;
            int baslangic = slot * maksGovdeUzunlugu;
            int adet = 0;

            YilanGovdeZinciri<YilanParcasi>.Bogum dugum = govde.Bas;
            while (dugum != null && adet < maksGovdeUzunlugu)
            {
                kareHavuzu[baslangic + adet] = dugum.Veri.Kare;
                adet++;
                dugum = dugum.Sonraki;
            }

            ZamanKaydi kayit = new ZamanKaydi
            {
                Slot = slot,
                Uzunluk = adet,
                MevcutYon = mevcutYon,
                SiradakiYon = siradakiYon,
                Skor = skor,
                HizSayaci = hizSayaci,
                PortalEfektSayaci = portalEfektSayaci,
                ZamanSayaci = zamanSayaci
            };

            zamanTamponu.SonaEkle(in kayit);
        }

        private void GeriSarmaGirisiniOku()
        {
            if (!geriSarmaAcik || kalanGeriSarmaHakki <= 0 || zamanTamponu == null || zamanTamponu.BosMu)
                return;

            Keyboard klavye = Keyboard.current;
            if (klavye == null || !klavye.rKey.wasPressedThisFrame)
                return;

            if (sadeceTehlikedeyken && !TehlikedeMi())
                return;

            kalanGeriSarmaHakki--;
            geriSariyor = true;
            camurdaMi = false;
            sonKayitVar = false;

            float sabitAdim = Mathf.Max(0.005f, Time.fixedDeltaTime);
            float toplamKare = Mathf.Max(1f, geriSarmaAnimasyonSuresi / sabitAdim);
            geriSarmaAdimHizi = Mathf.Max(1, Mathf.CeilToInt(zamanTamponu.Sayi / toplamKare));

            YilanRenginiAyarla(geriSarmaRengi);
        }

        private bool TehlikedeMi()
        {
            if (govde.BosMu || doluMatris == null)
                return false;

            Vector2Int basKare = govde.Bas.Veri.Kare;
            return TehlikeYonuKontrol(basKare, siradakiYon) || TehlikeYonuKontrol(basKare, mevcutYon);
        }

        private bool TehlikeYonuKontrol(Vector2Int basKare, Vector2Int yon)
        {
            if (yon == Vector2Int.zero)
                return false;

            for (int adim = 1; adim <= tehlikeMesafesi; adim++)
            {
                Vector2Int hedef = basKare + yon * adim;
                if (DuvarVeyaSinirDisiMi(hedef))
                    return true;

                bool kuyrukKaresiMi = govde.Uzunluk > 1 && hedef == govde.Kuyruk.Veri.Kare;
                if (doluMatris[hedef.x, hedef.y] && (kuyrukUcuOldursun || !kuyrukKaresiMi))
                    return true;
            }

            return false;
        }

        private void GeriSarmaAdimiUygula()
        {
            int cikarilan = 0;

            while (cikarilan < geriSarmaAdimHizi && zamanTamponu.SondanCikar(out ZamanKaydi kayit))
            {
                sonUygulananKayit = kayit;
                sonKayitVar = true;
                cikarilan++;
            }

            if (sonKayitVar)
                AnlikGoruntuyuUygula(in sonUygulananKayit, true);

            if (zamanTamponu.BosMu)
            {
                if (sonKayitVar)
                    AnlikGoruntuyuUygula(in sonUygulananKayit, false);

                geriSariyor = false;
                camurdaMi = false;
                AktifRengiUygula();
            }
        }

        private void AnlikGoruntuyuUygula(in ZamanKaydi kayit, bool geriSarmaTonla)
        {
            int baslangic = kayit.Slot * maksGovdeUzunlugu;
            int hedefUzunluk = Mathf.Clamp(kayit.Uzunluk, 1, maksGovdeUzunlugu);

            for (int x = 0; x < genislik; x++)
            {
                for (int y = 0; y < yukseklik; y++)
                    doluMatris[x, y] = false;
            }

            while (govde.Uzunluk > hedefUzunluk)
            {
                YilanParcasi fazla = govde.KuyruktanSil();
                HavuzaGeriBirak(fazla);
            }

            while (govde.Uzunluk < hedefUzunluk)
            {
                Vector2Int yeniKare = kareHavuzu[baslangic + govde.Uzunluk];
                govde.SonaEkle(ParcaOlustur(yeniKare, ParcaRolu.Govde, RolAdiGetir(ParcaRolu.Govde)));
            }

            YilanGovdeZinciri<YilanParcasi>.Bogum dugum = govde.Bas;
            for (int i = 0; i < hedefUzunluk && dugum != null; i++)
            {
                Vector2Int kare = kareHavuzu[baslangic + i];
                dugum.Veri.Kare = kare;

                if (kare.x >= 0 && kare.x < genislik && kare.y >= 0 && kare.y < yukseklik)
                    doluMatris[kare.x, kare.y] = true;

                dugum = dugum.Sonraki;
            }

            mevcutYon = kayit.MevcutYon;
            siradakiYon = kayit.SiradakiYon;
            skor = kayit.Skor;
            hizSayaci = kayit.HizSayaci;
            portalEfektSayaci = kayit.PortalEfektSayaci;
            zamanSayaci = kayit.ZamanSayaci;

            GorselleriGuncelle();

            if (geriSarmaTonla)
                YilanRenginiAyarla(geriSarmaRengi);
        }
        #endregion

        #region [LINKED LIST] Hareket ve Ters Cevirme
        private void AdimAt()
        {
            if (govde.BosMu) return;

            mevcutYon = siradakiYon;
            Vector2Int yeniBasKare = govde.Bas.Veri.Kare + mevcutYon;

            if (DuvarVeyaSinirDisiMi(yeniBasKare))
            {
                OyunuBitir();
                return;
            }

            bool kuyrukKaresiMi = govde.Uzunluk > 1 && yeniBasKare == govde.Kuyruk.Veri.Kare;
            if (doluMatris[yeniBasKare.x, yeniBasKare.y] && (kuyrukUcuOldursun || !kuyrukKaresiMi))
            {
                OyunuBitir();
                return;
            }

            bool yemYendi = YemYoneticisi.Ornek != null && YemYoneticisi.Ornek.YemVarMi(yeniBasKare);
            YemTipi yenenTip = yemYendi ? YemYoneticisi.Ornek.SonYenenTip : YemTipi.Normal;
            bool uzasinMi = yemYendi
                && (yenenTip != YemTipi.TersYem || tersYemUzatsin)
                && (yenenTip != YemTipi.HizYem || hizYemUzatsin);

            if (doluMatris[yeniBasKare.x, yeniBasKare.y] && uzasinMi)
            {
                OyunuBitir();
                return;
            }

            if (uzasinMi)
            {
                YilanParcasi yeniBas = ParcaOlustur(yeniBasKare, ParcaRolu.Bas, RolAdiGetir(ParcaRolu.Bas));
                govde.BasaEkle(yeniBas);
                doluMatris[yeniBasKare.x, yeniBasKare.y] = true;
            }
            else
            {
                YilanParcasi kuyrukParcasi = govde.KuyruktanSil();
                doluMatris[kuyrukParcasi.Kare.x, kuyrukParcasi.Kare.y] = false;

                kuyrukParcasi.Kare = yeniBasKare;
                if (kuyrukParcasi.Obje != null)
                {
                    kuyrukParcasi.Obje.transform.position =
                        IzgaraYoneticisi.Ornek.KareyiDunyaKonumunaCevir(yeniBasKare.x, yeniBasKare.y);
                }

                govde.BasaEkle(kuyrukParcasi);
                doluMatris[yeniBasKare.x, yeniBasKare.y] = true;
            }

            if (yemYendi)
            {
                PuaniArtir(yenenTip);

                if (yenenTip == YemTipi.TersYem)
                    YilaniTersCevir();
                else if (yenenTip == YemTipi.HizYem)
                    HizlandirmayiBaslat();

                if (YemYoneticisi.Ornek != null)
                    YemYoneticisi.Ornek.YeniYemOlustur(doluMatris);
            }

            GorselleriGuncelle();

            bool yeniCamurda = SuAnCamurdaMi();
            if (yeniCamurda != camurdaMi)
            {
                camurdaMi = yeniCamurda;
                camurEfektZamani = 0f;
            }

            AktifRengiUygula();
        }

        private void YilaniTersCevir()
        {
            govde.TersCevir();

            if (govde.Uzunluk >= 2)
            {
                Vector2Int fark = govde.Bas.Veri.Kare - govde.Bas.Sonraki.Veri.Kare;
                if (Mathf.Abs(fark.x) + Mathf.Abs(fark.y) == 1)
                    mevcutYon = fark;
                else
                    mevcutYon = -mevcutYon;
            }
            else
            {
                mevcutYon = -mevcutYon;
            }

            siradakiYon = mevcutYon;

            if (portalEfektiAcik && portalEfektSuresi > 0f)
                portalEfektSayaci = portalEfektSuresi;

            Debug.Log("Portal yendi! Yilan ters cevrildi. Yeni yon: " + mevcutYon);
        }
        #endregion

        private void BaslangicYilaniniOlustur()
        {
            if (baslangicUzunlugu < 1) baslangicUzunlugu = 1;

            int merkezX = genislik / 2;
            int merkezY = yukseklik / 2;

            mevcutYon = Vector2Int.right;
            siradakiYon = Vector2Int.right;

            for (int i = 0; i < baslangicUzunlugu; i++)
            {
                Vector2Int kare = new Vector2Int(merkezX - i, merkezY);
                if (DuvarVeyaSinirDisiMi(kare))
                    break;

                ParcaRolu rol = (i == 0) ? ParcaRolu.Bas :
                                (i == baslangicUzunlugu - 1) ? ParcaRolu.Kuyruk : ParcaRolu.Govde;

                YilanParcasi parca = ParcaOlustur(kare, rol, "Yilan_" + rol + "_" + i);
                govde.SonaEkle(parca);
                doluMatris[kare.x, kare.y] = true;
            }

            if (govde.BosMu)
                Debug.LogWarning("Baslangic yilani olusturulamadi! Harita merkezinde duvar olabilir.");

            GorselleriGuncelle();
        }

        private YilanParcasi ParcaOlustur(Vector2Int kare, ParcaRolu rol, string isim)
        {
            GameObject prefab = PrefabGetir(rol);
            Vector3 konum = IzgaraYoneticisi.Ornek.KareyiDunyaKonumunaCevir(kare.x, kare.y);

            if (havuzlamaAcik)
            {
                ArrayStack<YilanParcasi> havuz = HavuzGetir(rol);
                while (havuz != null && havuz.Cikar(out YilanParcasi aday))
                {
                    if (aday != null && aday.Obje != null && aday.KaynakPrefab == prefab)
                    {
                        ParcaRolu eskiRol = aday.Rol;
                        aday.Kare = kare;
                        aday.Rol = rol;
                        aday.Obje.name = isim;
                        aday.Obje.transform.position = konum;
                        aday.Obje.transform.rotation = Quaternion.identity;
                        aday.Obje.SetActive(true);
                        ParcaRengiSifirla(aday);

                        if (eskiRol != rol || aday.Sprites == null || aday.OrijinalRenkler == null)
                            ParcaGorunumunuTazele(aday);

                        havuzdanAlinanSayisi++;
                        return aday;
                    }
                }
            }

            return ParcaYeniUret(kare, rol, isim, prefab, konum);
        }

        private YilanParcasi ParcaYeniUret(Vector2Int kare, ParcaRolu rol, string isim, GameObject prefab, Vector3 konum)
        {
            GameObject obje;

            if (prefab != null)
            {
                obje = Instantiate(prefab, konum, Quaternion.identity, transform);
                obje.name = isim;
            }
            else
            {
                obje = new GameObject(isim);
                obje.transform.SetParent(transform);
                obje.transform.position = konum;
                obje.AddComponent<SpriteRenderer>();
            }

            YilanParcasi parca = new YilanParcasi
            {
                Kare = kare,
                Obje = obje,
                Rol = rol,
                KaynakPrefab = prefab,
                IlkPrefabOlcegi = obje.transform.localScale,
                BirimOlcek = obje.transform.localScale
            };

            ParcaGorunumunuTazele(parca);
            toplamUretilenParca++;
            return parca;
        }

        private void GorselleriGuncelle()
        {
            bool koseGorseliVar = (kosePrefab != null || koseSprite != null);
            YilanGovdeZinciri<YilanParcasi>.Bogum dugum = govde.Bas;

            while (dugum != null)
            {
                ParcaRolu hedefRol;
                float hedefAci;
                Vector3 hedefKonum = IzgaraYoneticisi.Ornek.KareyiDunyaKonumunaCevir(
                    dugum.Veri.Kare.x,
                    dugum.Veri.Kare.y);

                if (dugum == govde.Bas)
                {
                    hedefRol = ParcaRolu.Bas;
                    hedefAci = Mathf.Atan2(mevcutYon.y, mevcutYon.x) * Mathf.Rad2Deg + basAciDuzeltmesi;
                }
                else if (dugum == govde.Kuyruk)
                {
                    hedefRol = ParcaRolu.Kuyruk;
                    Vector2Int yon = KomsuYonuGetir(dugum);
                    hedefAci = Mathf.Atan2(yon.y, yon.x) * Mathf.Rad2Deg + kuyrukAciDuzeltmesi;
                    hedefKonum += new Vector3(-yon.x, -yon.y, 0f) * (kuyrukOfseti * IzgaraYoneticisi.Ornek.kareBoyutu);
                }
                else
                {
                    bool koseMi = KoseKontrol(dugum, out Vector2Int oncekiYonu, out Vector2Int sonrakiYonu);
                    if (koseMi && koseGorseliVar)
                    {
                        hedefRol = ParcaRolu.Kose;
                        Vector2Int toplam = oncekiYonu + sonrakiYonu;
                        hedefAci = Mathf.Atan2(toplam.y, toplam.x) * Mathf.Rad2Deg - 45f + koseAciDuzeltmesi;
                    }
                    else
                    {
                        hedefRol = ParcaRolu.Govde;
                        hedefAci = Mathf.Atan2(oncekiYonu.y, oncekiYonu.x) * Mathf.Rad2Deg + govdeAciDuzeltmesi;
                    }
                }

                GameObject hedefPrefab = PrefabGetir(hedefRol);

                if (dugum.Veri.Obje == null || dugum.Veri.KaynakPrefab != hedefPrefab)
                {
                    HavuzaGeriBirak(dugum.Veri);
                    dugum.Veri = ParcaOlustur(dugum.Veri.Kare, hedefRol, RolAdiGetir(hedefRol));
                }
                else if (dugum.Veri.Rol != hedefRol)
                {
                    dugum.Veri.Rol = hedefRol;
                    dugum.Veri.Obje.name = RolAdiGetir(hedefRol);
                    ParcaGorunumunuTazele(dugum.Veri);
                }

                if (dugum.Veri.Obje != null)
                    dugum.Veri.Obje.transform.position = hedefKonum;

                ParcaOlcekVeAciUygula(dugum.Veri, hedefAci);
                dugum = dugum.Sonraki;
            }
        }

        private bool KoseKontrol(
            YilanGovdeZinciri<YilanParcasi>.Bogum dugum,
            out Vector2Int oncekiYonu,
            out Vector2Int sonrakiYonu)
        {
            oncekiYonu = mevcutYon;
            sonrakiYonu = -mevcutYon;

            if (dugum.Onceki == null || dugum.Sonraki == null)
                return false;

            Vector2Int o = dugum.Onceki.Veri.Kare - dugum.Veri.Kare;
            Vector2Int s = dugum.Sonraki.Veri.Kare - dugum.Veri.Kare;

            if (Mathf.Abs(o.x) + Mathf.Abs(o.y) != 1 || Mathf.Abs(s.x) + Mathf.Abs(s.y) != 1)
                return false;

            oncekiYonu = o;
            sonrakiYonu = s;
            return o.x != s.x && o.y != s.y;
        }

        private void ParcaGorunumunuTazele(YilanParcasi parca)
        {
            if (parca.Obje == null) return;

            if (parca.Sprites == null)
                parca.Sprites = parca.Obje.GetComponentsInChildren<SpriteRenderer>(true);

            SpriteRenderer sr = parca.Sprites.Length > 0 ? parca.Sprites[0] : null;
            if (sr != null)
            {
                Sprite ozelSprite = SpriteGetir(parca.Rol);

                if ((parca.KaynakPrefab == null || sr.sprite == null) && ozelSprite != null)
                {
                    sr.sprite = ozelSprite;
                    sr.color = Color.white;
                }
                else if (sr.sprite == null)
                {
                    sr.sprite = VarsayilanSpriteGetir();
                    sr.color = YedekRenkGetir(parca.Rol);
                }

                KatmanAyarla(parca, KatmanGetir(parca.Rol));

                parca.Obje.transform.rotation = Quaternion.identity;
                parca.Obje.transform.localScale = parca.IlkPrefabOlcegi;

                if (kareyeOtomatikSigdir && sr.sprite != null)
                {
                    float enBuyukKenar = Mathf.Max(sr.bounds.size.x, sr.bounds.size.y);
                    if (enBuyukKenar > 0.0001f)
                    {
                        float carpan = IzgaraYoneticisi.Ornek.kareBoyutu / enBuyukKenar;
                        parca.BirimOlcek = new Vector3(
                            parca.IlkPrefabOlcegi.x * carpan,
                            parca.IlkPrefabOlcegi.y * carpan,
                            parca.IlkPrefabOlcegi.z);
                    }
                }
                else
                {
                    parca.BirimOlcek = parca.IlkPrefabOlcegi;
                }
            }
SpriteRenderer[] tumSr = parca.Sprites;
            if (parca.OrijinalRenkler == null || parca.OrijinalRenkler.Length != tumSr.Length)
            {
                parca.OrijinalRenkler = new Color[tumSr.Length];
                for (int i = 0; i < tumSr.Length; i++)
                {
                    if (tumSr[i] != null)
                        parca.OrijinalRenkler[i] = tumSr[i].color;
                }
            }
            else if (!geriSariyor && hizSayaci <= 0f && !camurdaMi)
            {
                for (int i = 0; i < tumSr.Length; i++)
                {
                    if (tumSr[i] != null)
                        parca.OrijinalRenkler[i] = tumSr[i].color;
                }
            }
        }

        private void ParcaOlcekVeAciUygula(YilanParcasi parca, float aci)
        {
            if (parca.Obje == null) return;

            float oran = BoyutOraniGetir(parca.Rol) * PortalEfektCarpani();
            parca.Obje.transform.localScale = new Vector3(
                parca.BirimOlcek.x * oran,
                parca.BirimOlcek.y * oran,
                parca.BirimOlcek.z);

            parca.Obje.transform.rotation = Quaternion.Euler(0f, 0f, aci);
        }

        private void GorselOlcekleriYenile()
        {
            float efekt = PortalEfektCarpani();
            YilanGovdeZinciri<YilanParcasi>.Bogum dugum = govde.Bas;

            while (dugum != null)
            {
                if (dugum.Veri.Obje != null)
                {
                    float oran = BoyutOraniGetir(dugum.Veri.Rol) * efekt;
                    dugum.Veri.Obje.transform.localScale = new Vector3(
                        dugum.Veri.BirimOlcek.x * oran,
                        dugum.Veri.BirimOlcek.y * oran,
                        dugum.Veri.BirimOlcek.z);
                }
                dugum = dugum.Sonraki;
            }
        }

        private float PortalEfektCarpani()
        {
            if (!portalEfektiAcik || portalEfektSuresi <= 0f || portalEfektSayaci <= 0f)
                return 1f;

            float ilerleme = 1f - (portalEfektSayaci / portalEfektSuresi);
            return 1f + Mathf.Sin(ilerleme * Mathf.PI) * 0.22f;
        }

        private void KatmanAyarla(YilanParcasi parca, int hedefKatman)
        {
            SpriteRenderer[] tumSr = parca.Sprites;
            if (tumSr == null || tumSr.Length == 0) return;

            int enKucuk = int.MaxValue;
            for (int i = 0; i < tumSr.Length; i++)
            {
                if (tumSr[i] != null && tumSr[i].sortingOrder < enKucuk)
                    enKucuk = tumSr[i].sortingOrder;
            }

            if (enKucuk == int.MaxValue) return;

            int fark = hedefKatman - enKucuk;
            for (int i = 0; i < tumSr.Length; i++)
            {
                if (tumSr[i] != null)
                    tumSr[i].sortingOrder += fark;
            }
        }

        private Vector2Int KomsuYonuGetir(YilanGovdeZinciri<YilanParcasi>.Bogum dugum)
        {
            if (dugum.Onceki != null)
            {
                Vector2Int fark = dugum.Onceki.Veri.Kare - dugum.Veri.Kare;
                if (Mathf.Abs(fark.x) + Mathf.Abs(fark.y) == 1)
                    return fark;
            }
            return mevcutYon;
        }

        private Sprite VarsayilanSpriteGetir()
        {
            if (varsayilanSprite == null)
            {
                Texture2D doku = new Texture2D(1, 1);
                doku.SetPixel(0, 0, Color.white);
                doku.Apply();
                varsayilanSprite = Sprite.Create(doku, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
            }
            return varsayilanSprite;
        }

        private GameObject PrefabGetir(ParcaRolu rol)
        {
            if (rol == ParcaRolu.Bas) return basPrefab;
            if (rol == ParcaRolu.Kose) return kosePrefab;
            if (rol == ParcaRolu.Kuyruk) return kuyrukPrefab;
            return govdePrefab;
        }

        private Sprite SpriteGetir(ParcaRolu rol)
        {
            if (rol == ParcaRolu.Bas) return basSprite;
            if (rol == ParcaRolu.Kose) return koseSprite;
            if (rol == ParcaRolu.Kuyruk) return kuyrukSprite;
            return govdeSprite;
        }

        private string RolAdiGetir(ParcaRolu rol)
        {
            if (rol == ParcaRolu.Bas) return "Yilan_Bas";
            if (rol == ParcaRolu.Kose) return "Yilan_Kose";
            if (rol == ParcaRolu.Kuyruk) return "Yilan_Kuyruk";
            return "Yilan_Govde";
        }

        private float BoyutOraniGetir(ParcaRolu rol)
        {
            if (rol == ParcaRolu.Bas) return basBoyutu;
            if (rol == ParcaRolu.Kose) return koseBoyutu;
            if (rol == ParcaRolu.Kuyruk) return kuyrukBoyutu;
            return govdeBoyutu;
        }

        private int KatmanGetir(ParcaRolu rol)
        {
            return (rol == ParcaRolu.Bas) ? sortingOrder + 1 : sortingOrder;
        }

        private Color YedekRenkGetir(ParcaRolu rol)
        {
            if (rol == ParcaRolu.Bas) return basRengi;
            if (rol == ParcaRolu.Kuyruk) return kuyrukRengi;
            return govdeRengi;
        }

        private bool DuvarVeyaSinirDisiMi(Vector2Int kare)
        {
            if (kare.x < 0 || kare.x >= genislik || kare.y < 0 || kare.y >= yukseklik)
                return true;

            return IzgaraYoneticisi.Ornek.KareyiGetir(kare.x, kare.y) == KareTipi.Duvar;
        }

        private void PuaniArtir(YemTipi tip)
        {
            int puan;

            if (tip == YemTipi.AltinYem)
                puan = altinYemPuani;
            else if (tip == YemTipi.TersYem)
                puan = tersYemPuani;
            else if (tip == YemTipi.HizYem)
                puan = hizYemPuani;
            else
                puan = normalYemPuani;

            bool ikiKatMi = hizSayaci > 0f;
            if (ikiKatMi)
                puan *= 2;

            skor += puan;

            if (ikiKatMi)
                Debug.Log("Hizli 2x puan! +" + puan + " | Skor: " + skor);
        }

        private void HizlandirmayiBaslat()
        {
            hizSayaci = Mathf.Max(0f, hizEfektSuresi);
            Debug.Log("Hizlandirma alindi! " + hizSayaci.ToString("0.0") + " sn boyunca " + hizCarpani + "x hiz.");
        }

        private void YilanRenginiAyarla(Color renk)
        {
            YilanGovdeZinciri<YilanParcasi>.Bogum dugum = govde.Bas;
            while (dugum != null)
            {
                SpriteRenderer[] tumSr = dugum.Veri.Sprites;
                if (tumSr != null)
                {
                    for (int i = 0; i < tumSr.Length; i++)
                    {
                        if (tumSr[i] != null)
                            tumSr[i].color = renk;
                    }
                }
                dugum = dugum.Sonraki;
            }
        }

        private void YilanOrijinalRengineDon()
        {
            YilanGovdeZinciri<YilanParcasi>.Bogum dugum = govde.Bas;
            while (dugum != null)
            {
                SpriteRenderer[] tumSr = dugum.Veri.Sprites;
                if (tumSr != null)
                {
                    Color[] ilkRenkler = dugum.Veri.OrijinalRenkler;
                    for (int i = 0; i < tumSr.Length; i++)
                    {
                        if (tumSr[i] == null) continue;
                        tumSr[i].color = (ilkRenkler != null && i < ilkRenkler.Length)
                            ? ilkRenkler[i]
                            : Color.white;
                    }
                }
                dugum = dugum.Sonraki;
            }
        }

        private void OyunuBitir()
        {
            if (oyunBitti) return;
            oyunBitti = true;
            geriSariyor = false;
            hizSayaci = 0f;
            camurdaMi = false;

            enYuksekSkor = PlayerPrefs.GetInt(HighScoreAnahtari, 0);
            if (skor > enYuksekSkor)
            {
                enYuksekSkor = skor;
                yeniRekorMu = true;
                PlayerPrefs.SetInt(HighScoreAnahtari, enYuksekSkor);
                PlayerPrefs.Save();
            }
            else
            {
                yeniRekorMu = false;
            }

            YilanRenginiAyarla(OlumRengi);

            Debug.Log("Oyun bitti! Skor: " + skor + " | En Yuksek Skor: " + enYuksekSkor + " | Tekrar baslamak icin Space'e bas.");
        }

        [ContextMenu("En Yuksek Skoru Sifirla")]
        public void EnYuksekSkoruSifirla()
        {
            PlayerPrefs.DeleteKey(HighScoreAnahtari);
            PlayerPrefs.Save();
            enYuksekSkor = 0;
            yeniRekorMu = false;
            Debug.Log("En yuksek skor sifirlandi.");
        }

        public bool KareYilandaMi(Vector2Int kare)
        {
            if (doluMatris == null || kare.x < 0 || kare.x >= genislik || kare.y < 0 || kare.y >= yukseklik)
                return false;

            return doluMatris[kare.x, kare.y];
        }

        private bool SuAnCamurdaMi()
        {
            if (!camurYavaslatmaAcik || govde.BosMu || IzgaraYoneticisi.Ornek == null)
                return false;

            Vector2Int basKare = govde.Bas.Veri.Kare;
            float maliyet = IzgaraYoneticisi.Ornek.KareMaliyetiGetir(basKare.x, basKare.y);
            return maliyet > 1f && !float.IsInfinity(maliyet);
        }

        private void CamurDurumunuGuncelle(bool suAnCamurda)
        {
            if (suAnCamurda != camurdaMi)
            {
                camurdaMi = suAnCamurda;
                camurEfektZamani = 0f;

                if (camurEfektiAcik)
                    AktifRengiUygula();

                if (!camurdaMi && !govde.BosMu)
                    BasGorseliniSifirla();
            }

            if (camurdaMi && camurEfektiAcik && !govde.BosMu && govde.Bas.Veri.Obje != null)
            {
                camurEfektZamani += Time.deltaTime;
                YilanParcasi bas = govde.Bas.Veri;

                float tabanAci = Mathf.Atan2(mevcutYon.y, mevcutYon.x) * Mathf.Rad2Deg + basAciDuzeltmesi;
                float sallanma = Mathf.Sin(camurEfektZamani * 28f) * camurSallanmaAcisi;
                float nabiz = 1f - Mathf.Abs(Mathf.Sin(camurEfektZamani * 14f)) * camurNabizOrani;
                float oran = basBoyutu * PortalEfektCarpani() * nabiz;

                bas.Obje.transform.localScale = new Vector3(
                    bas.BirimOlcek.x * oran,
                    bas.BirimOlcek.y * oran,
                    bas.BirimOlcek.z);
                bas.Obje.transform.rotation = Quaternion.Euler(0f, 0f, tabanAci + sallanma);
            }
        }

        private void BasGorseliniSifirla()
        {
            YilanParcasi bas = govde.Bas.Veri;
            if (bas.Obje == null) return;

            float tabanAci = Mathf.Atan2(mevcutYon.y, mevcutYon.x) * Mathf.Rad2Deg + basAciDuzeltmesi;
            ParcaOlcekVeAciUygula(bas, tabanAci);
        }

        private void AktifRengiUygula()
        {
            if (camurEfektiAcik && camurdaMi)
                YilanRenginiAyarla(camurRengi);
            else if (hizSayaci > 0f && hizRengiAcik)
                YilanRenginiAyarla(HizRengi);
            else
                YilanOrijinalRengineDon();
        }
    }
}