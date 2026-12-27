using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using ChronoSnake.Izgara;
using ChronoSnake.Oyun;

public class ChronoSnakePlayModeTests
{
    private GameObject izgaraObj;
    private GameObject yilanObj;
    private GameObject yemObj;
    private GameObject dummyYemPrefab;

    [UnityTearDown]
    public IEnumerator Temizle()
    {
        if (yilanObj != null) Object.Destroy(yilanObj);
        if (yemObj != null) Object.Destroy(yemObj);
        if (dummyYemPrefab != null) Object.Destroy(dummyYemPrefab);
        if (izgaraObj != null) Object.Destroy(izgaraObj);

        yilanObj = null;
        yemObj = null;
        dummyYemPrefab = null;
        izgaraObj = null;

        yield return null;
    }

    private IzgaraYoneticisi IzgaraOlustur()
    {
        izgaraObj = new GameObject("TestIzgara");
        return izgaraObj.AddComponent<IzgaraYoneticisi>();
    }

    private YilanHareketi YilanOlustur(bool camurHazirliktaBekle, float adimSuresi = 0.04f)
    {
        yilanObj = new GameObject("TestYilan");
        yilanObj.SetActive(false);

        var yilan = yilanObj.AddComponent<YilanHareketi>();
        yilan.basPrefabYolu = "";
        yilan.govdePrefabYolu = "";
        yilan.kosePrefabYolu = "";
        yilan.kuyrukPrefabYolu = "";
        yilan.baslangicUzunlugu = 3;
        yilan.adimSuresi = adimSuresi;

        var alan = typeof(YilanHareketi).GetField(
            "camurHazirliktaBekle",
            BindingFlags.NonPublic | BindingFlags.Instance);
        Assert.That(alan, Is.Not.Null, "camurHazirliktaBekle alani bulunamadi.");
        alan.SetValue(yilan, camurHazirliktaBekle);

        yilanObj.SetActive(true);
        return yilan;
    }

    [UnityTest]
    public IEnumerator IzgaraYoneticisi_CamurVeDonusum_Calisir()
    {
        var izgara = IzgaraOlustur();
        yield return null;

        izgara.KareyiAyarla(4, 6, KareTipi.Camur);
        izgara.KareyiAyarla(2, 3, KareTipi.Duvar);

        Assert.That(izgara.CamurMu(4, 6), Is.True);
        Assert.That(izgara.KareMaliyetiGetir(4, 6), Is.EqualTo(izgara.camurMaliyeti));
        Assert.That(izgara.KareMaliyetiGetir(2, 3), Is.EqualTo(float.PositiveInfinity));

        Vector3 dunya = izgara.KareyiDunyaKonumunaCevir(4, 6);
        Assert.That(izgara.DunyaKonumunuKareyeCevir(dunya, out Vector2Int donen), Is.True);
        Assert.That(donen, Is.EqualTo(new Vector2Int(4, 6)));
    }

    [UnityTest]
    public IEnumerator YilanHareketi_HavuzdanBaslarVeHareketSirasindaYeniParcaUretmez()
    {
        IzgaraOlustur();
        var yilan = YilanOlustur(camurHazirliktaBekle: false, adimSuresi: 0.04f);
        yield return null; // Start() calisir

        int baslangicUretilen = yilan.ToplamUretilenParca;
        var baslangicKuyruk = new Vector2Int(8, 7);

        Assert.That(yilan.HavuzdanAlinanSayisi, Is.GreaterThanOrEqualTo(3));
        Assert.That(yilan.HavuzdaBekleyenSayisi, Is.GreaterThan(0));
        Assert.That(yilan.KareYilandaMi(new Vector2Int(10, 7)), Is.True);
        Assert.That(yilan.KareYilandaMi(baslangicKuyruk), Is.True);
        Assert.That(yilan.GeriSarmaHazirMi, Is.False);

        float zamanAsimi = Time.time + 1.0f;
        while (yilan.KareYilandaMi(baslangicKuyruk) && Time.time < zamanAsimi)
            yield return null;

        Assert.That(yilan.OyunBittiMi, Is.False);
        Assert.That(yilan.KareYilandaMi(baslangicKuyruk), Is.False);
        Assert.That(yilan.KareYilandaMi(new Vector2Int(11, 7)), Is.True);
        Assert.That(yilan.ToplamUretilenParca, Is.EqualTo(baslangicUretilen));
    }

    [UnityTest]
    public IEnumerator YilanHareketi_DuvaraCarpinca_OyunBiter()
    {
        var izgara = IzgaraOlustur();
        izgara.KareyiAyarla(11, 7, KareTipi.Duvar);

        var yilan = YilanOlustur(camurHazirliktaBekle: false, adimSuresi: 0.03f);
        yield return null;

        float zamanAsimi = Time.time + 1.0f;
        while (!yilan.OyunBittiMi && Time.time < zamanAsimi)
            yield return null;

        Assert.That(yilan.OyunBittiMi, Is.True);
    }

    [UnityTest]
    public IEnumerator YilanHareketi_TehlikeMesafesinde_GeriSarmaHazirOlur()
    {
        var izgara = IzgaraOlustur();
        izgara.KareyiAyarla(12, 7, KareTipi.Duvar); // Bastan (10,7) 2 kare ileride

        var yilan = YilanOlustur(camurHazirliktaBekle: true, adimSuresi: 0.1f);
        yield return null;

        Assert.That(yilan.OyunBasladiMi, Is.False);
        Assert.That(yilan.KalanGeriSarmaHakki, Is.EqualTo(1));
        Assert.That(yilan.GeriSarmaHazirMi, Is.True);
    }

    [UnityTest]
    public IEnumerator YemYoneticisi_SureliYem_SuresiDoluncaYenilenir()
    {
        var izgara = IzgaraOlustur();

        dummyYemPrefab = new GameObject("DummyAltinPrefab");
        dummyYemPrefab.SetActive(false);
        dummyYemPrefab.AddComponent<SpriteRenderer>();

        yemObj = new GameObject("TestYemYoneticisi");
        yemObj.SetActive(false);

        var yem = yemObj.AddComponent<YemYoneticisi>();
        yem.normalYemHepOlsun = false;
        yem.sabitNormalYemSayisi = 0;
        yem.bonusYuvaSayisi = 1;
        yem.ayniAndaYemSayisi = 1;
        yem.kenarBoslugu = 1;
        yem.altinYemPrefab = dummyYemPrefab;
        yem.altinYemSuresi = 0.15f;
        yem.altinYemAgirligi = 100;
        yem.tersYemAgirligi = 0;
        yem.hizYemAgirligi = 0;
        yem.normalYemAgirligi = 0;

        yemObj.SetActive(true); // Awake() calisir
        yield return null;

        yem.YeniYemOlustur(new bool[izgara.genislik, izgara.yukseklik]);
        Assert.That(yemObj.transform.childCount, Is.EqualTo(1));

        GameObject ilkYem = yemObj.transform.GetChild(0).gameObject;
        float zamanAsimi = Time.time + 1.0f;
        while (ilkYem != null && Time.time < zamanAsimi)
            yield return null;

        Assert.That(ilkYem == null, Is.True, "Suresi dolan yem yok edilmeli.");
        Assert.That(yemObj.transform.childCount, Is.GreaterThanOrEqualTo(1));
    }
}