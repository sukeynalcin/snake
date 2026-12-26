using System;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using ChronoSnake.VeriYapilari;

namespace ChronoSnake.Oyun
{
    public class SkorTablosuYoneticisi : MonoBehaviour
    {
        [Header("1. Baglantilar (Bossa otomatik bulunur)")]
        [SerializeField] private YilanHareketi yilan;

        [Header("2. Skor Tablosu Ayarlari")]
        [SerializeField] private SiralamaAlgoritmasi aktifAlgoritma = SiralamaAlgoritmasi.QuickSort;
        [SerializeField, Range(5, 100)] private int maksKayitSayisi = 50;
        [SerializeField, Range(5, 15)] private int gosterilecekSatirSayisi = 10;
        [SerializeField] private bool sifirSkorKaydet = false;
        [SerializeField] private bool oyunBitinceOtomatikAc = true;

        [Header("3. Konum (Sag Ust)")]
        [SerializeField, Min(0f)] private float sagBosluk = 16f;
        [SerializeField, Min(0f)] private float ustBosluk = 16f;

        [Header("4. Algoritma Karsilastirma Testi (K)")]
        [SerializeField, Range(100, 10000)] private int testVeriSayisi = 2000;
        [SerializeField] private int testTohumaDegeri = 42;

        private const string KayitPrefix = "ChronoSnake_Tablo_";
        private const string SayiAnahtari = KayitPrefix + "Sayi";
        private const string SonrakiNoAnahtari = KayitPrefix + "SonrakiNo";

        private SkorKaydi[] kayitlar;
        private SkorKaydi[] mergeTamponu;
        private int kayitSayisi;
        private int sonrakiSiraNo = 1;
        private int sonEklenenSiraNo = -1;
        private SiralamaOlcumu sonOlcum;

        private SkorKaydi[] testKaynak;
        private SkorKaydi[] testInsertion;
        private SkorKaydi[] testMerge;
        private SkorKaydi[] testQuick;
        private SkorKaydi[] testMergeTamponu;
        private bool karsilastirmaHazir;
        private bool karsilastirmaEslesiyorMu;
        private SiralamaOlcumu olcumInsertion;
        private SiralamaOlcumu olcumMerge;
        private SiralamaOlcumu olcumQuick;

        private bool oncekiOyunBittiMi;
        private bool panelAcik;
        private bool testEkraniAcik;
        private bool ekranKirli = true;

        private readonly StringBuilder metinTamponu = new StringBuilder(512);
        private string baslikMetni = "";
        private string govdeMetni = "";
        private string altMetin = "";
        private readonly GUIContent icerik = new GUIContent();
        private GUIStyle baslikStili;
        private GUIStyle govdeStili;
        private GUIStyle altStili;
        private int sonEkranYuksekligi = -1;

        private void Awake()
        {
            kayitlar = new SkorKaydi[maksKayitSayisi];
            mergeTamponu = new SkorKaydi[maksKayitSayisi];
            SkorlariYukle();
            AktifAlgoritmaylaSirala();
        }

        private void Start()
        {
            if (yilan == null)
            {
#if UNITY_2023_1_OR_NEWER
                yilan = FindAnyObjectByType<YilanHareketi>();
#else
                yilan = FindObjectOfType<YilanHareketi>();
#endif
            }

            oncekiOyunBittiMi = yilan != null && yilan.OyunBittiMi;
            ekranKirli = true;
        }

        private void Update()
        {
            if (yilan != null)
            {
                bool suAnBitti = yilan.OyunBittiMi;
                if (suAnBitti && !oncekiOyunBittiMi)
                {
                    SkorEkleVeKaydet(yilan.Skor);
                    if (oyunBitinceOtomatikAc)
                    {
                        panelAcik = true;
                        testEkraniAcik = false;
                    }
                    ekranKirli = true;
                }
                oncekiOyunBittiMi = suAnBitti;
            }

            Keyboard klavye = Keyboard.current;
            if (klavye == null)
                return;

            if (klavye.tabKey.wasPressedThisFrame)
            {
                if (panelAcik && !testEkraniAcik)
                {
                    panelAcik = false;
                }
                else
                {
                    panelAcik = true;
                    testEkraniAcik = false;
                }
                ekranKirli = true;
                return;
            }

            if (klavye.kKey.wasPressedThisFrame)
            {
                if (panelAcik && testEkraniAcik)
                {
                    panelAcik = false;
                    testEkraniAcik = false;
                    ekranKirli = true;
                }
                else
                {
                    UcAlgoritmayiKarsilastir();
                }
                return;
            }

            if (!panelAcik)
                return;

            if (klavye.digit1Key.wasPressedThisFrame)
                AlgoritmaSec(SiralamaAlgoritmasi.InsertionSort);
            else if (klavye.digit2Key.wasPressedThisFrame)
                AlgoritmaSec(SiralamaAlgoritmasi.MergeSort);
            else if (klavye.digit3Key.wasPressedThisFrame)
                AlgoritmaSec(SiralamaAlgoritmasi.QuickSort);
        }

        private void OnGUI()
        {
            if (!panelAcik)
                return;

            StilleriHazirla();
            if (ekranKirli)
                EkranMetinleriniGuncelle();

            float sag = Mathf.Max(0f, sagBosluk);
            float ust = Mathf.Max(0f, ustBosluk);

            float istenenGenislik = testEkraniAcik
                ? Mathf.Clamp(Screen.width * 0.44f, 360f, 520f)
                : Mathf.Clamp(Screen.width * 0.22f, 220f, 290f);
            float panelGenisligi = Mathf.Min(Mathf.Max(120f, Screen.width - sag - 12f), istenenGenislik);
            float icGenislik = Mathf.Max(80f, panelGenisligi - 32f);

            icerik.text = govdeMetni;
            float govdeYuksekligi = govdeStili.CalcHeight(icerik, icGenislik);
            icerik.text = altMetin;
            float altYuksekligi = Mathf.Max(altStili.fontSize * 1.5f, altStili.CalcHeight(icerik, icGenislik));
            float baslikYuksekligi = baslikStili.fontSize * 1.65f;

            float toplamYukseklik = Mathf.Min(
                Mathf.Max(80f, Screen.height - ust - 12f),
                baslikYuksekligi + govdeYuksekligi + altYuksekligi + 40f);

            Rect kutu = new Rect(
                Mathf.Max(12f, Screen.width - panelGenisligi - sag),
                ust,
                panelGenisligi,
                toplamYukseklik);

            Color eskiRenk = GUI.color;
            GUI.color = new Color(0.06f, 0.08f, 0.1f, 0.9f);
            GUI.DrawTexture(kutu, Texture2D.whiteTexture);
            GUI.color = eskiRenk;

            Rect baslikAlani = new Rect(kutu.x + 16f, kutu.y + 14f, icGenislik, baslikYuksekligi);
            Rect govdeAlani = new Rect(
                kutu.x + 16f,
                baslikAlani.yMax + 6f,
                icGenislik,
                Mathf.Max(0f, toplamYukseklik - baslikYuksekligi - altYuksekligi - 40f));
            Rect altAlani = new Rect(kutu.x + 16f, kutu.yMax - altYuksekligi - 12f, icGenislik, altYuksekligi);

            GUI.Label(baslikAlani, baslikMetni, baslikStili);
            GUI.Label(govdeAlani, govdeMetni, govdeStili);
            GUI.Label(altAlani, altMetin, altStili);
        }

        public void AlgoritmaSec(SiralamaAlgoritmasi yeniAlgoritma)
        {
            aktifAlgoritma = yeniAlgoritma;
            AktifAlgoritmaylaSirala();
            ekranKirli = true;

            Debug.Log(
                "Siralama algoritmasi: " + SkorSiralamalari.AlgoritmaAdiGetir(aktifAlgoritma) +
                " | N=" + sonOlcum.ElemanSayisi +
                " | Karsilastirma=" + sonOlcum.KarsilastirmaSayisi +
                " | Yazma=" + sonOlcum.YazmaSayisi +
                " | Sure=" + sonOlcum.SureMs.ToString("F4") + " ms");
        }

        [ContextMenu("Uc Algoritmayi Karsilastir (Test Veri)")]
        public void UcAlgoritmayiKarsilastir()
        {
            int adet = Mathf.Max(100, testVeriSayisi);
            if (testKaynak == null || testKaynak.Length != adet)
            {
                testKaynak = new SkorKaydi[adet];
                testInsertion = new SkorKaydi[adet];
                testMerge = new SkorKaydi[adet];
                testQuick = new SkorKaydi[adet];
                testMergeTamponu = new SkorKaydi[adet];
            }

            System.Random rastgele = new System.Random(testTohumaDegeri);
            for (int i = 0; i < adet; i++)
            {
                int rastgeleSkor = rastgele.Next(0, 10000);
                SkorKaydi kayit = new SkorKaydi(rastgeleSkor, i + 1, "Test");
                testKaynak[i] = kayit;
                testInsertion[i] = kayit;
                testMerge[i] = kayit;
                testQuick[i] = kayit;
            }

            olcumInsertion = SkorSiralamalari.InsertionSort(testInsertion, adet, SkorSiralamalari.AzalanSkorKarsilastirici);
            olcumMerge = SkorSiralamalari.MergeSort(testMerge, adet, SkorSiralamalari.AzalanSkorKarsilastirici, testMergeTamponu);
            olcumQuick = SkorSiralamalari.QuickSort(testQuick, adet, SkorSiralamalari.AzalanSkorKarsilastirici);

            bool hepsiSirali =
                SkorSiralamalari.SiraliMi(testInsertion, adet, SkorSiralamalari.AzalanSkorKarsilastirici) &&
                SkorSiralamalari.SiraliMi(testMerge, adet, SkorSiralamalari.AzalanSkorKarsilastirici) &&
                SkorSiralamalari.SiraliMi(testQuick, adet, SkorSiralamalari.AzalanSkorKarsilastirici);

            karsilastirmaEslesiyorMu = hepsiSirali &&
                DizilerEsitMi(testInsertion, testMerge, adet) &&
                DizilerEsitMi(testMerge, testQuick, adet);

            karsilastirmaHazir = true;
            panelAcik = true;
            testEkraniAcik = true;
            ekranKirli = true;

            Debug.Log(
                "Siralama Testi (N=" + adet + ", Eslesiyor=" + (karsilastirmaEslesiyorMu ? "EVET" : "HAYIR") + ")\n" +
                "Insertion Sort | Karsilastirma: " + olcumInsertion.KarsilastirmaSayisi + " | Yazma: " + olcumInsertion.YazmaSayisi + " | Sure: " + olcumInsertion.SureMs.ToString("F3") + " ms\n" +
                "Merge Sort     | Karsilastirma: " + olcumMerge.KarsilastirmaSayisi + " | Yazma: " + olcumMerge.YazmaSayisi + " | Sure: " + olcumMerge.SureMs.ToString("F3") + " ms\n" +
                "Quick Sort     | Karsilastirma: " + olcumQuick.KarsilastirmaSayisi + " | Yazma: " + olcumQuick.YazmaSayisi + " | Sure: " + olcumQuick.SureMs.ToString("F3") + " ms");
        }

        [ContextMenu("Skor Tablosunu Temizle")]
        public void SkorTablosunuTemizle()
        {
            for (int i = 0; i < maksKayitSayisi; i++)
            {
                PlayerPrefs.DeleteKey(KayitPrefix + "Deger_" + i);
                PlayerPrefs.DeleteKey(KayitPrefix + "No_" + i);
                PlayerPrefs.DeleteKey(KayitPrefix + "Etiket_" + i);
            }

            PlayerPrefs.DeleteKey(SayiAnahtari);
            PlayerPrefs.DeleteKey(SonrakiNoAnahtari);
            PlayerPrefs.Save();

            kayitSayisi = 0;
            sonrakiSiraNo = 1;
            sonEklenenSiraNo = -1;
            sonOlcum = new SiralamaOlcumu(aktifAlgoritma, 0, 0, 0, 0.0);
            ekranKirli = true;

            Debug.Log("Skor tablosu temizlendi.");
        }

        private void SkorEkleVeKaydet(int yeniSkor)
        {
            if (yeniSkor <= 0 && !sifirSkorKaydet)
                return;

            int siraNo = sonrakiSiraNo++;
            SkorKaydi yeniKayit = new SkorKaydi(yeniSkor, siraNo, "Skor");

            if (kayitSayisi < maksKayitSayisi)
            {
                kayitlar[kayitSayisi++] = yeniKayit;
                sonEklenenSiraNo = siraNo;
            }
            else if (kayitSayisi > 0 && yeniSkor > kayitlar[kayitSayisi - 1].Skor)
            {
                kayitlar[kayitSayisi - 1] = yeniKayit;
                sonEklenenSiraNo = siraNo;
            }
            else
            {
                return;
            }

            AktifAlgoritmaylaSirala();
            SkorlariKaydet();
        }

        private void AktifAlgoritmaylaSirala()
        {
            sonOlcum = SkorSiralamalari.Sirala(
                aktifAlgoritma,
                kayitlar,
                kayitSayisi,
                SkorSiralamalari.AzalanSkorKarsilastirici,
                mergeTamponu);
        }

        private void SkorlariKaydet()
        {
            PlayerPrefs.SetInt(SayiAnahtari, kayitSayisi);
            PlayerPrefs.SetInt(SonrakiNoAnahtari, sonrakiSiraNo);

            for (int i = 0; i < kayitSayisi; i++)
            {
                PlayerPrefs.SetInt(KayitPrefix + "Deger_" + i, kayitlar[i].Skor);
                PlayerPrefs.SetInt(KayitPrefix + "No_" + i, kayitlar[i].SiraNo);
                PlayerPrefs.SetString(KayitPrefix + "Etiket_" + i, kayitlar[i].Etiket);
            }

            PlayerPrefs.Save();
        }

        private void SkorlariYukle()
        {
            int yuklenenSayi = Mathf.Clamp(PlayerPrefs.GetInt(SayiAnahtari, 0), 0, maksKayitSayisi);
            int enBuyukNo = 0;
            kayitSayisi = 0;

            for (int i = 0; i < yuklenenSayi; i++)
            {
                int deger = PlayerPrefs.GetInt(KayitPrefix + "Deger_" + i, 0);
                int no = PlayerPrefs.GetInt(KayitPrefix + "No_" + i, i + 1);
                string etiket = PlayerPrefs.GetString(KayitPrefix + "Etiket_" + i, "Skor");
                kayitlar[kayitSayisi++] = new SkorKaydi(deger, no, etiket);
                if (no > enBuyukNo)
                    enBuyukNo = no;
            }

            int kayitliSonraki = PlayerPrefs.GetInt(SonrakiNoAnahtari, 1);
            sonrakiSiraNo = Mathf.Max(kayitliSonraki, enBuyukNo + 1);
        }

        private bool DizilerEsitMi(SkorKaydi[] a, SkorKaydi[] b, int adet)
        {
            for (int i = 0; i < adet; i++)
            {
                if (a[i].Skor != b[i].Skor || a[i].SiraNo != b[i].SiraNo)
                    return false;
            }

            return true;
        }

        private void StilleriHazirla()
        {
            if (baslikStili == null)
            {
                baslikStili = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontStyle = FontStyle.Bold,
                    wordWrap = false
                };
                baslikStili.normal.textColor = new Color(1f, 0.88f, 0.4f);

                govdeStili = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.UpperCenter,
                    wordWrap = true
                };
                govdeStili.normal.textColor = Color.white;

                altStili = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontStyle = FontStyle.Bold,
                    wordWrap = true
                };
                altStili.normal.textColor = new Color(0.8f, 0.86f, 0.92f);
            }

            if (sonEkranYuksekligi != Screen.height)
            {
                sonEkranYuksekligi = Screen.height;
                int temel = Mathf.Clamp(Mathf.RoundToInt(Screen.height * 0.02f), 13, 20);
                baslikStili.fontSize = temel + 2;
                govdeStili.fontSize = temel;
                altStili.fontSize = Mathf.Max(11, temel - 2);
                ekranKirli = true;
            }
        }

        private void EkranMetinleriniGuncelle()
        {
            bool bitti = yilan != null && yilan.OyunBittiMi;

            if (testEkraniAcik && karsilastirmaHazir)
            {
                baslikMetni = "SIRALAMA TESTI";
                govdeStili.alignment = TextAnchor.UpperLeft;

                metinTamponu.Clear();
                metinTamponu.Append("Veri sayisi: ")
                    .Append(olcumInsertion.ElemanSayisi)
                    .Append("  |  Ayni sonuc: ")
                    .Append(karsilastirmaEslesiyorMu ? "Evet" : "Hayir")
                    .Append("\n\n")
                    .Append("Insertion Sort:  ")
                    .Append(olcumInsertion.KarsilastirmaSayisi)
                    .Append(" karsilastirma  |  ")
                    .Append(olcumInsertion.SureMs.ToString("F2"))
                    .Append(" ms\n")
                    .Append("Merge Sort:      ")
                    .Append(olcumMerge.KarsilastirmaSayisi)
                    .Append(" karsilastirma  |  ")
                    .Append(olcumMerge.SureMs.ToString("F2"))
                    .Append(" ms\n")
                    .Append("Quick Sort:      ")
                    .Append(olcumQuick.KarsilastirmaSayisi)
                    .Append(" karsilastirma  |  ")
                    .Append(olcumQuick.SureMs.ToString("F2"))
                    .Append(" ms");

                govdeMetni = metinTamponu.ToString();
                altMetin = bitti
                    ? "Tab: Skorlar  |  K: Kapat  |  Space: Tekrar Basla"
                    : "Tab: Skorlar  |  K: Kapat";
            }
            else
            {
                baslikMetni = "EN IYI SKORLAR";
                govdeStili.alignment = TextAnchor.UpperCenter;

                metinTamponu.Clear();
                if (kayitSayisi == 0)
                {
                    metinTamponu.Append("Henuz skor yok.");
                }
                else
                {
                    int adet = Mathf.Min(kayitSayisi, gosterilecekSatirSayisi);
                    for (int i = 0; i < adet; i++)
                    {
                        SkorKaydi kayit = kayitlar[i];
                        metinTamponu.Append(i + 1)
                            .Append(".  ")
                            .Append(kayit.Skor);

                        if (kayit.SiraNo == sonEklenenSiraNo)
                            metinTamponu.Append("  (Yeni)");

                        if (i < adet - 1)
                            metinTamponu.Append('\n');
                    }
                }

                govdeMetni = metinTamponu.ToString();
                altMetin = bitti
                    ? "Space: Tekrar Basla  |  Tab: Kapat"
                    : "Tab: Kapat";
            }

            ekranKirli = false;
        }
    }
}