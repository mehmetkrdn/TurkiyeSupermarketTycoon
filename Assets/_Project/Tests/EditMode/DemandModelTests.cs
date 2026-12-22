using NUnit.Framework;
using Tycoon.Simulation;

public class DemandModelTests
{
    [Test]
    public void AdilFiyatta_Carpan1()
    {
        Assert.AreEqual(1f, DemandModel.PriceFactor(10m, 10m, 1f), 0.001f);
    }

    [Test]
    public void YariFiyatta_Carpan1Bucuk()
    {
        Assert.AreEqual(1.5f, DemandModel.PriceFactor(5m, 10m, 1f), 0.001f);
    }

    [Test]
    public void CokUcuzda_Carpan1BucuguGecmez()
    {
        Assert.AreEqual(1.5f, DemandModel.PriceFactor(1m, 10m, 1f), 0.001f);
    }

    [Test]
    public void IkiKatFiyatta_KimseAlmaz()
    {
        Assert.AreEqual(0f, DemandModel.PriceFactor(20m, 10m, 1f), 0.001f);
    }

    [Test]
    public void ZenginSehirde_AdilFiyatYuksek()
    {
        // gelir endeksi 1.2 ise adil fiyat 12 TL
        Assert.AreEqual(1f, DemandModel.PriceFactor(12m, 10m, 1.2f), 0.001f);
    }

    [Test]
    public void Talep_AsagiYuvarlanir()
    {
        // 100 müşteri * 0.25 * 1.5 = 37.5 -> 37
        Assert.AreEqual(37, DemandModel.DailyDemand(100, 0.25f, 1.5f));
    }

    [Test]
    public void FiyatCarpaniSifirsa_TalepSifir()
    {
        Assert.AreEqual(0, DemandModel.DailyDemand(100, 0.5f, 0f));
    }
}