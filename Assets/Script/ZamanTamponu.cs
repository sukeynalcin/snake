using System;

namespace ChronoSnake.VeriYapilari
{
    // Sabit kapasiteli Ring Buffer (Dairesel Deque).
    // Dolunca SonaEkle en eski kaydi ezer; SondanCikar en yeni kaydi alir.
    // Tum islemler O(1) zaman ve Zero-GC ile calisir.
    public sealed class ZamanTamponu<T>
    {
        private readonly T[] dizi;
        private int bas;
        private int son;
        private int sayi;

        public int Kapasite => dizi.Length;
        public int Sayi => sayi;
        public bool BosMu => sayi == 0;
        public bool DoluMu => sayi == dizi.Length;
        public int YazilacakIndeks => son;

        public ZamanTamponu(int kapasite)
        {
            if (kapasite <= 0)
                throw new ArgumentOutOfRangeException(nameof(kapasite), "Kapasite en az 1 olmali.");

            dizi = new T[kapasite];
        }

        public void SonaEkle(in T eleman)
        {
            dizi[son] = eleman;
            son = (son + 1) % dizi.Length;

            if (sayi == dizi.Length)
                bas = (bas + 1) % dizi.Length;
            else
                sayi++;
        }

        public void BasaEkle(in T eleman)
        {
            bas = (bas - 1 + dizi.Length) % dizi.Length;
            dizi[bas] = eleman;

            if (sayi == dizi.Length)
                son = (son - 1 + dizi.Length) % dizi.Length;
            else
                sayi++;
        }

        public bool SondanCikar(out T eleman)
        {
            if (sayi == 0)
            {
                eleman = default;
                return false;
            }

            son = (son - 1 + dizi.Length) % dizi.Length;
            eleman = dizi[son];
            dizi[son] = default;
            sayi--;
            return true;
        }

        public bool BastanCikar(out T eleman)
        {
            if (sayi == 0)
            {
                eleman = default;
                return false;
            }

            eleman = dizi[bas];
            dizi[bas] = default;
            bas = (bas + 1) % dizi.Length;
            sayi--;
            return true;
        }

        public bool EnEskiyeBak(out T eleman)
        {
            if (sayi == 0)
            {
                eleman = default;
                return false;
            }

            eleman = dizi[bas];
            return true;
        }

        public bool EnYeniyeBak(out T eleman)
        {
            if (sayi == 0)
            {
                eleman = default;
                return false;
            }

            int indeks = (son - 1 + dizi.Length) % dizi.Length;
            eleman = dizi[indeks];
            return true;
        }

        public void Temizle()
        {
            for (int i = 0; i < dizi.Length; i++)
                dizi[i] = default;

            bas = 0;
            son = 0;
            sayi = 0;
        }
    }
}