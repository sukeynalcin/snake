using System;
using NUnit.Framework;
using ChronoSnake.VeriYapilari;

public class YilanGovdeZinciriTests
{
    private static T[] IleriDizi<T>(YilanGovdeZinciri<T> zincir)
    {
        if (zincir.Uzunluk == 0)
        {
            Assert.That(zincir.Bas, Is.Null);
            Assert.That(zincir.Kuyruk, Is.Null);
            return Array.Empty<T>();
        }

        Assert.That(zincir.Bas, Is.Not.Null);
        Assert.That(zincir.Kuyruk, Is.Not.Null);
        Assert.That(zincir.Bas.Onceki, Is.Null);
        Assert.That(zincir.Kuyruk.Sonraki, Is.Null);

        var sonuc = new T[zincir.Uzunluk];
        var bogum = zincir.Bas;

        for (int i = 0; i < sonuc.Length; i++)
        {
            Assert.That(bogum, Is.Not.Null);
            sonuc[i] = bogum.Veri;

            if (i == sonuc.Length - 1)
                Assert.That(bogum, Is.SameAs(zincir.Kuyruk));

            bogum = bogum.Sonraki;
        }

        Assert.That(bogum, Is.Null);
        return sonuc;
    }

    private static T[] GeriDizi<T>(YilanGovdeZinciri<T> zincir)
    {
        var sonuc = new T[zincir.Uzunluk];
        var bogum = zincir.Kuyruk;

        for (int i = 0; i < sonuc.Length; i++)
        {
            Assert.That(bogum, Is.Not.Null);
            sonuc[i] = bogum.Veri;

            if (i == sonuc.Length - 1)
                Assert.That(bogum, Is.SameAs(zincir.Bas));

            bogum = bogum.Onceki;
        }

        Assert.That(bogum, Is.Null);
        return sonuc;
    }

    [Test]
    public void Baslangicta_BosVeUclarNull()
    {
        var zincir = new YilanGovdeZinciri<int>();

        Assert.That(zincir.BosMu, Is.True);
        Assert.That(zincir.Uzunluk, Is.EqualTo(0));
        Assert.That(IleriDizi(zincir), Is.Empty);
        Assert.That(GeriDizi(zincir), Is.Empty);
    }

    [Test]
    public void BasaEkle_BaglantilariVeSirayiKorur()
    {
        var zincir = new YilanGovdeZinciri<int>();
        zincir.BasaEkle(3);
        zincir.BasaEkle(2);
        zincir.BasaEkle(1);

        Assert.That(zincir.BosMu, Is.False);
        Assert.That(zincir.Uzunluk, Is.EqualTo(3));
        Assert.That(IleriDizi(zincir), Is.EqualTo(new[] { 1, 2, 3 }));
        Assert.That(GeriDizi(zincir), Is.EqualTo(new[] { 3, 2, 1 }));
    }

    [Test]
    public void SonaEkle_BaglantilariVeSirayiKorur()
    {
        var zincir = new YilanGovdeZinciri<int>();
        zincir.SonaEkle(10);
        zincir.SonaEkle(20);
        zincir.SonaEkle(30);

        Assert.That(zincir.Uzunluk, Is.EqualTo(3));
        Assert.That(IleriDizi(zincir), Is.EqualTo(new[] { 10, 20, 30 }));
        Assert.That(GeriDizi(zincir), Is.EqualTo(new[] { 30, 20, 10 }));
    }

    [Test]
    public void KuyruktanSil_Bosken_HataFirlatir()
    {
        var zincir = new YilanGovdeZinciri<int>();

        Assert.Throws<InvalidOperationException>(() => zincir.KuyruktanSil());
    }

    [Test]
    public void KuyruktanSil_TekElemaniSilerVeZinciriBosaltir()
    {
        var zincir = new YilanGovdeZinciri<string>();
        zincir.BasaEkle("bas");

        Assert.That(zincir.KuyruktanSil(), Is.EqualTo("bas"));
        Assert.That(zincir.BosMu, Is.True);
        Assert.That(zincir.Uzunluk, Is.EqualTo(0));
        Assert.That(IleriDizi(zincir), Is.Empty);
    }

    [Test]
    public void KuyruktanSil_CokElemanli_GeriBaglantiyiKorur()
    {
        var zincir = new YilanGovdeZinciri<int>();
        zincir.SonaEkle(10);
        zincir.SonaEkle(20);
        zincir.SonaEkle(30);

        Assert.That(zincir.KuyruktanSil(), Is.EqualTo(30));
        Assert.That(IleriDizi(zincir), Is.EqualTo(new[] { 10, 20 }));
        Assert.That(GeriDizi(zincir), Is.EqualTo(new[] { 20, 10 }));

        Assert.That(zincir.KuyruktanSil(), Is.EqualTo(20));
        Assert.That(IleriDizi(zincir), Is.EqualTo(new[] { 10 }));
        Assert.That(GeriDizi(zincir), Is.EqualTo(new[] { 10 }));

        Assert.That(zincir.KuyruktanSil(), Is.EqualTo(10));
        Assert.That(zincir.BosMu, Is.True);
        Assert.That(IleriDizi(zincir), Is.Empty);
    }

    [Test]
    public void TersCevir_BosVeTekElemanli_Bozmaz()
    {
        var zincir = new YilanGovdeZinciri<int>();
        zincir.TersCevir();
        Assert.That(IleriDizi(zincir), Is.Empty);

        zincir.SonaEkle(42);
        zincir.TersCevir();
        Assert.That(IleriDizi(zincir), Is.EqualTo(new[] { 42 }));
        Assert.That(GeriDizi(zincir), Is.EqualTo(new[] { 42 }));
    }

    [Test]
    public void TersCevir_CokElemanli_IleriVeGeriBaglantilariTersineCevirir()
    {
        var zincir = new YilanGovdeZinciri<int>();
        zincir.SonaEkle(1);
        zincir.SonaEkle(2);
        zincir.SonaEkle(3);
        zincir.SonaEkle(4);

        zincir.TersCevir();

        Assert.That(zincir.Bas.Veri, Is.EqualTo(4));
        Assert.That(zincir.Kuyruk.Veri, Is.EqualTo(1));
        Assert.That(IleriDizi(zincir), Is.EqualTo(new[] { 4, 3, 2, 1 }));
        Assert.That(GeriDizi(zincir), Is.EqualTo(new[] { 1, 2, 3, 4 }));
    }

    [Test]
    public void TersCevir_IkiKezCagrilinca_IlkDurumaDoner()
    {
        var zincir = new YilanGovdeZinciri<string>();
        zincir.SonaEkle("a");
        zincir.SonaEkle("b");
        zincir.SonaEkle("c");

        zincir.TersCevir();
        zincir.TersCevir();

        Assert.That(IleriDizi(zincir), Is.EqualTo(new[] { "a", "b", "c" }));
        Assert.That(GeriDizi(zincir), Is.EqualTo(new[] { "c", "b", "a" }));
    }

    [Test]
    public void Temizle_UclariVeUzunluguSifirlar_TekrarKullanilabilir()
    {
        var zincir = new YilanGovdeZinciri<int>();
        zincir.SonaEkle(1);
        zincir.SonaEkle(2);

        zincir.Temizle();

        Assert.That(zincir.BosMu, Is.True);
        Assert.That(zincir.Uzunluk, Is.EqualTo(0));
        Assert.That(IleriDizi(zincir), Is.Empty);

        zincir.BasaEkle(9);
        zincir.SonaEkle(10);
        Assert.That(IleriDizi(zincir), Is.EqualTo(new[] { 9, 10 }));
        Assert.That(GeriDizi(zincir), Is.EqualTo(new[] { 10, 9 }));
    }

    [Test]
    public void KarisikIslemler_EkleSilTersCevir_ButunluguKorur()
    {
        var zincir = new YilanGovdeZinciri<int>();
        zincir.SonaEkle(1);
        zincir.SonaEkle(2);
        zincir.BasaEkle(0);
        zincir.TersCevir();

        Assert.That(zincir.KuyruktanSil(), Is.EqualTo(0));
        zincir.BasaEkle(3);
        zincir.SonaEkle(4);

        Assert.That(IleriDizi(zincir), Is.EqualTo(new[] { 3, 2, 1, 4 }));
        Assert.That(GeriDizi(zincir), Is.EqualTo(new[] { 4, 1, 2, 3 }));
    }
}