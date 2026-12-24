using System;

namespace ChronoSnake.VeriYapilari
{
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

        public void BasaEkle(T veri)
        {
            var yeni = new Bogum(veri);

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
            var yeni = new Bogum(veri);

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

            T silinen = Kuyruk.Veri;

            if (Bas == Kuyruk)
            {
                Bas = Kuyruk = null;
            }
            else
            {
                Kuyruk = Kuyruk.Onceki;
                Kuyruk.Sonraki = null;
            }

            Uzunluk--;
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
            Bas = null;
            Kuyruk = null;
            Uzunluk = 0;
        }
    }
}