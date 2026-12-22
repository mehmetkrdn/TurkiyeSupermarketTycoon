using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Tycoon.Definitions;
using Tycoon.Simulation;

public class AdvanceDayTests
{
    CityDefinition city;
    StoreTypeDefinition storeType;
    ProductDefinition product;
    GameState state;
    GameSimulation sim;
    string storeId;

    static void Set(Object obj, string field, object value)
    {
        var so = new SerializedObject(obj);
        var p = so.FindProperty(field);
        Assert.IsNotNull(p, "Alan bulunamadı: " + field);
        switch (value)
        {
            case string s: p.stringValue = s; break;
            case int i: p.intValue = i; break;
            case float f: p.floatValue = f; break;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    [SetUp]
    public void Setup()
    {
        city = ScriptableObject.CreateInstance<CityDefinition>();
        Set(city, "id", "99");
        Set(city, "incomeIndex", 1f);
        Set(city, "rentMultiplier", 1f);
        Set(city, "laborCostMultiplier", 1f);

        storeType = ScriptableObject.CreateInstance<StoreTypeDefinition>();
        Set(storeType, "id", "bakkal");
        Set(storeType, "setupCost", 100000f);
        Set(storeType, "monthlyRent", 30000f);
        Set(storeType, "dailyWagePerEmployee", 1000f);
        Set(storeType, "employeeCount", 3);
        Set(storeType, "stockCapacity", 1000);
        Set(storeType, "dailyCustomerCapacity", 100);

        product = ScriptableObject.CreateInstance<ProductDefinition>();
        Set(product, "id", "ekmek");
        Set(product, "purchasePrice", 5f);
        Set(product, "referenceSellPrice", 10f);
        Set(product, "demandPerCustomer", 0.5f);

        state = GameState.CreateNew("Test", 1000000m);
        sim = new GameSimulation(state,
            id => id == city.Id ? city : null,
            id => id == storeType.Id ? storeType : null,
            id => id == product.Id ? product : null);

        sim.OpenStore(city.Id, storeType.Id);
        storeId = state.Company.Stores[0].Id;
    }

    [Test]
    public void Gun_BirArtar()
    {
        int before = state.Day;
        sim.AdvanceDay();
        Assert.AreEqual(before + 1, state.Day);
    }

    [Test]
    public void StokYeterliyse_TalepKadarSatilir()
    {
        sim.BuyStock(storeId, product.Id, 100);
        var report = sim.AdvanceDay();

        var line = report.Stores[0].Lines[0];
        Assert.AreEqual(50, line.UnitsSold);
        Assert.AreEqual(0, line.MissedSales);
        Assert.AreEqual(50, state.Company.Stores[0].FindStock(product.Id).Quantity);
        Assert.AreEqual(500m, report.TotalRevenue);
    }

    [Test]
    public void StokYetmezse_KacanSatisRaporlanir()
    {
        sim.BuyStock(storeId, product.Id, 20);
        var report = sim.AdvanceDay();

        var line = report.Stores[0].Lines[0];
        Assert.AreEqual(20, line.UnitsSold);
        Assert.AreEqual(30, line.MissedSales);
        Assert.AreEqual(0, state.Company.Stores[0].FindStock(product.Id).Quantity);
    }

    [Test]
    public void FiyatCokYuksekse_HicSatilmaz()
    {
        sim.BuyStock(storeId, product.Id, 100);
        sim.SetPrice(storeId, product.Id, 20m);
        var report = sim.AdvanceDay();

        Assert.AreEqual(0, report.Stores[0].Lines[0].UnitsSold);
        Assert.AreEqual(100, state.Company.Stores[0].FindStock(product.Id).Quantity);
    }

    [Test]
    public void Giderler_DogruHesaplanir()
    {
        var report = sim.AdvanceDay();

        Assert.AreEqual(3000m, report.Stores[0].WageCost);
        Assert.AreEqual(1000m, report.Stores[0].RentCost);
    }

    [Test]
    public void Kasa_KarKadarDegisir()
    {
        sim.BuyStock(storeId, product.Id, 100);
        decimal cashBefore = state.Company.Cash;

        var report = sim.AdvanceDay();

        // 500 gelir - 3000 maaş - 1000 kira = -3500
        Assert.AreEqual(-3500m, report.Profit);
        Assert.AreEqual(cashBefore - 3500m, state.Company.Cash);
        Assert.AreEqual(report.CashAfter, state.Company.Cash);
    }
}