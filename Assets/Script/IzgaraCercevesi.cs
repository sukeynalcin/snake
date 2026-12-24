using UnityEngine;
using ChronoSnake.Izgara;

namespace ChronoSnake.Oyun
{
    public class IzgaraCercevesi : MonoBehaviour
    {
        [Header("Cerceve Ayarlari")]
        public Color cerceveRengi = new Color(0.72f, 0.56f, 0.28f, 1f); // Antik altin tonu
        [Range(0.05f, 1f)] public float kalinlikOrani = 0.25f; // Kare boyutuna gore kalinlik
        public int sortingOrder = 5;
        public Sprite ozelDuvarSprite; // Istersen buraya duvar/tas sprite'i surukleyebilirsin

        private float sonKareBoyutu = -1f;
        private Sprite varsayilanSprite;

        private void LateUpdate()
        {
            if (IzgaraYoneticisi.Ornek == null)
                return;

            // YilanHareketi kareBoyutu'nu guncellediginde cerceveyi otomatik kur
            if (!Mathf.Approximately(sonKareBoyutu, IzgaraYoneticisi.Ornek.kareBoyutu))
            {
                sonKareBoyutu = IzgaraYoneticisi.Ornek.kareBoyutu;
                CerceveyiOlustur();
            }
        }

        private void CerceveyiOlustur()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
                Destroy(transform.GetChild(i).gameObject);

            var izgara = IzgaraYoneticisi.Ornek;
            float k = izgara.kareBoyutu;
            float genislik = izgara.genislik * k;
            float yukseklik = izgara.yukseklik * k;
            float kalinlik = k * kalinlikOrani;

            Vector2 solAlt = izgara.baslangicKosesi;
            Vector2 merkez = solAlt + new Vector2(genislik * 0.5f, yukseklik * 0.5f);

            // Ust ve Alt kenarlar (koseleri de kapatacak sekilde +2*kalinlik)
            KenarEkle("Cerceve_Ust", new Vector3(merkez.x, solAlt.y + yukseklik + kalinlik * 0.5f, 0f), new Vector2(genislik + kalinlik * 2f, kalinlik));
            KenarEkle("Cerceve_Alt", new Vector3(merkez.x, solAlt.y - kalinlik * 0.5f, 0f), new Vector2(genislik + kalinlik * 2f, kalinlik));

            // Sol ve Sag kenarlar
            KenarEkle("Cerceve_Sol", new Vector3(solAlt.x - kalinlik * 0.5f, merkez.y, 0f), new Vector2(kalinlik, yukseklik));
            KenarEkle("Cerceve_Sag", new Vector3(solAlt.x + genislik + kalinlik * 0.5f, merkez.y, 0f), new Vector2(kalinlik, yukseklik));
        }

        private void KenarEkle(string ad, Vector3 konum, Vector2 boyut)
        {
            if (varsayilanSprite == null)
            {
                varsayilanSprite = Sprite.Create(
                    Texture2D.whiteTexture,
                    new Rect(0, 0, 4, 4),
                    new Vector2(0.5f, 0.5f),
                    4f
                );
            }

            GameObject kenar = new GameObject(ad);
            kenar.transform.SetParent(transform, false);
            kenar.transform.position = konum;

            var sr = kenar.AddComponent<SpriteRenderer>();
            sr.sprite = ozelDuvarSprite != null ? ozelDuvarSprite : varsayilanSprite;
            sr.color = ozelDuvarSprite != null ? Color.white : cerceveRengi;
            sr.sortingOrder = sortingOrder;

            if (ozelDuvarSprite != null)
            {
                sr.drawMode = SpriteDrawMode.Tiled;
                sr.size = boyut;
            }
            else
            {
                kenar.transform.localScale = new Vector3(boyut.x, boyut.y, 1f);
            }
        }
    }
}