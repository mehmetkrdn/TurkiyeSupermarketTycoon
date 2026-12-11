using NUnit.Framework;
using Tycoon.Definitions;
using UnityEditor;

namespace Tycoon.Tests
{
    public class GameDatabaseTests
    {
        private const string DatabasePath = "Assets/_Project/Data/GameDatabase.asset";

        private static GameDatabase LoadDatabase()
        {
            var db = AssetDatabase.LoadAssetAtPath<GameDatabase>(DatabasePath);
            Assert.IsNotNull(db, $"GameDatabase bulunamadı: {DatabasePath}");
            return db;
        }

        [Test]
        public void Veritabani_HatasizOlmali()
        {
            var errors = LoadDatabase().Validate();
            // Hata varsa mesajda hepsi alt alta görünsün.
            Assert.IsEmpty(errors, string.Join("\n", errors));
        }

        [Test]
        public void Istanbul_PlakaIleBulunabilmeli()
        {
            var city = LoadDatabase().FindCity("34");
            Assert.IsNotNull(city);
            Assert.AreEqual("İstanbul", city.DisplayName);
        }
    }
}