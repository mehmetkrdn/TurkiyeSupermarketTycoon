using System.IO;
using NUnit.Framework;
using Tycoon.Save;
using Tycoon.Simulation;

namespace Tycoon.Tests
{
    public class SaveTests
    {
        private string folder;
        private string path;

        [SetUp]
        public void SetUp()
        {
            folder = Path.Combine(Path.GetTempPath(), "TycoonSaveTests");
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
            Directory.CreateDirectory(folder);
            path = Path.Combine(folder, "save.json");
        }

        [TearDown]
        public void TearDown() => Directory.Delete(folder, true);

        private static GameState CreateState()
        {
            var state = GameState.CreateNew("Şahin Market", 1234567890123.45m);
            state.Day = 12;
            state.Company.NextStoreNumber = 3;
            var store = new StoreState("M2", "06", "mahalle", 4);
            store.Stock.Add(new StockItem("sut", 25, 38.90m));
            store.Stock.Add(new StockItem("ekmek", 0, 13.10m)); // bitmiş ürün, fiyatı korunmalı
            state.Company.Stores.Add(store);
            return state;
        }

        private static void AssertSame(GameState loaded)
        {
            Assert.AreEqual(12, loaded.Day);
            Assert.AreEqual("Şahin Market", loaded.Company.Name);
            Assert.AreEqual(1234567890123.45m, loaded.Company.Cash);
            Assert.AreEqual(3, loaded.Company.NextStoreNumber);
            Assert.AreEqual(1, loaded.Company.Stores.Count);

            var store = loaded.Company.Stores[0];
            Assert.AreEqual("M2", store.Id);
            Assert.AreEqual("06", store.CityId); // baştaki sıfır kaybolmamalı
            Assert.AreEqual("mahalle", store.StoreTypeId);
            Assert.AreEqual(4, store.OpenedDay);
            Assert.AreEqual(2, store.Stock.Count);
            Assert.AreEqual(25, store.FindStock("sut").Quantity);
            Assert.AreEqual(38.90m, store.FindStock("sut").SellPrice);
            Assert.AreEqual(13.10m, store.FindStock("ekmek").SellPrice);
        }

        [Test]
        public void KaydetVeYukle_HerSeyAyniKalir()
        {
            var file = new SaveFile(path);
            file.Save(CreateState());

            Assert.IsTrue(file.TryLoad(out GameState loaded, out string error), error);
            AssertSame(loaded);
        }

        [Test]
        public void HesaplananDegerler_DosyayaYazilmaz()
        {
            StringAssert.DoesNotContain("TotalUnits", SaveSerializer.ToJson(CreateState()));
        }

        [Test]
        public void KayitBozuksa_YedektenYuklenir()
        {
            var file = new SaveFile(path);
            file.Save(CreateState());
            file.Save(CreateState()); // ikinci kayıtta ilki yedek olur
            File.WriteAllText(path, "{ yarım kalmış");

            Assert.IsTrue(file.TryLoad(out GameState loaded, out string error), error);
            AssertSame(loaded);
        }

        [TestCase("")]
        [TestCase("{}")]
        [TestCase("{ yarım kalmış")]
        [TestCase("{\"Version\": 999, \"State\": {\"Company\": {\"Stores\": []}}}")]
        public void OkunamayanKayit_HataFirlatmazFalseDoner(string json)
        {
            Assert.IsFalse(SaveSerializer.TryFromJson(json, out GameState state, out string error));
            Assert.IsNull(state);
            Assert.IsNotEmpty(error);
        }

        [Test]
        public void KayitYoksa_YuklemeFalseDoner()
        {
            var file = new SaveFile(path);
            Assert.IsFalse(file.Exists);
            Assert.IsFalse(file.TryLoad(out _, out _));
        }

        [Test]
        public void KenaraKoyulanKayit_Silinmez()
        {
            File.WriteAllText(path, "{ bozuk");
            var file = new SaveFile(path);
            file.SetAside();

            Assert.IsFalse(file.Exists);
            Assert.AreEqual("{ bozuk", File.ReadAllText(path + ".okunamadi"));
        }
    }
}
