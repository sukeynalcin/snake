using System;
using System.Text;
using NUnit.Framework;
using ChronoSnake.VeriYapilari;

public class KomutGecmisiTests
{
    private sealed class SahteDurum
    {
        public int Deger;
        public readonly StringBuilder Kayit = new StringBuilder();
    }

    private sealed class SahteKomut : IEditorCommand
    {
        private readonly SahteDurum durum;
        private readonly int fark;
        private readonly string etiket;

        public int UygulaSayisi { get; private set; }
        public int GeriAlSayisi { get; private set; }

        public SahteKomut(SahteDurum durum, int fark, string etiket = null)
        {
            this.durum = durum;
            this.fark = fark;
            this.etiket = etiket;
        }

        public void Uygula()
        {
            durum.Deger += fark;
            if (etiket != null)
                durum.Kayit.Append('+').Append(etiket);
            UygulaSayisi++;
        }

        public void GeriAl()
        {
            durum.Deger -= fark;
            if (etiket != null)
                durum.Kayit.Append('-').Append(etiket);
            GeriAlSayisi++;
        }
    }

    [Test]
    public void Baslangicta_BosVeBayraklarDogru()
    {
        var gecmis = new KomutGecmisi(4);

        Assert.That(gecmis.GeriAlSayisi, Is.EqualTo(0));
        Assert.That(gecmis.IleriAlSayisi, Is.EqualTo(0));
        Assert.That(gecmis.GeriAlinabilirMi, Is.False);
        Assert.That(gecmis.IleriAlinabilirMi, Is.False);
        Assert.That(gecmis.KapasiteDoluMu, Is.False);
    }

    [TestCase(0)]
    [TestCase(-5)]
    public void Yapici_GecersizKapasite_HataFirlatir(int kapasite)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new KomutGecmisi(kapasite));
    }

    [Test]
    public void Uygula_NullKomut_FalseDonerVeDurumuBozmaz()
    {
        var durum = new SahteDurum();
        var gecmis = new KomutGecmisi(4);

        Assert.That(gecmis.Uygula(null), Is.False);
        Assert.That(gecmis.GeriAlSayisi, Is.EqualTo(0));
        Assert.That(gecmis.IleriAlSayisi, Is.EqualTo(0));

        gecmis.Uygula(new SahteKomut(durum, 1));
        gecmis.Uygula(new SahteKomut(durum, 2));
        gecmis.GeriAl();

        Assert.That(gecmis.Uygula(null), Is.False);
        Assert.That(durum.Deger, Is.EqualTo(1));
        Assert.That(gecmis.GeriAlSayisi, Is.EqualTo(1));
        Assert.That(gecmis.IleriAlSayisi, Is.EqualTo(1));
    }

    [Test]
    public void Uygula_KomutuCalistirirVeGeriAlYigininaEkler()
    {
        var durum = new SahteDurum();
        var gecmis = new KomutGecmisi(4);
        var komut = new SahteKomut(durum, 5);

        Assert.That(gecmis.Uygula(komut), Is.True);
        Assert.That(durum.Deger, Is.EqualTo(5));
        Assert.That(komut.UygulaSayisi, Is.EqualTo(1));
        Assert.That(komut.GeriAlSayisi, Is.EqualTo(0));
        Assert.That(gecmis.GeriAlSayisi, Is.EqualTo(1));
        Assert.That(gecmis.IleriAlSayisi, Is.EqualTo(0));
        Assert.That(gecmis.GeriAlinabilirMi, Is.True);
        Assert.That(gecmis.IleriAlinabilirMi, Is.False);
    }

    [Test]
    public void GeriAlVeIleriAl_DurumuVeCagriSayilariniKorur()
    {
        var durum = new SahteDurum();
        var gecmis = new KomutGecmisi(5);
        var k1 = new SahteKomut(durum, 1);
        var k2 = new SahteKomut(durum, 10);
        var k3 = new SahteKomut(durum, 100);

        gecmis.Uygula(k1);
        gecmis.Uygula(k2);
        gecmis.Uygula(k3);
        Assert.That(durum.Deger, Is.EqualTo(111));

        Assert.That(gecmis.GeriAl(), Is.True);
        Assert.That(durum.Deger, Is.EqualTo(11));
        Assert.That(k3.GeriAlSayisi, Is.EqualTo(1));
        Assert.That(k2.GeriAlSayisi, Is.EqualTo(0));
        Assert.That(gecmis.GeriAlSayisi, Is.EqualTo(2));
        Assert.That(gecmis.IleriAlSayisi, Is.EqualTo(1));

        Assert.That(gecmis.GeriAl(), Is.True);
        Assert.That(durum.Deger, Is.EqualTo(1));
        Assert.That(k2.GeriAlSayisi, Is.EqualTo(1));
        Assert.That(k1.GeriAlSayisi, Is.EqualTo(0));
        Assert.That(gecmis.GeriAlSayisi, Is.EqualTo(1));
        Assert.That(gecmis.IleriAlSayisi, Is.EqualTo(2));

        Assert.That(gecmis.IleriAl(), Is.True);
        Assert.That(durum.Deger, Is.EqualTo(11));
        Assert.That(k2.UygulaSayisi, Is.EqualTo(2));
        Assert.That(gecmis.GeriAlSayisi, Is.EqualTo(2));
        Assert.That(gecmis.IleriAlSayisi, Is.EqualTo(1));

        Assert.That(gecmis.IleriAl(), Is.True);
        Assert.That(durum.Deger, Is.EqualTo(111));
        Assert.That(k3.UygulaSayisi, Is.EqualTo(2));
        Assert.That(gecmis.GeriAlSayisi, Is.EqualTo(3));
        Assert.That(gecmis.IleriAlSayisi, Is.EqualTo(0));
        Assert.That(gecmis.IleriAlinabilirMi, Is.False);
    }

    [Test]
    public void Uygula_GeriAlSonrasiYeniKomut_IleriAlGecmisiniTemizler()
    {
        var durum = new SahteDurum();
        var gecmis = new KomutGecmisi(5);

        gecmis.Uygula(new SahteKomut(durum, 1));
        gecmis.Uygula(new SahteKomut(durum, 2));
        gecmis.GeriAl();

        Assert.That(gecmis.IleriAlSayisi, Is.EqualTo(1));
        Assert.That(gecmis.IleriAlinabilirMi, Is.True);

        Assert.That(gecmis.Uygula(new SahteKomut(durum, 10)), Is.True);
        Assert.That(durum.Deger, Is.EqualTo(11));
        Assert.That(gecmis.GeriAlSayisi, Is.EqualTo(2));
        Assert.That(gecmis.IleriAlSayisi, Is.EqualTo(0));
        Assert.That(gecmis.IleriAlinabilirMi, Is.False);
        Assert.That(gecmis.IleriAl(), Is.False);
        Assert.That(durum.Deger, Is.EqualTo(11));
    }

    [Test]
    public void Bosken_GeriAlVeIleriAl_FalseDoner()
    {
        var durum = new SahteDurum();
        var gecmis = new KomutGecmisi(2);

        Assert.That(gecmis.GeriAl(), Is.False);
        Assert.That(gecmis.IleriAl(), Is.False);

        gecmis.Uygula(new SahteKomut(durum, 3));
        Assert.That(gecmis.IleriAl(), Is.False);
        Assert.That(gecmis.GeriAl(), Is.True);
        Assert.That(gecmis.GeriAl(), Is.False);
    }

    [Test]
    public void KapasiteDoluyken_UygulaFalseDonerVeKomutuCalistirmaz()
    {
        var durum = new SahteDurum();
        var gecmis = new KomutGecmisi(2);
        var k3 = new SahteKomut(durum, 10);

        Assert.That(gecmis.Uygula(new SahteKomut(durum, 1)), Is.True);
        Assert.That(gecmis.Uygula(new SahteKomut(durum, 2)), Is.True);
        Assert.That(gecmis.KapasiteDoluMu, Is.True);

        Assert.That(gecmis.Uygula(k3), Is.False);
        Assert.That(k3.UygulaSayisi, Is.EqualTo(0));
        Assert.That(durum.Deger, Is.EqualTo(3));
        Assert.That(gecmis.GeriAlSayisi, Is.EqualTo(2));

        Assert.That(gecmis.GeriAl(), Is.True);
        Assert.That(gecmis.KapasiteDoluMu, Is.False);
        Assert.That(gecmis.IleriAlSayisi, Is.EqualTo(1));

        Assert.That(gecmis.Uygula(k3), Is.True);
        Assert.That(k3.UygulaSayisi, Is.EqualTo(1));
        Assert.That(durum.Deger, Is.EqualTo(11));
        Assert.That(gecmis.GeriAlSayisi, Is.EqualTo(2));
        Assert.That(gecmis.IleriAlSayisi, Is.EqualTo(0));
        Assert.That(gecmis.KapasiteDoluMu, Is.True);
    }

    [Test]
    public void KapasiteDoluyken_GeriAlVeIleriAl_TumYiginiTasiyabilir()
    {
        var durum = new SahteDurum();
        var gecmis = new KomutGecmisi(2);

        gecmis.Uygula(new SahteKomut(durum, 1));
        gecmis.Uygula(new SahteKomut(durum, 5));

        Assert.That(gecmis.GeriAl(), Is.True);
        Assert.That(gecmis.GeriAl(), Is.True);
        Assert.That(durum.Deger, Is.EqualTo(0));
        Assert.That(gecmis.GeriAlSayisi, Is.EqualTo(0));
        Assert.That(gecmis.IleriAlSayisi, Is.EqualTo(2));
        Assert.That(gecmis.GeriAlinabilirMi, Is.False);
        Assert.That(gecmis.IleriAlinabilirMi, Is.True);

        Assert.That(gecmis.IleriAl(), Is.True);
        Assert.That(gecmis.IleriAl(), Is.True);
        Assert.That(durum.Deger, Is.EqualTo(6));
        Assert.That(gecmis.GeriAlSayisi, Is.EqualTo(2));
        Assert.That(gecmis.IleriAlSayisi, Is.EqualTo(0));
        Assert.That(gecmis.KapasiteDoluMu, Is.True);
    }

    [Test]
    public void Temizle_HerIkiYiginiSifirlarVeTekrarKullanimaIzinVerir()
    {
        var durum = new SahteDurum();
        var gecmis = new KomutGecmisi(3);

        gecmis.Uygula(new SahteKomut(durum, 1));
        gecmis.Uygula(new SahteKomut(durum, 2));
        gecmis.GeriAl();

        gecmis.Temizle();

        Assert.That(gecmis.GeriAlSayisi, Is.EqualTo(0));
        Assert.That(gecmis.IleriAlSayisi, Is.EqualTo(0));
        Assert.That(gecmis.GeriAlinabilirMi, Is.False);
        Assert.That(gecmis.IleriAlinabilirMi, Is.False);
        Assert.That(gecmis.KapasiteDoluMu, Is.False);
        Assert.That(gecmis.GeriAl(), Is.False);
        Assert.That(gecmis.IleriAl(), Is.False);

        Assert.That(gecmis.Uygula(new SahteKomut(durum, 7)), Is.True);
        Assert.That(durum.Deger, Is.EqualTo(8));
        Assert.That(gecmis.GeriAlSayisi, Is.EqualTo(1));
        Assert.That(gecmis.IleriAlSayisi, Is.EqualTo(0));
    }

    [Test]
    public void SiraTesti_CokluGeriAlVeIleriAl_DogruSiraylaCagirir()
    {
        var durum = new SahteDurum();
        var gecmis = new KomutGecmisi(4);

        gecmis.Uygula(new SahteKomut(durum, 1, "A"));
        gecmis.Uygula(new SahteKomut(durum, 2, "B"));
        gecmis.Uygula(new SahteKomut(durum, 3, "C"));

        gecmis.GeriAl();
        gecmis.GeriAl();
        gecmis.IleriAl();
        gecmis.IleriAl();

        Assert.That(durum.Kayit.ToString(), Is.EqualTo("+A+B+C-C-B+B+C"));
    }
}