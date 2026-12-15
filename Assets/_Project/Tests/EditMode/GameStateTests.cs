using NUnit.Framework;
using Tycoon.Simulation;

public class GameStateTests
{
    [Test]
    public void CreateNew_SetsCashAndStartsEmpty()
    {
        var state = GameState.CreateNew("Test Market", 1000000m);

        Assert.AreEqual(1, state.Day);
        Assert.AreEqual("Test Market", state.Company.Name);
        Assert.AreEqual(1000000m, state.Company.Cash);
        Assert.AreEqual(0, state.Company.Stores.Count);
    }
}