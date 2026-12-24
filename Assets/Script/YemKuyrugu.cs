using System;

namespace ChronoSnake.VeriYapilari
{
    // Bu sinif "Dairesel Kuyruk" (Ring Queue) veri yapisidir.
    // Ilk giren ilk cikar (FIFO) mantigiyla calisir.
    // Hazir Queue<T> kullanmadan kendi dizimizle yazdik.
    public class YemKuyrugu<T>
    {
        private T[] dizi;       // Elemanlari tutan temel dizi
        private int bas;        // Siranin en onundeki elemanin indeksi
        private int son;        // Yeni elemanin eklenecegi indeks
        private int sayi;       // Kuyrukta su an kac eleman var

        public int Sayi => sayi;

        public YemKuyrugu(int kapasite = 8)
        {
            dizi = new T[kapasite];
            bas = 0;
            son = 0;
            sayi = 0;
        }

        // Kuyrugun sonuna eleman ekler -> O(1)
        public void Ekle(T eleman)
        {
            // Dizi tamamen dolduysa boyutunu 2 katina cikar
            if (sayi == dizi.Length)
                BoyutuBuyut();

            dizi[son] = eleman;

            // Dizi sonuna gelince % (mod) islemiyle tekrar 0'a doner
            son = (son + 1) % dizi.Length;
            sayi++;
        }

        // Kuyrugun en onundeki elemani cikarir -> O(1)
        public T Cikar()
        {
            T cikan = dizi[bas];
            dizi[bas] = default; // Eski veriyi temizle

            // Elemanlari sola kaydirmak yerine sadece 'bas'i 1 ileri aliriz
            bas = (bas + 1) % dizi.Length;
            sayi--;
            return cikan;
        }

        // Kuyruktaki siradaki elemani silmeden gormek icin (0 = en ondeki) -> O(1)
        public T SiradakiniGor(int sira)
        {
            int indeks = (bas + sira) % dizi.Length;
            return dizi[indeks];
        }

        // Dizi dolarsa 2 kat buyuk yeni dizi acip elemanlari sirayla kopyalar
        private void BoyutuBuyut()
        {
            T[] yeniDizi = new T[dizi.Length * 2];

            for (int i = 0; i < sayi; i++)
                yeniDizi[i] = dizi[(bas + i) % dizi.Length];

            dizi = yeniDizi;
            bas = 0;
            son = sayi;
        }
    }
}