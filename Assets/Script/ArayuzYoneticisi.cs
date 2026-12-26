using UnityEngine;

namespace ChronoSnake.Oyun
{
    public class ArayuzYoneticisi : MonoBehaviour
    {
        [Header("Baglanti (Bos birakirsan sahnede otomatik bulur)")]
        [SerializeField] private YilanHareketi yilan;

        [Header("Oyun Ici Skor Ayarlari")]
        [SerializeField] private bool oyunIciSkorGoster = true;
        [SerializeField] private Color normalSkorRengi = Color.white;
        [SerializeField] private Color hizliSkorRengi = new Color(0.45f, 0.95f, 1f);
        [SerializeField] private Color rekorRengi = new Color(1f, 0.85f, 0.25f);
        [SerializeField] private Color panelArkaPlanRengi = new Color(0f, 0f, 0f, 0.55f);

        [Header("Geri Sarma Gostergesi (R)")]
        [SerializeField] private bool geriSarmaGoster = true;
        [SerializeField] private Color geriSarmaNormalRengi = new Color(0.9f, 0.9f, 0.9f);
        [SerializeField] private Color geriSarmaHazirRengi = new Color(1f, 0.85f, 0.25f);
        [SerializeField] private Color geriSarmaBittiRengi = new Color(0.6f, 0.6f, 0.6f);

        [Header("Konum ve Boyut (Inspector'dan kaydir)")]
        [SerializeField, Range(0f, 1f)] private float yatayKonum = 0.02f; // 0 = sol, 1 = sag
        [SerializeField, Range(0f, 1f)] private float dikeyKonum = 0.02f; // 0 = ust, 1 = alt
        [SerializeField, Range(12, 60)] private int yaziBoyutu = 22;

        private GUIStyle hudStili;
        private GUIStyle baslikStili;
        private GUIStyle skorStili;
        private GUIStyle rekorStili;
        private GUIStyle altStil;
        private readonly GUIContent hesapIcerigi = new GUIContent();

        private int sonEkranYuksekligi = -1;
        private int sonSkor = -1;
        private int sonRekor = -1;
        private int sonHizOndaBir = -1;
        private int sonGeriSarmaDurum = -1;
        private int sonGeriSarmaHakki = -1;
        private int sonBitisSkor = -1;
        private int sonBitisRekor = -1;
        private bool sonYeniRekor;

        private string skorYazisi = "Score: 0";
        private string rekorYazisi = "High Score: 0";
        private string geriSarmaYazisi = "[R] Geri Sar  |  Hak: 1";
        private string bitisSkorYazisi = "";
        private string bitisRekorYazisi = "";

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
        }

        private void OnGUI()
        {
            if (yilan == null) return;

            StilleriHazirla();

            if (!yilan.OyunBittiMi)
            {
                if (oyunIciSkorGoster || geriSarmaGoster)
                    OyunIciSkorCiz();
                return;
            }

            OyunBittiPaneliCiz();
        }

        private void StilleriHazirla()
        {
            if (hudStili == null)
            {
                hudStili = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.MiddleLeft,
                    fontStyle = FontStyle.Bold,
                    wordWrap = false
                };

                baslikStili = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontStyle = FontStyle.Bold
                };
                baslikStili.normal.textColor = new Color(1f, 0.3f, 0.3f);

                skorStili = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.MiddleCenter
                };
                skorStili.normal.textColor = Color.white;

                rekorStili = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.MiddleCenter
                };

                altStil = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.MiddleCenter
                };
                altStil.normal.textColor = Color.white;
            }

            hudStili.fontSize = yaziBoyutu;

            if (sonEkranYuksekligi != Screen.height)
            {
                sonEkranYuksekligi = Screen.height;
                baslikStili.fontSize = Mathf.RoundToInt(Screen.height * 0.08f);
                skorStili.fontSize = Mathf.RoundToInt(Screen.height * 0.04f);
                rekorStili.fontSize = Mathf.RoundToInt(Screen.height * 0.038f);
                altStil.fontSize = Mathf.RoundToInt(Screen.height * 0.03f);
            }
        }

        private void OyunIciSkorCiz()
        {
            int satirSayisi = 0;
            float yaziGenislik = 0f;
            float hizKalan = yilan.HizKalanSure;

            if (oyunIciSkorGoster)
            {
                int skor = yilan.Skor;
                int gosterilenRekor = Mathf.Max(yilan.EnYuksekSkor, skor);
                int ondaBir = hizKalan > 0f ? Mathf.CeilToInt(hizKalan * 10f) : 0;

                if (skor != sonSkor || ondaBir != sonHizOndaBir)
                {
                    sonSkor = skor;
                    sonHizOndaBir = ondaBir;
                    skorYazisi = ondaBir > 0
                        ? "Score: " + skor + "  (2x - " + (ondaBir * 0.1f).ToString("0.0") + " sn)"
                        : "Score: " + skor;
                }

                if (gosterilenRekor != sonRekor)
                {
                    sonRekor = gosterilenRekor;
                    rekorYazisi = "High Score: " + gosterilenRekor;
                }

                hesapIcerigi.text = skorYazisi;
                yaziGenislik = Mathf.Max(yaziGenislik, hudStili.CalcSize(hesapIcerigi).x);
                hesapIcerigi.text = rekorYazisi;
                yaziGenislik = Mathf.Max(yaziGenislik, hudStili.CalcSize(hesapIcerigi).x);
                satirSayisi += 2;
            }

            Color geriSarmaRengi = geriSarmaNormalRengi;
            if (geriSarmaGoster)
            {
                int hak = yilan.KalanGeriSarmaHakki;
                int durum = yilan.GeriSariyorMu ? 3 :
                            yilan.GeriSarmaHazirMi ? 2 :
                            (hak > 0 ? 1 : 0);

                if (durum != sonGeriSarmaDurum || hak != sonGeriSarmaHakki)
                {
                    sonGeriSarmaDurum = durum;
                    sonGeriSarmaHakki = hak;

                    if (durum == 3)
                        geriSarmaYazisi = "[R] Geri Sarılıyor...";
                    else if (durum == 2)
                        geriSarmaYazisi = "[R] Geri Sar  |  Hak: " + hak + " (HAZIR!)";
                    else
                        geriSarmaYazisi = "[R] Geri Sar  |  Hak: " + hak;
                }

                if (durum == 3)
                {
                    geriSarmaRengi = geriSarmaHazirRengi;
                }
                else if (durum == 2)
                {
                    float nabiz = 0.65f + Mathf.Abs(Mathf.Sin(Time.unscaledTime * 7f)) * 0.35f;
                    geriSarmaRengi = Color.Lerp(Color.white, geriSarmaHazirRengi, nabiz);
                }
                else if (durum == 0)
                {
                    geriSarmaRengi = geriSarmaBittiRengi;
                }

                hesapIcerigi.text = geriSarmaYazisi;
                yaziGenislik = Mathf.Max(yaziGenislik, hudStili.CalcSize(hesapIcerigi).x);
                satirSayisi += 1;
            }

            float satirYukseklik = hudStili.fontSize * 1.35f;
            float kutuGenislik = yaziGenislik + 24f;
            float kutuYukseklik = satirYukseklik * satirSayisi + 12f;

            float kutuX = Mathf.Max(0f, Screen.width - kutuGenislik) * yatayKonum;
            float kutuY = Mathf.Max(0f, Screen.height - kutuYukseklik) * dikeyKonum;

            GUI.color = panelArkaPlanRengi;
            GUI.DrawTexture(new Rect(kutuX, kutuY, kutuGenislik, kutuYukseklik), Texture2D.whiteTexture);
            GUI.color = Color.white;

            int satir = 0;
            if (oyunIciSkorGoster)
            {
                hudStili.normal.textColor = hizKalan > 0f ? hizliSkorRengi : normalSkorRengi;
                GUI.Label(new Rect(kutuX + 12f, kutuY + 6f + satir * satirYukseklik, yaziGenislik + 6f, satirYukseklik), skorYazisi, hudStili);
                satir++;

                hudStili.normal.textColor = rekorRengi;
                GUI.Label(new Rect(kutuX + 12f, kutuY + 6f + satir * satirYukseklik, yaziGenislik + 6f, satirYukseklik), rekorYazisi, hudStili);
                satir++;
            }

            if (geriSarmaGoster)
            {
                hudStili.normal.textColor = geriSarmaRengi;
                GUI.Label(new Rect(kutuX + 12f, kutuY + 6f + satir * satirYukseklik, yaziGenislik + 6f, satirYukseklik), geriSarmaYazisi, hudStili);
            }
        }

        private void OyunBittiPaneliCiz()
        {
            int skor = yilan.Skor;
            int rekor = yilan.EnYuksekSkor;
            bool yeniRekor = yilan.YeniRekorMu;

            if (skor != sonBitisSkor || rekor != sonBitisRekor || yeniRekor != sonYeniRekor)
            {
                sonBitisSkor = skor;
                sonBitisRekor = rekor;
                sonYeniRekor = yeniRekor;

                bitisSkorYazisi = "Skor: " + skor;
                bitisRekorYazisi = yeniRekor
                    ? "En Yüksek Skor: " + rekor + "  (YENİ REKOR!)"
                    : "En Yüksek Skor: " + rekor;
            }

            GUI.color = new Color(0f, 0f, 0f, 0.6f);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;

            rekorStili.fontStyle = yeniRekor ? FontStyle.Bold : FontStyle.Normal;
            rekorStili.normal.textColor = yeniRekor ? new Color(1f, 0.85f, 0.2f) : new Color(0.85f, 0.85f, 0.85f);

            float ortaY = Screen.height * 0.5f;
            GUI.Label(new Rect(0f, ortaY - Screen.height * 0.16f, Screen.width, Screen.height * 0.12f), "OYUN BİTTİ", baslikStili);
            GUI.Label(new Rect(0f, ortaY - Screen.height * 0.02f, Screen.width, Screen.height * 0.06f), bitisSkorYazisi, skorStili);
            GUI.Label(new Rect(0f, ortaY + Screen.height * 0.045f, Screen.width, Screen.height * 0.06f), bitisRekorYazisi, rekorStili);
            GUI.Label(new Rect(0f, ortaY + Screen.height * 0.125f, Screen.width, Screen.height * 0.06f), "Tekrar başlamak için Space'e bas", altStil);
        }
    }
}