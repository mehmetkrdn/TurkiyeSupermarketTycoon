using System.Collections.Generic;
using NUnit.Framework;
using Tycoon.Definitions;
using UnityEditor;

namespace Tycoon.Tests
{
    public class CityDataTests
    {
        private static GameDatabase LoadDatabase()
        {
            var db = AssetDatabase.LoadAssetAtPath<GameDatabase>("Assets/_Project/Data/GameDatabase.asset");
            Assert.IsNotNull(db);
            return db;
        }

        [Test]
        public void Plakalar_01den81eKadar_EksiksizOlmali()
        {
            var expected = new List<string>();
            for (int plate = 1; plate <= 81; plate++)
                expected.Add(plate.ToString("00")); // 1 -> "01"

            var actual = new List<string>();
            foreach (var city in LoadDatabase().Cities)
                actual.Add(city.Id);

            CollectionAssert.AreEquivalent(expected, actual);
        }

        [Test]
        public void ToplamNufus_TuikIleAyniOlmali()
        {
            long total = 0;
            foreach (var city in LoadDatabase().Cities)
                total += city.Population;

            Assert.AreEqual(86092168L, total); // TÜİK ADNKS 2025 Türkiye toplamı
        }
    }
}
