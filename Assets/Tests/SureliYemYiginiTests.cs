using System;
using NUnit.Framework;
using ChronoSnake.VeriYapilari;

public class SureliYemYiginiTests
{
    [Test]
    public void Baslangicta_BosVeSayiSifir()
    {
        var yigin = new SureliYemYigini<string>(4);

        Assert.That(yigin.Sayi, Is.EqualTo(0));
        Assert.That(yigin.BosMu, Is.True);
    }

    [TestCase(0)]
    [TestCase(-2)]
    public void Yapici_GecersizKapasite_HataFirlatir(int kapasite)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new SureliYemYigini<int>(kapasite));
    }

    [Test]
    public void EkleVeEnKucuguCikar_OncelikSirasinaGoreCikarir()
    {
        var yigin = new SureliYemYigini<string>(4);
        yigin.Ekle("gec", 10f);
        yigin.Ekle("erken", 2f);
        yigin.Ekle("orta", 5f);
        yigin.Ekle("cok_erken", 1.5f);

        Assert.That(yigin.EnKucuguCikar().Veri, Is.EqualTo("cok_erken"));
        Assert.That(yigin.EnKucuguCikar().Veri, Is.EqualTo("erken"));
        Assert.That(yigin.EnKucuguCikar().Veri, Is.EqualTo("orta"));
        Assert.That(yigin.EnKucuguCikar().Veri, Is.EqualTo("gec"));
        Assert.That(yigin.BosMu, Is.True);
    }

    [Test]
    public void EsitOncelikte_GelisSirasiniKorur()
    {
        // Kapasite 3 -> buyume sirasinda da esit oncelik sirasi bozulmamali
        var yigin = new SureliYemYigini<string>(3);
        yigin.Ekle("ilk", 5f);
        yigin.Ekle("erken", 1f);
        yigin.Ekle("ikinci", 5f);
        yigin.Ekle("ucuncu", 5f);
        yigin.Ekle("dorduncu", 5f);

        Assert.That(yigin.EnKucuguCikar().Veri, Is.EqualTo("erken"));
        Assert.That(yigin.EnKucuguCikar().Veri, Is.EqualTo("ilk"));
        Assert.That(yigin.EnKucuguCikar().Veri, Is.EqualTo("ikinci"));
        Assert.That(yigin.EnKucuguCikar().Veri, Is.EqualTo("ucuncu"));
        Assert.That(yigin.EnKucuguCikar().Veri, Is.EqualTo("dorduncu"));
    }

    [Test]
    public void Ekle_KapasiteAsilinca_BuyurVeSirayiKorur()
    {
        var yigin = new SureliYemYigini<int>(2);
        yigin.Ekle(50, 50f);
        yigin.Ekle(20, 20f);
        yigin.Ekle(40, 40f);
        yigin.Ekle(10, 10f);
        yigin.Ekle(30, 30f);

        int[] cikanlar = new int[yigin.Sayi];
        for (int i = 0; i < cikanlar.Length; i++)
            cikanlar[i] = yigin.EnKucuguCikar().Veri;

        Assert.That(cikanlar, Is.EqualTo(new[] { 10, 20, 30, 40, 50 }));
        Assert.That(yigin.Sayi, Is.EqualTo(0));
    }

    [Test]
    public void EnKucugeBak_ElemaniCikarmadanGosterir()
    {
        var yigin = new SureliYemYigini<string>(3);
        yigin.Ekle("yavas", 8f);
        yigin.Ekle("acil", 2.5f);

        var tepe = yigin.EnKucugeBak();
        Assert.That(tepe.Veri, Is.EqualTo("acil"));
        Assert.That(tepe.Oncelik, Is.EqualTo(2.5f));
        Assert.That(yigin.Sayi, Is.EqualTo(2));
        Assert.That(yigin.EnKucuguCikar().Veri, Is.EqualTo("acil"));
    }

    [Test]
    public void Bosken_EnKucugeBakVeCikar_HataFirlatir()
    {
        var yigin = new SureliYemYigini<int>(2);

        Assert.Throws<InvalidOperationException>(() => yigin.EnKucugeBak());
        Assert.Throws<InvalidOperationException>(() => yigin.EnKucuguCikar());
    }

    [Test]
    public void EkleVeCikar_KarisikIslemlerde_MinHeapKuraliniKorur()
    {
        var yigin = new SureliYemYigini<int>(4);
        yigin.Ekle(5, 5f);
        yigin.Ekle(3, 3f);
        yigin.Ekle(8, 8f);
        yigin.Ekle(1, 1f);
        Assert.That(yigin.EnKucuguCikar().Veri, Is.EqualTo(1));

        yigin.Ekle(2, 2f);
        yigin.Ekle(0, 0f);
        yigin.Ekle(7, 7f);
        Assert.That(yigin.EnKucuguCikar().Veri, Is.EqualTo(0));
        Assert.That(yigin.EnKucuguCikar().Veri, Is.EqualTo(2));
        Assert.That(yigin.EnKucuguCikar().Veri, Is.EqualTo(3));

        yigin.Ekle(4, 4f);
        Assert.That(yigin.EnKucuguCikar().Veri, Is.EqualTo(4));
        Assert.That(yigin.EnKucuguCikar().Veri, Is.EqualTo(5));
        Assert.That(yigin.EnKucuguCikar().Veri, Is.EqualTo(7));
        Assert.That(yigin.EnKucuguCikar().Veri, Is.EqualTo(8));
        Assert.That(yigin.BosMu, Is.True);
    }

    [Test]
    public void TekEleman_EkleVeCikar_SonraTekrarKullanilabilir()
    {
        var yigin = new SureliYemYigini<string>(1);
        yigin.Ekle("bir", 3f);
        Assert.That(yigin.EnKucuguCikar().Veri, Is.EqualTo("bir"));
        Assert.That(yigin.BosMu, Is.True);

        yigin.Ekle("iki", 1f);
        Assert.That(yigin.EnKucugeBak().Veri, Is.EqualTo("iki"));
        Assert.That(yigin.Sayi, Is.EqualTo(1));
    }
}