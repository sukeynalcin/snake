using System;
using System.Diagnostics;

namespace ChronoSnake.VeriYapilari
{
    public enum SiralamaAlgoritmasi
    {
        InsertionSort = 0,
        MergeSort = 1,
        QuickSort = 2
    }

    public readonly struct SkorKaydi
    {
        public readonly int Skor;
        public readonly int SiraNo;
        public readonly string Etiket;

        public SkorKaydi(int skor, int siraNo, string etiket)
        {
            Skor = skor;
            SiraNo = siraNo;
            Etiket = etiket;
        }
    }

    public readonly struct SiralamaOlcumu
    {
        public readonly SiralamaAlgoritmasi Algoritma;
        public readonly int ElemanSayisi;
        public readonly long KarsilastirmaSayisi;
        public readonly long YazmaSayisi;
        public readonly double SureMs;

        public SiralamaOlcumu(
            SiralamaAlgoritmasi algoritma,
            int elemanSayisi,
            long karsilastirmaSayisi,
            long yazmaSayisi,
            double sureMs)
        {
            Algoritma = algoritma;
            ElemanSayisi = elemanSayisi;
            KarsilastirmaSayisi = karsilastirmaSayisi;
            YazmaSayisi = yazmaSayisi;
            SureMs = sureMs;
        }
    }

    // Saf C# siralama algoritmalari (Unity ve System.Collections bagimliligi yok).
    // Insertion Sort: O(n^2) en kotu/ort, O(n) en iyi, kararli, O(1) ek bellek.
    // Merge Sort:     O(n log n) her durumda, kararli, O(n) yeniden kullanilabilir tampon.
    // Quick Sort:     O(n log n) ort, medyan-uc pivot + Hoare bolumleme + kucuk yarimda
    //                 ozyineleme ile O(log n) yigin derinligi.
    // Not: YazmaSayisi, diziye yapilan toplam atama/kopyalama adedini gosterir.
    public static class SkorSiralamalari
    {
        public static readonly Comparison<SkorKaydi> AzalanSkorKarsilastirici = (a, b) =>
        {
            int skorFarki = b.Skor.CompareTo(a.Skor);
            if (skorFarki != 0)
                return skorFarki;

            // Esit skorlarda once ulasan kayit ustte kalir (kararlilik kontrolu icin de net olcut).
            return a.SiraNo.CompareTo(b.SiraNo);
        };

        public static string AlgoritmaAdiGetir(SiralamaAlgoritmasi algoritma)
        {
            if (algoritma == SiralamaAlgoritmasi.InsertionSort) return "Insertion Sort";
            if (algoritma == SiralamaAlgoritmasi.MergeSort) return "Merge Sort";
            return "Quick Sort";
        }

        public static SiralamaOlcumu Sirala<T>(
            SiralamaAlgoritmasi algoritma,
            T[] dizi,
            int adet,
            Comparison<T> karsilastir,
            T[] mergeTamponu = null)
        {
            if (algoritma == SiralamaAlgoritmasi.InsertionSort)
                return InsertionSort(dizi, adet, karsilastir);

            if (algoritma == SiralamaAlgoritmasi.MergeSort)
                return MergeSort(dizi, adet, karsilastir, mergeTamponu);

            return QuickSort(dizi, adet, karsilastir);
        }

        public static SiralamaOlcumu InsertionSort<T>(T[] dizi, int adet, Comparison<T> karsilastir)
        {
            ParametreleriDogrula(dizi, adet, karsilastir);

            if (adet <= 1)
                return new SiralamaOlcumu(SiralamaAlgoritmasi.InsertionSort, adet, 0, 0, 0.0);

            long karsilastirma = 0;
            long yazma = 0;
            long baslangicTick = Stopwatch.GetTimestamp();

            for (int i = 1; i < adet; i++)
            {
                T anahtar = dizi[i];
                int j = i - 1;

                while (j >= 0)
                {
                    karsilastirma++;
                    if (karsilastir(dizi[j], anahtar) > 0)
                    {
                        dizi[j + 1] = dizi[j];
                        yazma++;
                        j--;
                    }
                    else
                    {
                        break;
                    }
                }

                dizi[j + 1] = anahtar;
                yazma++;
            }

            double sureMs = TickToMs(Stopwatch.GetTimestamp() - baslangicTick);
            return new SiralamaOlcumu(SiralamaAlgoritmasi.InsertionSort, adet, karsilastirma, yazma, sureMs);
        }

        public static SiralamaOlcumu MergeSort<T>(T[] dizi, int adet, Comparison<T> karsilastir, T[] tampon = null)
        {
            ParametreleriDogrula(dizi, adet, karsilastir);

            if (adet <= 1)
                return new SiralamaOlcumu(SiralamaAlgoritmasi.MergeSort, adet, 0, 0, 0.0);

            if (tampon == null || tampon.Length < adet)
                tampon = new T[adet];

            long karsilastirma = 0;
            long yazma = 0;
            long baslangicTick = Stopwatch.GetTimestamp();

            MergeSortIc(dizi, tampon, 0, adet - 1, karsilastir, ref karsilastirma, ref yazma);

            double sureMs = TickToMs(Stopwatch.GetTimestamp() - baslangicTick);
            return new SiralamaOlcumu(SiralamaAlgoritmasi.MergeSort, adet, karsilastirma, yazma, sureMs);
        }

        public static SiralamaOlcumu QuickSort<T>(T[] dizi, int adet, Comparison<T> karsilastir)
        {
            ParametreleriDogrula(dizi, adet, karsilastir);

            if (adet <= 1)
                return new SiralamaOlcumu(SiralamaAlgoritmasi.QuickSort, adet, 0, 0, 0.0);

            long karsilastirma = 0;
            long yazma = 0;
            long baslangicTick = Stopwatch.GetTimestamp();

            QuickSortIc(dizi, 0, adet - 1, karsilastir, ref karsilastirma, ref yazma);

            double sureMs = TickToMs(Stopwatch.GetTimestamp() - baslangicTick);
            return new SiralamaOlcumu(SiralamaAlgoritmasi.QuickSort, adet, karsilastirma, yazma, sureMs);
        }

        public static bool SiraliMi<T>(T[] dizi, int adet, Comparison<T> karsilastir)
        {
            ParametreleriDogrula(dizi, adet, karsilastir);

            for (int i = 1; i < adet; i++)
            {
                if (karsilastir(dizi[i - 1], dizi[i]) > 0)
                    return false;
            }

            return true;
        }

        private static void MergeSortIc<T>(
            T[] dizi,
            T[] tampon,
            int sol,
            int sag,
            Comparison<T> karsilastir,
            ref long karsilastirma,
            ref long yazma)
        {
            if (sol >= sag)
                return;

            int orta = sol + (sag - sol) / 2;
            MergeSortIc(dizi, tampon, sol, orta, karsilastir, ref karsilastirma, ref yazma);
            MergeSortIc(dizi, tampon, orta + 1, sag, karsilastir, ref karsilastirma, ref yazma);

            for (int t = sol; t <= sag; t++)
            {
                tampon[t] = dizi[t];
                yazma++;
            }

            int i = sol;
            int j = orta + 1;
            int k = sol;

            while (i <= orta && j <= sag)
            {
                karsilastirma++;
                if (karsilastir(tampon[i], tampon[j]) <= 0)
                    dizi[k++] = tampon[i++];
                else
                    dizi[k++] = tampon[j++];

                yazma++;
            }

            // Sag yarimdaki kalan elemanlar dizide zaten dogru yerinde oldugu icin sadece sol yarim kopyalanir.
            while (i <= orta)
            {
                dizi[k++] = tampon[i++];
                yazma++;
            }
        }

        private static void QuickSortIc<T>(
            T[] dizi,
            int sol,
            int sag,
            Comparison<T> karsilastir,
            ref long karsilastirma,
            ref long yazma)
        {
            while (sol < sag)
            {
                int orta = sol + (sag - sol) / 2;
                T pivot = MedyanUcSec(dizi, sol, orta, sag, karsilastir, ref karsilastirma, ref yazma);

                int i = sol - 1;
                int j = sag + 1;

                while (true)
                {
                    do
                    {
                        i++;
                        karsilastirma++;
                    } while (karsilastir(dizi[i], pivot) < 0);

                    do
                    {
                        j--;
                        karsilastirma++;
                    } while (karsilastir(dizi[j], pivot) > 0);

                    if (i >= j)
                        break;

                    Degistir(dizi, i, j, ref yazma);
                }

                // Kucuk yarimda ozyineleme, buyuk yarimda dongu -> O(log n) yigin derinligi garantisi.
                if (j - sol < sag - (j + 1))
                {
                    QuickSortIc(dizi, sol, j, karsilastir, ref karsilastirma, ref yazma);
                    sol = j + 1;
                }
                else
                {
                    QuickSortIc(dizi, j + 1, sag, karsilastir, ref karsilastirma, ref yazma);
                    sag = j;
                }
            }
        }

        private static T MedyanUcSec<T>(
            T[] dizi,
            int sol,
            int orta,
            int sag,
            Comparison<T> karsilastir,
            ref long karsilastirma,
            ref long yazma)
        {
            karsilastirma++;
            if (karsilastir(dizi[orta], dizi[sol]) < 0)
                Degistir(dizi, sol, orta, ref yazma);

            karsilastirma++;
            if (karsilastir(dizi[sag], dizi[sol]) < 0)
                Degistir(dizi, sol, sag, ref yazma);

            karsilastirma++;
            if (karsilastir(dizi[sag], dizi[orta]) < 0)
                Degistir(dizi, orta, sag, ref yazma);

            return dizi[orta];
        }

        private static void Degistir<T>(T[] dizi, int a, int b, ref long yazma)
        {
            T gecici = dizi[a];
            dizi[a] = dizi[b];
            dizi[b] = gecici;
            yazma += 2;
        }

        private static void ParametreleriDogrula<T>(T[] dizi, int adet, Comparison<T> karsilastir)
        {
            if (dizi == null)
                throw new ArgumentNullException(nameof(dizi));

            if (karsilastir == null)
                throw new ArgumentNullException(nameof(karsilastir));

            if (adet < 0 || adet > dizi.Length)
                throw new ArgumentOutOfRangeException(nameof(adet));
        }

        private static double TickToMs(long gecenTick)
        {
            return (gecenTick * 1000.0) / Stopwatch.Frequency;
        }
    }
}