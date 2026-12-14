using NUnit.Framework;
using Tycoon.Definitions;
using Tycoon.UI;
using UnityEditor;
using UnityEngine;

namespace Tycoon.Tests
{
    public class MapProjectionTests
    {
        [Test]
        public void KuzeybatiKosesi_SolUsteDusmeli()
        {
            Vector2 p = MapProjection.ToNormalized(42.5f, 25.4f, GeoBounds.Turkey);
            Assert.AreEqual(0f, p.x, 0.0001f);
            Assert.AreEqual(1f, p.y, 0.0001f);
        }

        [Test]
        public void TumSehirler_HaritaIcindeOlmali()
        {
            var db = AssetDatabase.LoadAssetAtPath<GameDatabase>("Assets/_Project/Data/GameDatabase.asset");
            Assert.IsNotNull(db);

            foreach (var city in db.Cities)
            {
                Vector2 p = MapProjection.ToNormalized(city.Latitude, city.Longitude, GeoBounds.Turkey);
                Assert.That(p.x, Is.InRange(0f, 1f), $"{city.DisplayName} haritanın dışında (boylam?)");
                Assert.That(p.y, Is.InRange(0f, 1f), $"{city.DisplayName} haritanın dışında (enlem?)");
            }
        }
    }
}