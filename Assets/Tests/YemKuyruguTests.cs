using System;
using NUnit.Framework;
using ChronoSnake.VeriYapilari;

public class YemKuyruguTests
{
    [Test]
    public void Baslangicta_SayiSifir()
    {
        var kuyruk = new YemKuyrugu<int>(4);
        Assert.That(kuyruk.Sayi, Is.EqualTo(0));
    }

    [TestCase(0)]
    [TestCase(-2)]
    public void Yapici_GecersizKapasite_HataFirlatir(int kapasite)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new YemKuyrugu<int>(kapasite));
    }

    [Test]
    public void EkleVeCikar_FifoSirasiniKorur()
    {
        var kuyruk = new YemKuyrugu<string>(4);
        kuyruk.Ekle("elma");
        kuyruk.Ekle("altin");
        kuyruk.Ekle("hiz");

        Assert.That(kuyruk.Sayi, Is.EqualTo(3));
        Assert.That(kuyruk.Cikar(), Is.EqualTo("elma"));
        Assert.That(kuyruk.Cikar(), Is.EqualTo("altin"));
        Assert.That(kuyruk.Cikar(), Is.EqualTo("hiz"));
        Assert.That(kuyruk.Sayi, Is.EqualTo(0));
    }

    [Test]
    public void Ekle_BasaSarmaSonrasi_BuyumeSirayiKorur()
    {
        var kuyruk = new YemKuyrugu<int>(4);
        kuyruk.Ekle(1);
        kuyruk.Ekle(2);
        kuyruk.Ekle(3);

        // bas indeksi ileri tasinir
        Assert.That(kuyruk.Cikar(), Is.EqualTo(1));
        Assert.That(kuyruk.Cikar(), Is.EqualTo(2));

        // Basa sarma + kapasite buyume (4 -> 8)
        for (int i = 4; i <= 7; i++)
            kuyruk.Ekle(i);

        int[] cikanlar = new int[kuyruk.Sayi];
        for (int i = 0; i < cikanlar.Length; i++)
            cikanlar[i] = kuyruk.Cikar();

        Assert.That(cikanlar, Is.EqualTo(new[] { 3, 4, 5, 6, 7 }));
        Assert.That(kuyruk.Sayi, Is.EqualTo(0));
    }

    [Test]
    public void SiradakiniGor_BasaSarmaSonrasi_CikarmadanDogruElemaniDoner()
    {
        var kuyruk = new YemKuyrugu<int>(3);
        kuyruk.Ekle(1);
        kuyruk.Ekle(2);
        kuyruk.Ekle(3);
        Assert.That(kuyruk.Cikar(), Is.EqualTo(1));
        kuyruk.Ekle(4);

        Assert.That(kuyruk.SiradakiniGor(0), Is.EqualTo(2));
        Assert.That(kuyruk.SiradakiniGor(1), Is.EqualTo(3));
        Assert.That(kuyruk.SiradakiniGor(2), Is.EqualTo(4));
        Assert.That(kuyruk.Sayi, Is.EqualTo(3));
    }

    [Test]
    public void Cikar_Bosken_HataFirlatir()
    {
        var kuyruk = new YemKuyrugu<int>(2);
        Assert.Throws<InvalidOperationException>(() => kuyruk.Cikar());
    }

    [TestCase(-1)]
    [TestCase(2)]
    public void SiradakiniGor_GecersizSira_HataFirlatir(int sira)
    {
        var kuyruk = new YemKuyrugu<int>(4);
        kuyruk.Ekle(10);
        kuyruk.Ekle(20);

        Assert.Throws<ArgumentOutOfRangeException>(() => kuyruk.SiradakiniGor(sira));
    }

    [Test]
    public void EkleVeCikar_TekrarlananSarmalarda_DogruCalisir()
    {
        var kuyruk = new YemKuyrugu<int>(3);
        kuyruk.Ekle(0);
        kuyruk.Ekle(1);

        for (int i = 0; i < 10; i++)
        {
            kuyruk.Ekle(i + 2);
            Assert.That(kuyruk.Cikar(), Is.EqualTo(i));
        }

        Assert.That(kuyruk.Sayi, Is.EqualTo(2));
        Assert.That(kuyruk.Cikar(), Is.EqualTo(10));
        Assert.That(kuyruk.Cikar(), Is.EqualTo(11));
        Assert.That(kuyruk.Sayi, Is.EqualTo(0));
    }
}