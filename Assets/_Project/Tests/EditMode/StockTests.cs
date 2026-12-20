using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Tycoon.Definitions;
using Tycoon.Simulation;

public class StockTests
{
    private CityDefinition bursa;
    private StoreTypeDefinition mahalle;
    private ProductDefinition sut;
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
        type.FindProperty("stockCapacity").intValue = 100;
        type.ApplyModifiedPropertiesWithoutUndo();

        sut = ScriptableObject.CreateInstance<ProductDefinition>();
        var product = new SerializedObject(sut);
        product.FindProperty("id").stringValue = "sut";
        product.FindProperty("purchasePrice").floatValue = 20f;
        product.FindProperty("referenceSellPrice").floatValue = 30f;
        product.ApplyModifiedPropertiesWithoutUndo();

        var state = GameState.CreateNew("Test Market", 500000m);
        sim = new GameSimulation(state,
            id => id == "16" ? bursa : null,
            id => id == "mahalle" ? mahalle : null,
            id => id == "sut" ? sut : null);

        sim.OpenStore("16", "mahalle");   // M1 açıldı, nakit 390.000
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(bursa);
        Object.DestroyImmediate(mahalle);
        Object.DestroyImmediate(sut);
    }

    private StoreState Store => sim.State.Company.Stores[0];

    [Test]
    public void BuyStock_AddsStockAndDeductsCost()
    {
        var result = sim.BuyStock("M1", "sut", 10);

        Assert.IsTrue(result.Success);
        Assert.AreEqual(200m, result.Cost);                 // 20 x 10
        Assert.AreEqual(389800m, sim.State.Company.Cash);
        Assert.AreEqual(10, Store.FindStock("sut").Quantity);
        Assert.AreEqual(30m, Store.FindStock("sut").SellPrice);
    }

    [Test]
    public void BuyStock_SameProductTwice_AddsUp()
    {
        sim.BuyStock("M1", "sut", 10);
        sim.BuyStock("M1", "sut", 5);

        Assert.AreEqual(1, Store.Stock.Count);
        Assert.AreEqual(15, Store.FindStock("sut").Quantity);
    }

    [Test]
    public void BuyStock_OverCapacity_ChangesNothing()
    {
        var result = sim.BuyStock("M1", "sut", 101);

        Assert.AreEqual(BuyStockError.NotEnoughCapacity, result.Error);
        Assert.AreEqual(390000m, sim.State.Company.Cash);
        Assert.AreEqual(0, Store.Stock.Count);
    }

    [Test]
    public void BuyStock_NotEnoughCash_ChangesNothing()
    {
        sim.State.Company.Cash = 100m;

        var result = sim.BuyStock("M1", "sut", 10);

        Assert.AreEqual(BuyStockError.NotEnoughCash, result.Error);
        Assert.AreEqual(200m, result.Cost);
        Assert.AreEqual(100m, sim.State.Company.Cash);
    }

    [Test]
    public void BuyStock_ZeroQuantity_Fails()
    {
        Assert.AreEqual(BuyStockError.InvalidQuantity, sim.BuyStock("M1", "sut", 0).Error);
    }

    [Test]
    public void SetPrice_ChangesSellPrice()
    {
        sim.BuyStock("M1", "sut", 10);

        var error = sim.SetPrice("M1", "sut", 35m);

        Assert.AreEqual(SetPriceError.None, error);
        Assert.AreEqual(35m, Store.FindStock("sut").SellPrice);
    }

    [Test]
    public void SetPrice_NotStocked_Fails()
    {
        Assert.AreEqual(SetPriceError.ProductNotStocked, sim.SetPrice("M1", "sut", 35m));
    }

    [Test]
    public void SetPrice_ZeroOrNegative_Fails()
    {
        sim.BuyStock("M1", "sut", 10);

        Assert.AreEqual(SetPriceError.InvalidPrice, sim.SetPrice("M1", "sut", 0m));
        Assert.AreEqual(30m, Store.FindStock("sut").SellPrice);
    }
}