using System;
using NUnit.Framework;
using ChronoSnake.VeriYapilari;

public class ZamanTamponuTests
{
    [Test]
    public void Baslangicta_BosVeKapasiteDogru()
    {
        var tampon = new ZamanTamponu<int>(4);

        Assert.That(tampon.Kapasite, Is.EqualTo(4));
        Assert.That(tampon.Sayi, Is.EqualTo(0));
        Assert.That(tampon.BosMu, Is.True);
        Assert.That(tampon.DoluMu, Is.False);
        Assert.That(tampon.YazilacakIndeks, Is.EqualTo(0));
    }

    [TestCase(0)]
    [TestCase(-4)]
    public void Yapici_GecersizKapasite_HataFirlatir(int kapasite)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ZamanTamponu<int>(kapasite));
    }

    [Test]
    public void SonaEkleVeSondanCikar_SonKayittanGeriyeCikarir()
    {
        var tampon = new ZamanTamponu<int>(4);
        tampon.SonaEkle(10);
        tampon.SonaEkle(20);
        tampon.SonaEkle(30);

        Assert.That(tampon.Sayi, Is.EqualTo(3));
        Assert.That(tampon.YazilacakIndeks, Is.EqualTo(3));

        Assert.That(tampon.SondanCikar(out int c1), Is.True);
        Assert.That(c1, Is.EqualTo(30));

        Assert.That(tampon.SondanCikar(out int c2), Is.True);
        Assert.That(c2, Is.EqualTo(20));

        Assert.That(tampon.SondanCikar(out int c3), Is.True);
        Assert.That(c3, Is.EqualTo(10));

        Assert.That(tampon.BosMu, Is.True);
    }

    [Test]
    public void SonaEkle_KapasiteAsilinca_EnEskiKaydiEzer()
    {
        var tampon = new ZamanTamponu<int>(3);
        tampon.SonaEkle(1);
        tampon.SonaEkle(2);
        tampon.SonaEkle(3);
        Assert.That(tampon.DoluMu, Is.True);

        // 1 ezilir -> [2, 3, 4]
        tampon.SonaEkle(4);
        // 2 ezilir -> [3, 4, 5]
        tampon.SonaEkle(5);

        Assert.That(tampon.Sayi, Is.EqualTo(3));
        Assert.That(tampon.DoluMu, Is.True);

        Assert.That(tampon.EnEskiyeBak(out int enEski), Is.True);
        Assert.That(enEski, Is.EqualTo(3));

        Assert.That(tampon.EnYeniyeBak(out int enYeni), Is.True);
        Assert.That(enYeni, Is.EqualTo(5));

        Assert.That(tampon.BastanCikar(out int b1), Is.True);
        Assert.That(b1, Is.EqualTo(3));
        Assert.That(tampon.BastanCikar(out int b2), Is.True);
        Assert.That(b2, Is.EqualTo(4));
        Assert.That(tampon.BastanCikar(out int b3), Is.True);
        Assert.That(b3, Is.EqualTo(5));
        Assert.That(tampon.BosMu, Is.True);
    }

    [Test]
    public void BasaEkle_KapasiteAsilinca_EnYeniKaydiEzer()
    {
        var tampon = new ZamanTamponu<int>(3);
        tampon.BasaEkle(1); // [1]
        tampon.BasaEkle(2); // [2, 1]
        tampon.BasaEkle(3); // [3, 2, 1]
        Assert.That(tampon.DoluMu, Is.True);

        // 1 ezilir -> [4, 3, 2]
        tampon.BasaEkle(4);

        Assert.That(tampon.Sayi, Is.EqualTo(3));
        Assert.That(tampon.EnEskiyeBak(out int enEski), Is.True);
        Assert.That(enEski, Is.EqualTo(4));
        Assert.That(tampon.EnYeniyeBak(out int enYeni), Is.True);
        Assert.That(enYeni, Is.EqualTo(2));

        Assert.That(tampon.SondanCikar(out int s1), Is.True);
        Assert.That(s1, Is.EqualTo(2));
        Assert.That(tampon.SondanCikar(out int s2), Is.True);
        Assert.That(s2, Is.EqualTo(3));
        Assert.That(tampon.SondanCikar(out int s3), Is.True);
        Assert.That(s3, Is.EqualTo(4));
        Assert.That(tampon.BosMu, Is.True);
    }

    [Test]
    public void BasaEkleVeBastanCikar_SirayiKorur()
    {
        var tampon = new ZamanTamponu<string>(4);
        tampon.BasaEkle("c");
        tampon.BasaEkle("b");
        tampon.BasaEkle("a");

        Assert.That(tampon.BastanCikar(out string x1), Is.True);
        Assert.That(x1, Is.EqualTo("a"));
        Assert.That(tampon.BastanCikar(out string x2), Is.True);
        Assert.That(x2, Is.EqualTo("b"));
        Assert.That(tampon.BastanCikar(out string x3), Is.True);
        Assert.That(x3, Is.EqualTo("c"));
        Assert.That(tampon.BosMu, Is.True);
    }

    [Test]
    public void BastanCikar_BasaSarmaSonrasi_SirayiKorur()
    {
        var tampon = new ZamanTamponu<int>(3);
        tampon.SonaEkle(1);
        tampon.SonaEkle(2);
        tampon.SonaEkle(3);

        Assert.That(tampon.BastanCikar(out int ilk), Is.True);
        Assert.That(ilk, Is.EqualTo(1));

        tampon.SonaEkle(4); // [2, 3, 4], son sarmis olur
        Assert.That(tampon.SondanCikar(out int son), Is.True);
        Assert.That(son, Is.EqualTo(4));

        Assert.That(tampon.BastanCikar(out int orta), Is.True);
        Assert.That(orta, Is.EqualTo(2));
        Assert.That(tampon.BastanCikar(out int kalan), Is.True);
        Assert.That(kalan, Is.EqualTo(3));
        Assert.That(tampon.BosMu, Is.True);
    }

    [Test]
    public void Bosken_CikarVeBakMetotlari_FalseVeDefaultDoner()
    {
        var tampon = new ZamanTamponu<string>(2);

        Assert.That(tampon.SondanCikar(out string s), Is.False);
        Assert.That(s, Is.Null);

        Assert.That(tampon.BastanCikar(out string b), Is.False);
        Assert.That(b, Is.Null);

        Assert.That(tampon.EnEskiyeBak(out string eski), Is.False);
        Assert.That(eski, Is.Null);

        Assert.That(tampon.EnYeniyeBak(out string yeni), Is.False);
        Assert.That(yeni, Is.Null);
    }

    [Test]
    public void EnEskiyeBakVeEnYeniyeBak_DurumuDegistirmez()
    {
        var tampon = new ZamanTamponu<int>(3);
        tampon.SonaEkle(100);
        tampon.SonaEkle(200);

        Assert.That(tampon.EnEskiyeBak(out int eski), Is.True);
        Assert.That(eski, Is.EqualTo(100));
        Assert.That(tampon.EnYeniyeBak(out int yeni), Is.True);
        Assert.That(yeni, Is.EqualTo(200));
        Assert.That(tampon.Sayi, Is.EqualTo(2));
        Assert.That(tampon.YazilacakIndeks, Is.EqualTo(2));
    }

    [Test]
    public void KapasiteBir_EkleEzCikar_DogruCalisir()
    {
        var tampon = new ZamanTamponu<int>(1);
        tampon.SonaEkle(10);
        tampon.SonaEkle(20); // 10'u ezer

        Assert.That(tampon.Sayi, Is.EqualTo(1));
        Assert.That(tampon.EnEskiyeBak(out int e1), Is.True);
        Assert.That(e1, Is.EqualTo(20));
        Assert.That(tampon.EnYeniyeBak(out int y1), Is.True);
        Assert.That(y1, Is.EqualTo(20));

        tampon.BasaEkle(30); // 20'yi ezer
        Assert.That(tampon.SondanCikar(out int cikan), Is.True);
        Assert.That(cikan, Is.EqualTo(30));
        Assert.That(tampon.BosMu, Is.True);
    }

    [Test]
    public void Temizle_DurumuSifirlarVeTekrarKullanimaIzinVerir()
    {
        var tampon = new ZamanTamponu<string>(3);
        tampon.SonaEkle("a");
        tampon.SonaEkle("b");
        tampon.SonaEkle("c");

        tampon.Temizle();

        Assert.That(tampon.Sayi, Is.EqualTo(0));
        Assert.That(tampon.BosMu, Is.True);
        Assert.That(tampon.DoluMu, Is.False);
        Assert.That(tampon.YazilacakIndeks, Is.EqualTo(0));
        Assert.That(tampon.EnEskiyeBak(out string bos), Is.False);
        Assert.That(bos, Is.Null);

        tampon.SonaEkle("yeni");
        Assert.That(tampon.EnEskiyeBak(out string gelen), Is.True);
        Assert.That(gelen, Is.EqualTo("yeni"));
    }

    [Test]
    public void KarisikDequeIslemleri_ButunluguKorur()
    {
        var tampon = new ZamanTamponu<int>(4);
        tampon.SonaEkle(2);  // [2]
        tampon.BasaEkle(1);  // [1, 2]
        tampon.SonaEkle(3);  // [1, 2, 3]
        tampon.BasaEkle(0);  // [0, 1, 2, 3]
        tampon.SonaEkle(4);  // 0 ezilir -> [1, 2, 3, 4]

        Assert.That(tampon.BastanCikar(out int b), Is.True);
        Assert.That(b, Is.EqualTo(1)); // [2, 3, 4]

        tampon.BasaEkle(10); // [10, 2, 3, 4]
        tampon.BasaEkle(20); // 4 ezilir -> [20, 10, 2, 3]

        Assert.That(tampon.SondanCikar(out int s1), Is.True);
        Assert.That(s1, Is.EqualTo(3));
        Assert.That(tampon.SondanCikar(out int s2), Is.True);
        Assert.That(s2, Is.EqualTo(2));
        Assert.That(tampon.BastanCikar(out int b2), Is.True);
        Assert.That(b2, Is.EqualTo(20));
        Assert.That(tampon.BastanCikar(out int b3), Is.True);
        Assert.That(b3, Is.EqualTo(10));
        Assert.That(tampon.BosMu, Is.True);
    }
}