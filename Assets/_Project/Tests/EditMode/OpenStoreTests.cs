using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Tycoon.Definitions;
using Tycoon.Simulation;

public class OpenStoreTests
{
    private CityDefinition bursa;
    private StoreTypeDefinition mahalle;
    private GameSimulation sim;

    [SetUp]
    public void SetUp()
    {
        bursa = ScriptableObject.CreateInstance<CityDefinition>();
        var city = new SerializedObject(bursa);
        city.FindProperty("id").stringValue = "16";
        city.FindProperty("rentMultiplier").floatValue = 1.1f;
        city.ApplyModifiedPropertiesWithoutUndo();

        mahalle = ScriptableObject.CreateInstance<StoreTypeDefinition>();
        var type = new SerializedObject(mahalle);
        type.FindProperty("id").stringValue = "mahalle";
        type.FindProperty("setupCost").floatValue = 100000f;
        type.ApplyModifiedPropertiesWithoutUndo();

        var state = GameState.CreateNew("Test Market", 500000m);
        sim = new GameSimulation(state,
            id => id == "16" ? bursa : null,
            id => id == "mahalle" ? mahalle : null,
            id => null);   // bu testlerde ürün gerekmiyor
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(bursa);
        Object.DestroyImmediate(mahalle);
    }

    [Test]
    public void OpenStore_WithEnoughCash_AddsStoreAndDeductsCost()
    {
        var result = sim.OpenStore("16", "mahalle");

        Assert.IsTrue(result.Success);
        Assert.AreEqual(110000m, result.Cost);              // 100.000 x 1,1
        Assert.AreEqual(390000m, sim.State.Company.Cash);   // 500.000 - 110.000
        Assert.AreEqual(1, sim.State.Company.Stores.Count);
        Assert.AreEqual("16", sim.State.Company.Stores[0].CityId);
        Assert.AreEqual("M1", sim.State.Company.Stores[0].Id);
    }

    [Test]
    public void OpenStore_NotEnoughCash_ChangesNothing()
    {
        sim.State.Company.Cash = 50000m;

        var result = sim.OpenStore("16", "mahalle");

        Assert.AreEqual(OpenStoreError.NotEnoughCash, result.Error);
        Assert.AreEqual(50000m, sim.State.Company.Cash);
        Assert.AreEqual(0, sim.State.Company.Stores.Count);
    }

    [Test]
    public void OpenStore_UnknownCity_Fails()
    {
        var result = sim.OpenStore("99", "mahalle");

        Assert.AreEqual(OpenStoreError.UnknownCity, result.Error);
    }

    [Test]
    public void OpenStore_Success_FiresEvents()
    {
        StoreState openedStore = null;
        decimal? newCash = null;
        sim.StoreOpened += s => openedStore = s;
        sim.CashChanged += c => newCash = c;

        sim.OpenStore("16", "mahalle");

        Assert.IsNotNull(openedStore);
        Assert.AreEqual(390000m, newCash);
    }
}