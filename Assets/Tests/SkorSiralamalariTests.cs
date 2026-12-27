using System;
using NUnit.Framework;
using ChronoSnake.VeriYapilari;

public class SkorSiralamalariTests
{
    private static readonly Comparison<int> ArtanInt = (a, b) => a.CompareTo(b);
    private static readonly Comparison<SkorKaydi> SadeceAzalanSkor = (a, b) => b.Skor.CompareTo(a.Skor);

    [Test]
    public void BosVeTekEleman_TumAlgoritmalar_SifirOlcumDoner()
    {
        var algoritmalar = new[]
        {
            SiralamaAlgoritmasi.InsertionSort,
            SiralamaAlgoritmasi.MergeSort,
            SiralamaAlgoritmasi.QuickSort
        };

        foreach (var algoritma in algoritmalar)
        {
            var bos = Array.Empty<int>();
            var bosOlcum = SkorSiralamalari.Sirala(algoritma, bos, 0, ArtanInt);

            Assert.That(bosOlcum.Algoritma, Is.EqualTo(algoritma));
            Assert.That(bosOlcum.ElemanSayisi, Is.EqualTo(0));
            Assert.That(bosOlcum.KarsilastirmaSayisi, Is.EqualTo(0));
            Assert.That(bosOlcum.YazmaSayisi, Is.EqualTo(0));
            Assert.That(bosOlcum.SureMs, Is.EqualTo(0.0));

            var tek = new[] { 42 };
            var tekOlcum = SkorSiralamalari.Sirala(algoritma, tek, 1, ArtanInt);

            Assert.That(tekOlcum.Algoritma, Is.EqualTo(algoritma));
            Assert.That(tekOlcum.ElemanSayisi, Is.EqualTo(1));
            Assert.That(tekOlcum.KarsilastirmaSayisi, Is.EqualTo(0));
            Assert.That(tekOlcum.YazmaSayisi, Is.EqualTo(0));
            Assert.That(tekOlcum.SureMs, Is.EqualTo(0.0));
            Assert.That(tek[0], Is.EqualTo(42));
        }
    }

    [Test]
    public void ParametreDogrulama_GecersizGirdilerde_HataFirlatir()
    {
        int[] nullDizi = null;
        var gecerli = new int[3];

        Assert.Throws<ArgumentNullException>(() => SkorSiralamalari.InsertionSort(nullDizi, 0, ArtanInt));
        Assert.Throws<ArgumentNullException>(() => SkorSiralamalari.MergeSort(nullDizi, 0, ArtanInt));
        Assert.Throws<ArgumentNullException>(() => SkorSiralamalari.QuickSort(nullDizi, 0, ArtanInt));
        Assert.Throws<ArgumentNullException>(() => SkorSiralamalari.SiraliMi(nullDizi, 0, ArtanInt));

        Assert.Throws<ArgumentNullException>(() => SkorSiralamalari.InsertionSort(gecerli, 3, null));
        Assert.Throws<ArgumentNullException>(() => SkorSiralamalari.MergeSort(gecerli, 3, null));
        Assert.Throws<ArgumentNullException>(() => SkorSiralamalari.QuickSort(gecerli, 3, null));
        Assert.Throws<ArgumentNullException>(() => SkorSiralamalari.SiraliMi(gecerli, 3, null));

        Assert.Throws<ArgumentOutOfRangeException>(() => SkorSiralamalari.InsertionSort(gecerli, -1, ArtanInt));
        Assert.Throws<ArgumentOutOfRangeException>(() => SkorSiralamalari.MergeSort(gecerli, 4, ArtanInt));
        Assert.Throws<ArgumentOutOfRangeException>(() => SkorSiralamalari.QuickSort(gecerli, -2, ArtanInt));
        Assert.Throws<ArgumentOutOfRangeException>(() => SkorSiralamalari.SiraliMi(gecerli, 4, ArtanInt));
    }

    [TestCase(SiralamaAlgoritmasi.InsertionSort)]
    [TestCase(SiralamaAlgoritmasi.MergeSort)]
    [TestCase(SiralamaAlgoritmasi.QuickSort)]
    public void Sirala_KarisikDizi_ArtanSiralar(SiralamaAlgoritmasi algoritma)
    {
        var dizi = new[] { 9, -3, 15, 0, 7, 2, -10, 4 };

        var olcum = SkorSiralamalari.Sirala(algoritma, dizi, dizi.Length, ArtanInt);

        Assert.That(dizi, Is.EqualTo(new[] { -10, -3, 0, 2, 4, 7, 9, 15 }));
        Assert.That(SkorSiralamalari.SiraliMi(dizi, dizi.Length, ArtanInt), Is.True);
        Assert.That(olcum.ElemanSayisi, Is.EqualTo(dizi.Length));
        Assert.That(olcum.KarsilastirmaSayisi, Is.GreaterThan(0));
    }

    [TestCase(SiralamaAlgoritmasi.InsertionSort)]
    [TestCase(SiralamaAlgoritmasi.MergeSort)]
    [TestCase(SiralamaAlgoritmasi.QuickSort)]
    public void Sirala_ZatenSiraliVeTersSiraliVeTekrarli_DogruSiralar(SiralamaAlgoritmasi algoritma)
    {
        var sirali = new[] { 1, 2, 3, 4, 5 };
        SkorSiralamalari.Sirala(algoritma, sirali, sirali.Length, ArtanInt);
        Assert.That(sirali, Is.EqualTo(new[] { 1, 2, 3, 4, 5 }));

        var ters = new[] { 5, 4, 3, 2, 1 };
        SkorSiralamalari.Sirala(algoritma, ters, ters.Length, ArtanInt);
        Assert.That(ters, Is.EqualTo(new[] { 1, 2, 3, 4, 5 }));

        var ayni = new[] { 7, 7, 7, 7, 7 };
        SkorSiralamalari.Sirala(algoritma, ayni, ayni.Length, ArtanInt);
        Assert.That(ayni, Is.EqualTo(new[] { 7, 7, 7, 7, 7 }));

        var tekrarli = new[] { 4, 2, 4, 1, 2, 3, 1 };
        SkorSiralamalari.Sirala(algoritma, tekrarli, tekrarli.Length, ArtanInt);
        Assert.That(tekrarli, Is.EqualTo(new[] { 1, 1, 2, 2, 3, 4, 4 }));
    }

    [TestCase(SiralamaAlgoritmasi.InsertionSort)]
    [TestCase(SiralamaAlgoritmasi.MergeSort)]
    [TestCase(SiralamaAlgoritmasi.QuickSort)]
    public void Sirala_KismiAdet_SadeceIlkBolumuSiralar(SiralamaAlgoritmasi algoritma)
    {
        var dizi = new[] { 9, 3, 7, 1, 99, 88, 77 };

        var olcum = SkorSiralamalari.Sirala(algoritma, dizi, 4, ArtanInt);

        Assert.That(olcum.ElemanSayisi, Is.EqualTo(4));
        Assert.That(dizi, Is.EqualTo(new[] { 1, 3, 7, 9, 99, 88, 77 }));
    }

    [TestCase(SiralamaAlgoritmasi.InsertionSort)]
    [TestCase(SiralamaAlgoritmasi.MergeSort)]
    [TestCase(SiralamaAlgoritmasi.QuickSort)]
    public void Sirala_RastgeleBuyukDizi_DogruVeOlcumluCalisir(SiralamaAlgoritmasi algoritma)
    {
        const int n = 250;
        const int ustSinir = 50;
        var rng = new System.Random(42);
        var dizi = new int[n];
        var beklenenFrekans = new int[ustSinir];

        for (int i = 0; i < n; i++)
        {
            int deger = rng.Next(0, ustSinir);
            dizi[i] = deger;
            beklenenFrekans[deger]++;
        }

        var olcum = SkorSiralamalari.Sirala(algoritma, dizi, n, ArtanInt);

        Assert.That(olcum.Algoritma, Is.EqualTo(algoritma));
        Assert.That(olcum.ElemanSayisi, Is.EqualTo(n));
        Assert.That(olcum.KarsilastirmaSayisi, Is.GreaterThan(0));
        Assert.That(olcum.YazmaSayisi, Is.GreaterThan(0));
        Assert.That(olcum.SureMs, Is.GreaterThanOrEqualTo(0.0));
        Assert.That(SkorSiralamalari.SiraliMi(dizi, n, ArtanInt), Is.True);

        var gercekFrekans = new int[ustSinir];
        for (int i = 0; i < n; i++)
            gercekFrekans[dizi[i]]++;

        Assert.That(gercekFrekans, Is.EqualTo(beklenenFrekans));
    }

    [TestCase(SiralamaAlgoritmasi.InsertionSort)]
    [TestCase(SiralamaAlgoritmasi.MergeSort)]
    [TestCase(SiralamaAlgoritmasi.QuickSort)]
    public void AzalanSkorKarsilastirici_YuksekSkorVeEsitlikteSiraNoUstte(SiralamaAlgoritmasi algoritma)
    {
        var kayitlar = new[]
        {
            new SkorKaydi(100, 3, "uc"),
            new SkorKaydi(250, 5, "en_yuksek"),
            new SkorKaydi(100, 1, "ilk"),
            new SkorKaydi(50,  4, "en_dusuk"),
            new SkorKaydi(100, 2, "iki")
        };

        SkorSiralamalari.Sirala(algoritma, kayitlar, kayitlar.Length, SkorSiralamalari.AzalanSkorKarsilastirici);

        var etiketler = new string[kayitlar.Length];
        for (int i = 0; i < kayitlar.Length; i++)
            etiketler[i] = kayitlar[i].Etiket;

        Assert.That(etiketler, Is.EqualTo(new[] { "en_yuksek", "ilk", "iki", "uc", "en_dusuk" }));
    }

    [TestCase(SiralamaAlgoritmasi.InsertionSort)]
    [TestCase(SiralamaAlgoritmasi.MergeSort)]
    public void KararliAlgoritmalar_SadeceSkorKarsilastirmasinda_EsitKayitSirasiniKorur(SiralamaAlgoritmasi algoritma)
    {
        var kayitlar = new[]
        {
            new SkorKaydi(100, 1, "a1"),
            new SkorKaydi(50,  2, "b1"),
            new SkorKaydi(100, 3, "a2"),
            new SkorKaydi(200, 4, "c1"),
            new SkorKaydi(50,  5, "b2"),
            new SkorKaydi(100, 6, "a3"),
            new SkorKaydi(50,  7, "b3")
        };

        SkorSiralamalari.Sirala(algoritma, kayitlar, kayitlar.Length, SadeceAzalanSkor);

        var etiketler = new string[kayitlar.Length];
        for (int i = 0; i < kayitlar.Length; i++)
            etiketler[i] = kayitlar[i].Etiket;

        Assert.That(etiketler, Is.EqualTo(new[] { "c1", "a1", "a2", "a3", "b1", "b2", "b3" }));
    }

    [Test]
    public void MergeSort_YenidenKullanilabilirTampon_SonucuDogruUretir()
    {
        var dizi = new[] { 12, 4, 9, 1, 7, 3 };
        var buyukTampon = new int[16];
        var olcum1 = SkorSiralamalari.MergeSort(dizi, dizi.Length, ArtanInt, buyukTampon);

        Assert.That(dizi, Is.EqualTo(new[] { 1, 3, 4, 7, 9, 12 }));
        Assert.That(olcum1.ElemanSayisi, Is.EqualTo(6));

        var dizi2 = new[] { 5, 2, 8, 0, 4 };
        var kucukTampon = new int[2];
        var olcum2 = SkorSiralamalari.MergeSort(dizi2, dizi2.Length, ArtanInt, kucukTampon);

        Assert.That(dizi2, Is.EqualTo(new[] { 0, 2, 4, 5, 8 }));
        Assert.That(olcum2.ElemanSayisi, Is.EqualTo(5));
    }

    [Test]
    public void SiraliMi_SiraliVeSirasizDiziyiDogruAyirtEder()
    {
        Assert.That(SkorSiralamalari.SiraliMi(Array.Empty<int>(), 0, ArtanInt), Is.True);
        Assert.That(SkorSiralamalari.SiraliMi(new[] { 5 }, 1, ArtanInt), Is.True);
        Assert.That(SkorSiralamalari.SiraliMi(new[] { 1, 2, 2, 5 }, 4, ArtanInt), Is.True);
        Assert.That(SkorSiralamalari.SiraliMi(new[] { 1, 3, 2, 5 }, 4, ArtanInt), Is.False);
        Assert.That(SkorSiralamalari.SiraliMi(new[] { 1, 2, 9, 0 }, 3, ArtanInt), Is.True);
    }

    [Test]
    public void AlgoritmaAdiGetir_BeklenenIsimleriDoner()
    {
        Assert.That(SkorSiralamalari.AlgoritmaAdiGetir(SiralamaAlgoritmasi.InsertionSort), Is.EqualTo("Insertion Sort"));
        Assert.That(SkorSiralamalari.AlgoritmaAdiGetir(SiralamaAlgoritmasi.MergeSort), Is.EqualTo("Merge Sort"));
        Assert.That(SkorSiralamalari.AlgoritmaAdiGetir(SiralamaAlgoritmasi.QuickSort), Is.EqualTo("Quick Sort"));
    }
}