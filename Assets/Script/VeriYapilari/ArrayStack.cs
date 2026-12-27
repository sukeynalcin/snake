using System;

namespace ChronoSnake.VeriYapilari
{
    // Sabit kapasiteli dizi tabanli yigin (LIFO - Son Giren Ilk Cikar).
    // Ekle, Cikar, TepeyeBak: O(1) | Temizle: O(Sayi).
    // Sabit kapasite, oyun ici Zero-GC (ek bellek ayirmadan) calisir.
    public sealed class ArrayStack<T>
    {
        private readonly T[] dizi;
        private int tepe;

        public int Kapasite => dizi.Length;
        public int Sayi => tepe;
        public bool BosMu => tepe == 0;
        public bool DoluMu => tepe == dizi.Length;

        public ArrayStack(int kapasite)
        {
            if (kapasite <= 0)
                throw new ArgumentOutOfRangeException(nameof(kapasite), "Kapasite en az 1 olmali.");

            dizi = new T[kapasite];
        }

        // Push: Doluysa yeni bellek ayirmaz, false doner.
        public bool Ekle(in T eleman)
        {
            if (tepe >= dizi.Length)
                return false;

            dizi[tepe] = eleman;
            tepe++;
            return true;
        }

        // Pop: Bossa false doner; cikan yuvayi default yaparak referans sizintisini onler.
        public bool Cikar(out T eleman)
        {
            if (tepe == 0)
            {
                eleman = default;
                return false;
            }

            tepe--;
            eleman = dizi[tepe];
            dizi[tepe] = default;
            return true;
        }

        // Peek: Elemani cikarmadan en usttekine bakar.
        public bool TepeyeBak(out T eleman)
        {
            if (tepe == 0)
            {
                eleman = default;
                return false;
            }

            eleman = dizi[tepe - 1];
            return true;
        }

        public void Temizle()
        {
            for (int i = 0; i < tepe; i++)
                dizi[i] = default;

            tepe = 0;
        }
    }
}