using System;
using NUnit.Framework;
using ChronoSnake.VeriYapilari;

public class ArrayStackTests
{
    [Test]
    public void Baslangicta_BosVeKapasiteDogru()
    {
        var yigin = new ArrayStack<int>(4);

        Assert.That(yigin.Kapasite, Is.EqualTo(4));
        Assert.That(yigin.Sayi, Is.EqualTo(0));
        Assert.That(yigin.BosMu, Is.True);
        Assert.That(yigin.DoluMu, Is.False);
    }

    [TestCase(0)]
    [TestCase(-3)]
    public void Yapici_GecersizKapasite_HataFirlatir(int kapasite)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ArrayStack<int>(kapasite));
    }

    [Test]
    public void EkleVeCikar_LifoSirasiniKorur()
    {
        var yigin = new ArrayStack<int>(3);

        Assert.That(yigin.Ekle(1), Is.True);
        Assert.That(yigin.Ekle(2), Is.True);
        Assert.That(yigin.Ekle(3), Is.True);
        Assert.That(yigin.DoluMu, Is.True);

        Assert.That(yigin.Cikar(out int son), Is.True);
        Assert.That(son, Is.EqualTo(3));

        Assert.That(yigin.Cikar(out int orta), Is.True);
        Assert.That(orta, Is.EqualTo(2));

        Assert.That(yigin.Cikar(out int ilk), Is.True);
        Assert.That(ilk, Is.EqualTo(1));

        Assert.That(yigin.BosMu, Is.True);
        Assert.That(yigin.Sayi, Is.EqualTo(0));
    }

    [Test]
    public void Ekle_DoluIkenFalseDonerVeIcerigiBozmaz()
    {
        var yigin = new ArrayStack<int>(2);

        Assert.That(yigin.Ekle(10), Is.True);
        Assert.That(yigin.Ekle(20), Is.True);
        Assert.That(yigin.Ekle(30), Is.False);
        Assert.That(yigin.Sayi, Is.EqualTo(2));

        Assert.That(yigin.Cikar(out int ust), Is.True);
        Assert.That(ust, Is.EqualTo(20));

        Assert.That(yigin.Cikar(out int alt), Is.True);
        Assert.That(alt, Is.EqualTo(10));
    }

    [Test]
    public void Bosken_CikarVeTepeyeBak_FalseVeDefaultDoner()
    {
        var yigin = new ArrayStack<string>(2);

        Assert.That(yigin.TepeyeBak(out string tepe), Is.False);
        Assert.That(tepe, Is.Null);

        Assert.That(yigin.Cikar(out string cikan), Is.False);
        Assert.That(cikan, Is.Null);
    }

    [Test]
    public void TepeyeBak_ElemaniCikarmadanGosterir()
    {
        var yigin = new ArrayStack<int>(2);
        yigin.Ekle(7);
        yigin.Ekle(42);

        Assert.That(yigin.TepeyeBak(out int tepe), Is.True);
        Assert.That(tepe, Is.EqualTo(42));
        Assert.That(yigin.Sayi, Is.EqualTo(2));

        Assert.That(yigin.Cikar(out int cikan), Is.True);
        Assert.That(cikan, Is.EqualTo(42));
    }

    [Test]
    public void Temizle_SayiyiSifirlarVeTekrarKullanimaIzinVerir()
    {
        var yigin = new ArrayStack<string>(3);
        yigin.Ekle("a");
        yigin.Ekle("b");

        yigin.Temizle();

        Assert.That(yigin.Sayi, Is.EqualTo(0));
        Assert.That(yigin.BosMu, Is.True);
        Assert.That(yigin.DoluMu, Is.False);
        Assert.That(yigin.Cikar(out string bos), Is.False);
        Assert.That(bos, Is.Null);

        Assert.That(yigin.Ekle("yeni"), Is.True);
        Assert.That(yigin.Cikar(out string gelen), Is.True);
        Assert.That(gelen, Is.EqualTo("yeni"));
    }
}