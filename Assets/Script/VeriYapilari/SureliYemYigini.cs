using System;

namespace ChronoSnake.VeriYapilari
{
    // Yiginin icindeki her bir kutu: veriyi ve bitis zamanini tutar
    public struct YiginElemani<T>
    {
        public T Veri;
        public float Oncelik; // Bizde bu deger "bitis zamani" olacak (en kucuk = en erken bitecek)

        public YiginElemani(T veri, float oncelik)
        {
            Veri = veri;
            Oncelik = oncelik;
        }
    }

    // Min-Heap (En Kucuk Yigin) veri yapisi.
    // Hazir PriorityQueue kullanmadan kendi dizimizle yazildi.
    // Ekle: amortize O(log n) (buyume aninda O(n)) | EnKucugeBak: O(1)
    // EnKucuguCikar: O(log n) | BoyutuBuyut: O(n).
    // Esit oncelikte ilk eklenen once cikar (FIFO ikincil anahtar).
    public class SureliYemYigini<T>
    {
        // Dis API'yi bozmadan gelis sirasini (Sira) iceride saklar
        private struct Dugum
        {
            public YiginElemani<T> Eleman;
            public long Sira;

            public Dugum(T veri, float oncelik, long sira)
            {
                Eleman = new YiginElemani<T>(veri, oncelik);
                Sira = sira;
            }
        }

        private Dugum[] dizi;
        private int sayi;
        private long sonrakiSira;

        public int Sayi => sayi;
        public bool BosMu => sayi == 0;

        public SureliYemYigini(int kapasite = 8)
        {
            if (kapasite <= 0)
                throw new ArgumentOutOfRangeException(nameof(kapasite), "Kapasite en az 1 olmali.");

            dizi = new Dugum[kapasite];
            sayi = 0;
            sonrakiSira = 0;
        }

        // Yeni eleman ekler ve kucukse yukari tasir -> amortize O(log n), buyume aninda O(n)
        public void Ekle(T veri, float oncelik)
        {
            if (sayi == dizi.Length)
                BoyutuBuyut();

            dizi[sayi] = new Dugum(veri, oncelik, sonrakiSira++);
            YukariTasi(sayi);
            sayi++;
        }

        // En tepedeki (en erken bitecek) elemana silmeden bakar -> O(1)
        public YiginElemani<T> EnKucugeBak()
        {
            if (sayi == 0)
                throw new InvalidOperationException("Yigin bos.");

            return dizi[0].Eleman;
        }

        // En tepedeki elemani cikarir ve agaci yeniden duzenler -> O(log n)
        public YiginElemani<T> EnKucuguCikar()
        {
            if (sayi == 0)
                throw new InvalidOperationException("Yigin bos.");

            YiginElemani<T> enKucuk = dizi[0].Eleman;
            sayi--;

            // En sondaki elemani tepeye alip asagi dogru dogru yerine indir
            dizi[0] = dizi[sayi];
            dizi[sayi] = default;

            if (sayi > 0)
                AsagiTasi(0);

            return enKucuk;
        }

        private static bool DahaKucukMu(in Dugum a, in Dugum b)
        {
            if (a.Eleman.Oncelik < b.Eleman.Oncelik)
                return true;
            if (a.Eleman.Oncelik > b.Eleman.Oncelik)
                return false;

            // Esit oncelikte daha once eklenen kazanir
            return a.Sira < b.Sira;
        }

        // Eklenen eleman ustundekinden (ebeveynden) kucukse yer degistirip yukari cikar
        private void YukariTasi(int indeks)
        {
            while (indeks > 0)
            {
                int ebeveyn = (indeks - 1) / 2;

                if (DahaKucukMu(in dizi[indeks], in dizi[ebeveyn]))
                {
                    YerDegistir(indeks, ebeveyn);
                    indeks = ebeveyn;
                }
                else
                {
                    break;
                }
            }
        }

        // Tepeye gelen eleman cocuklarindan buyukse kucuk olan cocukla yer degistirip asagi iner
        private void AsagiTasi(int indeks)
        {
            while (true)
            {
                int solCocuk = 2 * indeks + 1;
                int sagCocuk = 2 * indeks + 2;
                int enKucuk = indeks;

                if (solCocuk < sayi && DahaKucukMu(in dizi[solCocuk], in dizi[enKucuk]))
                    enKucuk = solCocuk;

                if (sagCocuk < sayi && DahaKucukMu(in dizi[sagCocuk], in dizi[enKucuk]))
                    enKucuk = sagCocuk;

                if (enKucuk == indeks)
                    break;

                YerDegistir(indeks, enKucuk);
                indeks = enKucuk;
            }
        }

        private void YerDegistir(int a, int b)
        {
            Dugum gecici = dizi[a];
            dizi[a] = dizi[b];
            dizi[b] = gecici;
        }

        // Dizi dolarsa boyutunu 2 katina cikarir -> O(n)
        private void BoyutuBuyut()
        {
            Dugum[] yeniDizi = new Dugum[dizi.Length * 2];
            for (int i = 0; i < sayi; i++)
                yeniDizi[i] = dizi[i];

            dizi = yeniDizi;
        }
    }
}