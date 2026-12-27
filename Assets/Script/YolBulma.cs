using System;

namespace ChronoSnake.VeriYapilari
{
    public readonly struct IzgaraNoktasi
    {
        public readonly int X;
        public readonly int Y;

        public IzgaraNoktasi(int x, int y)
        {
            X = x;
            Y = y;
        }
    }

    // Saf C# yol bulma (Unity ve System.Collections bagimliligi yok).
    // BFS:      Sabit dizili kuyruk (FIFO) ile en az kareli yolu bulur.
    // Dijkstra: Sabit dizili Min-Heap ile en dusuk maliyetli (camurdan kacinan) yolu bulur.
    public sealed class YolBulma
    {
        private static readonly int[] Dx = { 1, -1, 0, 0 };
        private static readonly int[] Dy = { 0, 0, 1, -1 };

        private readonly int genislik;
        private readonly int yukseklik;
        private readonly int toplam;

        private readonly bool[] ziyaret;
        private readonly int[] onceki;
        private readonly float[] mesafe;
        private readonly int[] tersYol;

        // BFS kuyrugu (FIFO)
        private readonly int[] kuyruk;

        // Dijkstra Min-Heap (tembel silme ile en fazla 4 * V + 1 ekleme)
        private readonly int[] heapDugum;
        private readonly float[] heapOncelik;
        private int heapBoyutu;

        public int MaksYolUzunlugu => toplam;

        public YolBulma(int genislik, int yukseklik)
        {
            if (genislik <= 0)
                throw new ArgumentOutOfRangeException(nameof(genislik));
            if (yukseklik <= 0)
                throw new ArgumentOutOfRangeException(nameof(yukseklik));

            this.genislik = genislik;
            this.yukseklik = yukseklik;
            toplam = genislik * yukseklik;

            ziyaret = new bool[toplam];
            onceki = new int[toplam];
            mesafe = new float[toplam];
            tersYol = new int[toplam];

            kuyruk = new int[toplam];

            int heapKapasite = toplam * 4 + 4;
            heapDugum = new int[heapKapasite];
            heapOncelik = new float[heapKapasite];
        }

        public bool BfsYolBul(
            int basX,
            int basY,
            int hedefX,
            int hedefY,
            Func<int, int, bool> gecilebilirMi,
            Func<int, int, float> maliyetGetir,
            IzgaraNoktasi[] ciktiYolu,
            out int yolUzunlugu,
            out float toplamMaliyet)
        {
            yolUzunlugu = 0;
            toplamMaliyet = 0f;

            if (gecilebilirMi == null)
                throw new ArgumentNullException(nameof(gecilebilirMi));
            if (ciktiYolu == null)
                throw new ArgumentNullException(nameof(ciktiYolu));

            if (!KareGecerliMi(basX, basY) || !KareGecerliMi(hedefX, hedefY))
                return false;

            int basIdx = Indeks(basX, basY);
            int hedefIdx = Indeks(hedefX, hedefY);

            if (basIdx == hedefIdx)
            {
                if (ciktiYolu.Length < 1)
                    return false;

                ciktiYolu[0] = new IzgaraNoktasi(basX, basY);
                yolUzunlugu = 1;
                return true;
            }

            for (int i = 0; i < toplam; i++)
            {
                ziyaret[i] = false;
                onceki[i] = -1;
            }

            int kuyrukBas = 0;
            int kuyrukSon = 0;
            kuyruk[kuyrukSon++] = basIdx;
            ziyaret[basIdx] = true;

            bool bulundu = false;

            while (kuyrukBas < kuyrukSon)
            {
                int mevcut = kuyruk[kuyrukBas++];
                if (mevcut == hedefIdx)
                {
                    bulundu = true;
                    break;
                }

                int mx = mevcut % genislik;
                int my = mevcut / genislik;

                for (int y = 0; y < 4; y++)
                {
                    int nx = mx + Dx[y];
                    int ny = my + Dy[y];
                    if (!KareGecerliMi(nx, ny))
                        continue;

                    int komsu = Indeks(nx, ny);
                    if (ziyaret[komsu])
                        continue;

                    bool hedefKareMi = komsu == hedefIdx;
                    if (!hedefKareMi && !gecilebilirMi(nx, ny))
                        continue;

                    ziyaret[komsu] = true;
                    onceki[komsu] = mevcut;
                    kuyruk[kuyrukSon++] = komsu;
                }
            }

            if (!bulundu)
                return false;

            return YoluCikar(hedefIdx, maliyetGetir, ciktiYolu, out yolUzunlugu, out toplamMaliyet);
        }

        public bool DijkstraYolBul(
            int basX,
            int basY,
            int hedefX,
            int hedefY,
            Func<int, int, bool> gecilebilirMi,
            Func<int, int, float> maliyetGetir,
            IzgaraNoktasi[] ciktiYolu,
            out int yolUzunlugu,
            out float toplamMaliyet)
        {
            yolUzunlugu = 0;
            toplamMaliyet = 0f;

            if (gecilebilirMi == null)
                throw new ArgumentNullException(nameof(gecilebilirMi));
            if (maliyetGetir == null)
                throw new ArgumentNullException(nameof(maliyetGetir));
            if (ciktiYolu == null)
                throw new ArgumentNullException(nameof(ciktiYolu));

            if (!KareGecerliMi(basX, basY) || !KareGecerliMi(hedefX, hedefY))
                return false;

            int basIdx = Indeks(basX, basY);
            int hedefIdx = Indeks(hedefX, hedefY);

            if (basIdx == hedefIdx)
            {
                if (ciktiYolu.Length < 1)
                    return false;

                ciktiYolu[0] = new IzgaraNoktasi(basX, basY);
                yolUzunlugu = 1;
                return true;
            }

            for (int i = 0; i < toplam; i++)
            {
                ziyaret[i] = false;
                mesafe[i] = float.PositiveInfinity;
                onceki[i] = -1;
            }

            heapBoyutu = 0;
            mesafe[basIdx] = 0f;
            HeapEkle(basIdx, 0f);

            bool bulundu = false;

            while (heapBoyutu > 0)
            {
                HeapCikar(out int mevcut, out float mevcutMesafe);
                if (ziyaret[mevcut])
                    continue;

                ziyaret[mevcut] = true;
                if (mevcut == hedefIdx)
                {
                    bulundu = true;
                    break;
                }

                int mx = mevcut % genislik;
                int my = mevcut / genislik;

                for (int y = 0; y < 4; y++)
                {
                    int nx = mx + Dx[y];
                    int ny = my + Dy[y];
                    if (!KareGecerliMi(nx, ny))
                        continue;

                    int komsu = Indeks(nx, ny);
                    if (ziyaret[komsu])
                        continue;

                    bool hedefKareMi = komsu == hedefIdx;
                    if (!hedefKareMi && !gecilebilirMi(nx, ny))
                        continue;

                    float adimMaliyeti = maliyetGetir(nx, ny);
                    if (float.IsInfinity(adimMaliyeti) || float.IsNaN(adimMaliyeti) || adimMaliyeti <= 0f)
                        continue;

                    float yeniMesafe = mevcutMesafe + adimMaliyeti;
                    if (yeniMesafe < mesafe[komsu])
                    {
                        mesafe[komsu] = yeniMesafe;
                        onceki[komsu] = mevcut;
                        HeapEkle(komsu, yeniMesafe);
                    }
                }
            }

            if (!bulundu)
                return false;

            return YoluCikar(hedefIdx, maliyetGetir, ciktiYolu, out yolUzunlugu, out toplamMaliyet);
        }

        private bool YoluCikar(
            int hedefIdx,
            Func<int, int, float> maliyetGetir,
            IzgaraNoktasi[] ciktiYolu,
            out int yolUzunlugu,
            out float toplamMaliyet)
        {
            int adet = 0;
            int iz = hedefIdx;

            while (iz != -1)
            {
                tersYol[adet++] = iz;
                iz = onceki[iz];
            }

            if (adet > ciktiYolu.Length)
            {
                yolUzunlugu = 0;
                toplamMaliyet = 0f;
                return false;
            }

            toplamMaliyet = 0f;
            for (int i = 0; i < adet; i++)
            {
                int idx = tersYol[adet - 1 - i];
                int px = idx % genislik;
                int py = idx / genislik;
                ciktiYolu[i] = new IzgaraNoktasi(px, py);

                if (i > 0 && maliyetGetir != null)
                {
                    float adim = maliyetGetir(px, py);
                    if (!float.IsInfinity(adim) && !float.IsNaN(adim) && adim > 0f)
                        toplamMaliyet += adim;
                }
            }

            yolUzunlugu = adet;
            return true;
        }

        private void HeapEkle(int dugum, float oncelik)
        {
            if (heapBoyutu >= heapDugum.Length)
                return;

            int i = heapBoyutu++;
            heapDugum[i] = dugum;
            heapOncelik[i] = oncelik;

            while (i > 0)
            {
                int ebeveyn = (i - 1) / 2;
                if (heapOncelik[i] < heapOncelik[ebeveyn])
                {
                    HeapDegistir(i, ebeveyn);
                    i = ebeveyn;
                }
                else
                {
                    break;
                }
            }
        }

        private void HeapCikar(out int dugum, out float oncelik)
        {
            dugum = heapDugum[0];
            oncelik = heapOncelik[0];
            heapBoyutu--;

            if (heapBoyutu <= 0)
                return;

            heapDugum[0] = heapDugum[heapBoyutu];
            heapOncelik[0] = heapOncelik[heapBoyutu];

            int i = 0;
            while (true)
            {
                int sol = 2 * i + 1;
                int sag = sol + 1;
                int enKucuk = i;

                if (sol < heapBoyutu && heapOncelik[sol] < heapOncelik[enKucuk])
                    enKucuk = sol;

                if (sag < heapBoyutu && heapOncelik[sag] < heapOncelik[enKucuk])
                    enKucuk = sag;

                if (enKucuk != i)
                {
                    HeapDegistir(i, enKucuk);
                    i = enKucuk;
                }
                else
                {
                    break;
                }
            }
        }

        private void HeapDegistir(int a, int b)
        {
            int geciciDugum = heapDugum[a];
            heapDugum[a] = heapDugum[b];
            heapDugum[b] = geciciDugum;

            float geciciOncelik = heapOncelik[a];
            heapOncelik[a] = heapOncelik[b];
            heapOncelik[b] = geciciOncelik;
        }

        private bool KareGecerliMi(int x, int y)
        {
            return x >= 0 && x < genislik && y >= 0 && y < yukseklik;
        }

        private int Indeks(int x, int y)
        {
            return y * genislik + x;
        }
    }
}