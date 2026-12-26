using UnityEngine;

namespace ChronoSnake.Izgara
{
    public class IzgaraYoneticisi : MonoBehaviour
    {
        public static IzgaraYoneticisi Ornek { get; private set; }

        [Header("Alan Boyutu (Kare Sayisi)")]
        public int genislik = 20;
        public int yukseklik = 15;
        public float kareBoyutu = 1f;
        public Vector2 baslangicKosesi = new Vector2(-10f, -7.5f);

        [Header("Zemin Maliyetleri (Camur ve Dijkstra)")]
        [Min(1f)] public float camurMaliyeti = 2.5f;

        private KareTipi[,] kareler;

        private void Awake()
        {
            if (Ornek == null)
            {
                Ornek = this;
                kareler = new KareTipi[genislik, yukseklik];
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public bool KareGecerliMi(int x, int y)
        {
            return x >= 0 && x < genislik && y >= 0 && y < yukseklik;
        }

        public KareTipi KareyiGetir(int x, int y)
        {
            if (!KareGecerliMi(x, y))
                return KareTipi.Duvar;

            return kareler[x, y];
        }

        public void KareyiAyarla(int x, int y, KareTipi yeniTip)
        {
            if (!KareGecerliMi(x, y))
                return;

            kareler[x, y] = yeniTip;
        }

        public bool CamurMu(int x, int y)
        {
            return KareGecerliMi(x, y) && kareler[x, y] == KareTipi.Camur;
        }

        public float KareMaliyetiGetir(int x, int y)
        {
            if (!KareGecerliMi(x, y) || kareler[x, y] == KareTipi.Duvar)
                return float.PositiveInfinity;

            if (kareler[x, y] == KareTipi.Camur)
                return Mathf.Max(1f, camurMaliyeti);

            return 1f;
        }

        public Vector3 KareyiDunyaKonumunaCevir(int x, int y)
        {
            float dunyaX = baslangicKosesi.x + (x * kareBoyutu) + (kareBoyutu * 0.5f);
            float dunyaY = baslangicKosesi.y + (y * kareBoyutu) + (kareBoyutu * 0.5f);
            return new Vector3(dunyaX, dunyaY, 0f);
        }

        public bool DunyaKonumunuKareyeCevir(Vector3 dunyaKonumu, out Vector2Int kare)
        {
            if (kareBoyutu <= 0.0001f)
            {
                kare = default;
                return false;
            }

            int x = Mathf.FloorToInt((dunyaKonumu.x - baslangicKosesi.x) / kareBoyutu);
            int y = Mathf.FloorToInt((dunyaKonumu.y - baslangicKosesi.y) / kareBoyutu);
            kare = new Vector2Int(x, y);
            return KareGecerliMi(x, y);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.75f, 0.6f, 0.35f, 0.35f);

            for (int x = 0; x <= genislik; x++)
            {
                Vector3 alt = new Vector3(baslangicKosesi.x + x * kareBoyutu, baslangicKosesi.y, 0f);
                Vector3 ust = new Vector3(baslangicKosesi.x + x * kareBoyutu, baslangicKosesi.y + yukseklik * kareBoyutu, 0f);
                Gizmos.DrawLine(alt, ust);
            }

            for (int y = 0; y <= yukseklik; y++)
            {
                Vector3 sol = new Vector3(baslangicKosesi.x, baslangicKosesi.y + y * kareBoyutu, 0f);
                Vector3 sag = new Vector3(baslangicKosesi.x + genislik * kareBoyutu, baslangicKosesi.y + y * kareBoyutu, 0f);
                Gizmos.DrawLine(sol, sag);
            }
        }
    }
}