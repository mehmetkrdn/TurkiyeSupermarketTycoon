using NUnit.Framework;
using Tycoon.Simulation;

public class StoreStockTests
{
    [Test]
    public void NewStore_HasEmptyStock()
    {
        var store = new StoreState("M1", "16", "mahalle", 1);

        Assert.AreEqual(0, store.Stock.Count);
        Assert.AreEqual(0, store.TotalUnits);
        Assert.IsNull(store.FindStock("sut"));
    }

    [Test]
    public void TotalUnits_SumsAllProducts()
    {
        var store = new StoreState("M1", "16", "mahalle", 1);
        store.Stock.Add(new StockItem("sut", 20, 30m));
        store.Stock.Add(new StockItem("ekmek", 15, 10m));

        Assert.AreEqual(35, store.TotalUnits);
        Assert.AreEqual(20, store.FindStock("sut").Quantity);
    }
}