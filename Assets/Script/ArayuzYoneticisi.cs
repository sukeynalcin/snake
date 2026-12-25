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

        [Header("Konum ve Boyut (Inspector'dan kaydir)")]
        [SerializeField, Range(0f, 1f)] private float yatayKonum = 0.02f; // 0 = sol, 1 = sag
        [SerializeField, Range(0f, 1f)] private float dikeyKonum = 0.02f; // 0 = ust, 1 = alt
        [SerializeField, Range(12, 60)] private int yaziBoyutu = 22;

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

            if (!yilan.OyunBittiMi)
            {
                if (oyunIciSkorGoster)
                    OyunIciSkorCiz();
                return;
            }

            OyunBittiPaneliCiz();
        }

        private void OyunIciSkorCiz()
        {
            int skor = yilan.Skor;
            int gosterilenRekor = Mathf.Max(yilan.EnYuksekSkor, skor);
            float hizKalan = yilan.HizKalanSure;

            GUIStyle hudStili = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleLeft,
                fontSize = yaziBoyutu,
                fontStyle = FontStyle.Bold
            };

            string skorYazisi = hizKalan > 0f
                ? "Score: " + skor + "  (2x - " + hizKalan.ToString("0.0") + " sn)"
                : "Score: " + skor;
            string rekorYazisi = "High Score: " + gosterilenRekor;

            float yaziGenislik = Mathf.Max(
                hudStili.CalcSize(new GUIContent(skorYazisi)).x,
                hudStili.CalcSize(new GUIContent(rekorYazisi)).x);
            float satirYukseklik = hudStili.fontSize * 1.35f;
            float kutuGenislik = yaziGenislik + 24f;
            float kutuYukseklik = satirYukseklik * 2f + 12f;

            float kutuX = Mathf.Max(0f, Screen.width - kutuGenislik) * yatayKonum;
            float kutuY = Mathf.Max(0f, Screen.height - kutuYukseklik) * dikeyKonum;

            GUI.color = panelArkaPlanRengi;
            GUI.DrawTexture(new Rect(kutuX, kutuY, kutuGenislik, kutuYukseklik), Texture2D.whiteTexture);
            GUI.color = Color.white;

            hudStili.normal.textColor = hizKalan > 0f ? hizliSkorRengi : normalSkorRengi;
            GUI.Label(new Rect(kutuX + 12f, kutuY + 6f, yaziGenislik + 6f, satirYukseklik), skorYazisi, hudStili);

            hudStili.normal.textColor = rekorRengi;
            GUI.Label(new Rect(kutuX + 12f, kutuY + 6f + satirYukseklik, yaziGenislik + 6f, satirYukseklik), rekorYazisi, hudStili);
        }

        private void OyunBittiPaneliCiz()
        {
            GUI.color = new Color(0f, 0f, 0f, 0.6f);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;

            GUIStyle baslikStili = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.RoundToInt(Screen.height * 0.08f),
                fontStyle = FontStyle.Bold
            };
            baslikStili.normal.textColor = new Color(1f, 0.3f, 0.3f);

            GUIStyle skorStili = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.RoundToInt(Screen.height * 0.04f)
            };
            skorStili.normal.textColor = Color.white;

            bool yeniRekor = yilan.YeniRekorMu;
            GUIStyle rekorStili = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.RoundToInt(Screen.height * 0.038f),
                fontStyle = yeniRekor ? FontStyle.Bold : FontStyle.Normal
            };
            rekorStili.normal.textColor = yeniRekor ? new Color(1f, 0.85f, 0.2f) : new Color(0.85f, 0.85f, 0.85f);

            GUIStyle altStil = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.RoundToInt(Screen.height * 0.03f)
            };
            altStil.normal.textColor = Color.white;

            float ortaY = Screen.height * 0.5f;
            string rekorYazisi = yeniRekor
                ? "En Yüksek Skor: " + yilan.EnYuksekSkor + "  (YENİ REKOR!)"
                : "En Yüksek Skor: " + yilan.EnYuksekSkor;

            GUI.Label(new Rect(0f, ortaY - Screen.height * 0.16f, Screen.width, Screen.height * 0.12f), "OYUN BİTTİ", baslikStili);
            GUI.Label(new Rect(0f, ortaY - Screen.height * 0.02f, Screen.width, Screen.height * 0.06f), "Skor: " + yilan.Skor, skorStili);
            GUI.Label(new Rect(0f, ortaY + Screen.height * 0.045f, Screen.width, Screen.height * 0.06f), rekorYazisi, rekorStili);
            GUI.Label(new Rect(0f, ortaY + Screen.height * 0.125f, Screen.width, Screen.height * 0.06f), "Tekrar başlamak için Space'e bas", altStil);
        }
    }
}