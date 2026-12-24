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
    // Hazir PriorityQueue kullanmadan kendi dizimizle yazdik.
    // Kural: Her ust eleman (ebeveyn), altindaki cocuklardan daha kucuktur.
    // Bu yuzden suresi en erken dolacak eleman hep dizi[0]'da (en tepede) durur.
    public class SureliYemYigini<T>
    {
        private YiginElemani<T>[] dizi;
        private int sayi;

        public int Sayi => sayi;
        public bool BosMu => sayi == 0;

        public SureliYemYigini(int kapasite = 8)
        {
            dizi = new YiginElemani<T>[kapasite];
            sayi = 0;
        }

        // Yeni eleman ekler ve kucukse yukari tasir -> O(log n)
        public void Ekle(T veri, float oncelik)
        {
            if (sayi == dizi.Length)
                BoyutuBuyut();

            dizi[sayi] = new YiginElemani<T>(veri, oncelik);
            YukariTasi(sayi);
            sayi++;
        }

        // En tepedeki (en erken bitecek) elemana silmeden bakar -> O(1)
        public YiginElemani<T> EnKucugeBak()
        {
            return dizi[0];
        }

        // En tepedeki elemani cikarir ve agaci yeniden duzenler -> O(log n)
        public YiginElemani<T> EnKucuguCikar()
        {
            YiginElemani<T> enKucuk = dizi[0];
            sayi--;

            // En sondaki elemani tepeye alip asagi dogru dogru yerine indir
            dizi[0] = dizi[sayi];
            dizi[sayi] = default;

            if (sayi > 0)
                AsagiTasi(0);

            return enKucuk;
        }

        // Eklenen eleman ustundekinden (ebeveynden) kucukse yer degistirip yukari cikar
        private void YukariTasi(int indeks)
        {
            while (indeks > 0)
            {
                int ebeveyn = (indeks - 1) / 2;

                if (dizi[indeks].Oncelik < dizi[ebeveyn].Oncelik)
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

                if (solCocuk < sayi && dizi[solCocuk].Oncelik < dizi[enKucuk].Oncelik)
                    enKucuk = solCocuk;

                if (sagCocuk < sayi && dizi[sagCocuk].Oncelik < dizi[enKucuk].Oncelik)
                    enKucuk = sagCocuk;

                if (enKucuk == indeks)
                    break;

                YerDegistir(indeks, enKucuk);
                indeks = enKucuk;
            }
        }

        private void YerDegistir(int a, int b)
        {
            YiginElemani<T> gecici = dizi[a];
            dizi[a] = dizi[b];
            dizi[b] = gecici;
        }

        // Dizi dolarsa boyutunu 2 katina cikarir
        private void BoyutuBuyut()
        {
            YiginElemani<T>[] yeniDizi = new YiginElemani<T>[dizi.Length * 2];
            for (int i = 0; i < sayi; i++)
                yeniDizi[i] = dizi[i];

            dizi = yeniDizi;
        }
    }
}