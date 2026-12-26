using System;
using UnityEngine;
using UnityEngine.InputSystem;
using ChronoSnake.Izgara;
using ChronoSnake.VeriYapilari;

namespace ChronoSnake.Oyun
{
    public sealed class CamurDegistirKomutu : IEditorCommand
    {
        private readonly int x;
        private readonly int y;
        private readonly KareTipi eskiTip;
        private readonly KareTipi yeniTip;
        private readonly Action<int, int, KareTipi> uygulaAksiyonu;

        public CamurDegistirKomutu(
            int x,
            int y,
            KareTipi eskiTip,
            KareTipi yeniTip,
            Action<int, int, KareTipi> uygulaAksiyonu)
        {
            this.x = x;
            this.y = y;
            this.eskiTip = eskiTip;
            this.yeniTip = yeniTip;
            this.uygulaAksiyonu = uygulaAksiyonu;
        }

        public void Uygula()
        {
            uygulaAksiyonu?.Invoke(x, y, yeniTip);
        }

        public void GeriAl()
        {
            uygulaAksiyonu?.Invoke(x, y, eskiTip);
        }
    }

    public class CamurEditoru : MonoBehaviour
    {
        [Header("1. Baglantilar (Bossa otomatik bulunur)")]
        [SerializeField] private YilanHareketi yilan;

        [Header("2. Editor Ayarlari")]
        [SerializeField] private bool editorAcik = true;
        [SerializeField, Min(0)] private int maksCamurSayisi = 4;
        [SerializeField, Min(16)] private int gecmisKapasitesi = 200;
        [SerializeField] private bool bilgiSeridiGoster = true;

        [Header("3. Camur Gorunumu")]
        [SerializeField] private Sprite camurSprite;
        [SerializeField] private Color camurRengi = new Color(0.42f, 0.27f, 0.14f, 0.8f);
       [SerializeField, Range(0.5f, 2.5f)] private float camurDolulukOrani = 1.25f;
        [SerializeField] private int camurSortingOrder = 1;

        private IzgaraYoneticisi izgara;
        private Camera anaKamera;
        private KomutGecmisi gecmis;
        private GameObject[,] camurGorselleri;
        private Sprite varsayilanSprite;
        private Action<int, int, KareTipi> kareDegistirCallback;
        private int mevcutCamurSayisi;

        private GUIStyle bilgiStili;
        private readonly GUIContent bilgiIcerigi = new GUIContent();
        private int sonEkranYuksekligi = -1;
        private int sonGeriSayisi = -1;
        private int sonIleriSayisi = -1;
        private int sonCamurSayisi = -1;
        private int sonMaksCamurSayisi = -1;
        private string bilgiMetni = "";

        private void Awake()
        {
            anaKamera = Camera.main;
            kareDegistirCallback = KareDegistir;
        }

        private void Start()
        {
            izgara = IzgaraYoneticisi.Ornek;
            if (izgara == null)
            {
                Debug.LogError("CamurEditoru: Sahnede IzgaraYoneticisi bulunamadi!");
                enabled = false;
                return;
            }

            if (yilan == null)
            {
#if UNITY_2023_1_OR_NEWER
                yilan = FindAnyObjectByType<YilanHareketi>();
#else
                yilan = FindObjectOfType<YilanHareketi>();
#endif
            }

            gecmis = new KomutGecmisi(gecmisKapasitesi);
            camurGorselleri = new GameObject[izgara.genislik, izgara.yukseklik];
            mevcutCamurSayisi = CamurSayisiniSay();
            BilgiMetniniGuncelle();
        }

        private void Update()
        {
            if (!editorAcik || yilan == null || izgara == null)
                return;

            if (yilan.OyunBasladiMi || yilan.OyunBittiMi)
                return;

            Keyboard klavye = Keyboard.current;
            if (klavye != null)
            {
                bool ctrlBasili = klavye.leftCtrlKey.isPressed || klavye.rightCtrlKey.isPressed
                    || klavye.leftCommandKey.isPressed || klavye.rightCommandKey.isPressed;

                if (ctrlBasili && klavye.zKey.wasPressedThisFrame)
                {
                    if (gecmis.GeriAl())
                        BilgiMetniniGuncelle();
                    return;
                }

                if (ctrlBasili && klavye.yKey.wasPressedThisFrame)
                {
                    if (gecmis.IleriAl())
                        BilgiMetniniGuncelle();
                    return;
                }
            }

            Mouse fare = Mouse.current;
            if (fare != null && fare.leftButton.wasPressedThisFrame && anaKamera != null)
            {
                Vector2 ekranKonumu = fare.position.ReadValue();
                float kameraMesafe = -anaKamera.transform.position.z;
                Vector3 dunyaKonumu = anaKamera.ScreenToWorldPoint(new Vector3(ekranKonumu.x, ekranKonumu.y, kameraMesafe));
                dunyaKonumu.z = 0f;

                if (!izgara.DunyaKonumunuKareyeCevir(dunyaKonumu, out Vector2Int kare))
                    return;

                if (yilan.KareYilandaMi(kare))
                    return;

                KareTipi eskiTip = izgara.KareyiGetir(kare.x, kare.y);
                if (eskiTip == KareTipi.Duvar)
                    return;

                KareTipi yeniTip = (eskiTip == KareTipi.Camur) ? KareTipi.Bos : KareTipi.Camur;
                mevcutCamurSayisi = CamurSayisiniSay();
                if (yeniTip == KareTipi.Camur && mevcutCamurSayisi >= maksCamurSayisi)
                    return;

                IEditorCommand komut = new CamurDegistirKomutu(kare.x, kare.y, eskiTip, yeniTip, kareDegistirCallback);

                if (gecmis.Uygula(komut))
                    BilgiMetniniGuncelle();
            }
        }

        private void OnGUI()
        {
            if (!editorAcik || !bilgiSeridiGoster || yilan == null || izgara == null)
                return;

            if (yilan.OyunBasladiMi || yilan.OyunBittiMi)
                return;

            if (bilgiStili == null)
            {
                bilgiStili = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontStyle = FontStyle.Bold,
                    wordWrap = false
                };
                bilgiStili.normal.textColor = Color.white;
            }

            if (sonEkranYuksekligi != Screen.height)
            {
                sonEkranYuksekligi = Screen.height;
                bilgiStili.fontSize = Mathf.Max(13, Mathf.RoundToInt(Screen.height * 0.022f));
            }

            BilgiMetniniGuncelle();
            bilgiIcerigi.text = bilgiMetni;

            float genislik = Mathf.Min(Screen.width - 24f, bilgiStili.CalcSize(bilgiIcerigi).x + 28f);
            float yukseklik = Mathf.Max(34f, bilgiStili.fontSize * 1.65f);
            Rect kutu = new Rect((Screen.width - genislik) * 0.5f, Screen.height - yukseklik - 14f, genislik, yukseklik);

            Color eskiRenk = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.65f);
            GUI.DrawTexture(kutu, Texture2D.whiteTexture);
            GUI.color = eskiRenk;

            GUI.Label(kutu, bilgiIcerigi, bilgiStili);
        }

        private void OnDestroy()
        {
            if (gecmis != null)
                gecmis.Temizle();

            if (varsayilanSprite != null)
            {
                Destroy(varsayilanSprite.texture);
                Destroy(varsayilanSprite);
            }
        }

        private int CamurSayisiniSay()
        {
            int sayi = 0;
            for (int x = 0; x < izgara.genislik; x++)
            {
                for (int y = 0; y < izgara.yukseklik; y++)
                {
                    if (izgara.CamurMu(x, y))
                        sayi++;
                }
            }
            return sayi;
        }

        private void KareDegistir(int x, int y, KareTipi yeniTip)
        {
            KareTipi oncekiTip = izgara.KareyiGetir(x, y);
            if (oncekiTip == yeniTip)
                return;

            izgara.KareyiAyarla(x, y, yeniTip);
            CamurGorseliniGuncelle(x, y, yeniTip == KareTipi.Camur);
            mevcutCamurSayisi = CamurSayisiniSay();
        }

        private void CamurGorseliniGuncelle(int x, int y, bool aktifMi)
        {
            if (!izgara.KareGecerliMi(x, y) || camurGorselleri == null)
                return;

            GameObject obje = camurGorselleri[x, y];
            if (!aktifMi)
            {
                if (obje != null)
                    obje.SetActive(false);
                return;
            }

            if (obje == null)
            {
                obje = new GameObject("Camur_" + x + "_" + y);
                obje.transform.SetParent(transform);
                obje.transform.position = izgara.KareyiDunyaKonumunaCevir(x, y);

                SpriteRenderer sr = obje.AddComponent<SpriteRenderer>();
                sr.sprite = camurSprite != null ? camurSprite : VarsayilanSpriteGetir();
                sr.color = camurSprite != null ? Color.white : camurRengi;
                sr.sortingOrder = camurSortingOrder;

                float enBuyukKenar = Mathf.Max(sr.bounds.size.x, sr.bounds.size.y);
                if (enBuyukKenar > 0.0001f)
                {
                    float olcek = (izgara.kareBoyutu / enBuyukKenar) * camurDolulukOrani;
                    obje.transform.localScale = new Vector3(olcek, olcek, 1f);
                }

                camurGorselleri[x, y] = obje;
            }
            else
            {
                obje.transform.position = izgara.KareyiDunyaKonumunaCevir(x, y);
                obje.SetActive(true);
            }
        }

        private void BilgiMetniniGuncelle()
        {
            if (gecmis == null)
                return;

            if (sonGeriSayisi == gecmis.GeriAlSayisi
                && sonIleriSayisi == gecmis.IleriAlSayisi
                && sonCamurSayisi == mevcutCamurSayisi
                && sonMaksCamurSayisi == maksCamurSayisi)
                return;

            sonGeriSayisi = gecmis.GeriAlSayisi;
            sonIleriSayisi = gecmis.IleriAlSayisi;
            sonCamurSayisi = mevcutCamurSayisi;
            sonMaksCamurSayisi = maksCamurSayisi;
            bilgiMetni = "Camur: " + sonCamurSayisi + "/" + sonMaksCamurSayisi + "  |  Sol Tik (Koy/Sil)  |  Ctrl+Z Geri (" + sonGeriSayisi + ")  |  Ctrl+Y Ileri (" + sonIleriSayisi + ")  |  Space: Basla";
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
    }
}