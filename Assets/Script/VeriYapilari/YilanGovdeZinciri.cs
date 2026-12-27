using System;

namespace ChronoSnake.VeriYapilari
{
    // Cift yonlu bagli liste (Doubly Linked List) + dahili dugum havuzu (freelist).
    // BasaEkle, SonaEkle, KuyruktanSil: O(1) | TersCevir, Temizle: O(Uzunluk).
    // KuyruktanSil veya Temizle ile cikan dugumler yeniden kullanilarak oyun ici Zero-GC saglanir.
    public sealed class YilanGovdeZinciri<T>
    {
        public sealed class Bogum
        {
            public T Veri;
            public Bogum Onceki;
            public Bogum Sonraki;

            public Bogum(T veri)
            {
                Veri = veri;
            }
        }

        public Bogum Bas { get; private set; }
        public Bogum Kuyruk { get; private set; }
        public int Uzunluk { get; private set; }

        public bool BosMu => Uzunluk == 0;

        // Cikarilan dugumlerin yeniden kullanimi icin tek yonlu serbest liste basi
        private Bogum havuzBasi;

        public void BasaEkle(T veri)
        {
            Bogum yeni = BogumAl(veri);

            if (Bas == null)
            {
                Bas = Kuyruk = yeni;
            }
            else
            {
                yeni.Sonraki = Bas;
                Bas.Onceki = yeni;
                Bas = yeni;
            }

            Uzunluk++;
        }

        public void SonaEkle(T veri)
        {
            Bogum yeni = BogumAl(veri);

            if (Kuyruk == null)
            {
                Bas = Kuyruk = yeni;
            }
            else
            {
                yeni.Onceki = Kuyruk;
                Kuyruk.Sonraki = yeni;
                Kuyruk = yeni;
            }

            Uzunluk++;
        }

        public T KuyruktanSil()
        {
            if (Kuyruk == null)
                throw new InvalidOperationException("Zincir bos, KuyruktanSil yapilamaz.");

            Bogum silinecek = Kuyruk;
            T silinen = silinecek.Veri;

            if (Bas == Kuyruk)
            {
                Bas = Kuyruk = null;
            }
            else
            {
                Kuyruk = silinecek.Onceki;
                Kuyruk.Sonraki = null;
            }

            Uzunluk--;
            HavuzaBirak(silinecek);
            return silinen;
        }

        public void TersCevir()
        {
            if (Uzunluk <= 1)
                return;

            Bogum suAnki = Bas;
            Bogum gecici = null;

            while (suAnki != null)
            {
                gecici = suAnki.Onceki;
                suAnki.Onceki = suAnki.Sonraki;
                suAnki.Sonraki = gecici;
                suAnki = suAnki.Onceki;
            }

            gecici = Bas;
            Bas = Kuyruk;
            Kuyruk = gecici;
        }

        public void Temizle()
        {
            Bogum suAnki = Bas;
            while (suAnki != null)
            {
                Bogum sonraki = suAnki.Sonraki;
                HavuzaBirak(suAnki);
                suAnki = sonraki;
            }

            Bas = null;
            Kuyruk = null;
            Uzunluk = 0;
        }

        private Bogum BogumAl(T veri)
        {
            if (havuzBasi != null)
            {
                Bogum bogum = havuzBasi;
                havuzBasi = bogum.Sonraki;
                bogum.Veri = veri;
                bogum.Onceki = null;
                bogum.Sonraki = null;
                return bogum;
            }

            return new Bogum(veri);
        }

        private void HavuzaBirak(Bogum bogum)
        {
            bogum.Veri = default;
            bogum.Onceki = null;
            bogum.Sonraki = havuzBasi;
            havuzBasi = bogum;
        }
    }
}