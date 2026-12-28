using NUnit.Framework;
using Tycoon.UI;
using UnityEngine;

namespace Tycoon.Tests
{
    public class MapZoomMathTests
    {
        private static readonly Vector2 ViewSize = new Vector2(1920f, 1080f);

        [Test]
        public void ZoomAround_ImlecinAltindakiNoktaYerindeKalir()
        {
            var position = new Vector2(50f, -20f);
            var cursor = new Vector2(300f, 100f);
            Vector2 mapPoint = (cursor - position) / 1f; // imlecin altındaki harita noktası

            Vector2 newPosition = MapZoomMath.ZoomAround(position, cursor, 1f, 2f);

            Vector2 onScreen = newPosition + mapPoint * 2f;
            Assert.AreEqual(cursor.x, onScreen.x, 0.001f);
            Assert.AreEqual(cursor.y, onScreen.y, 0.001f);
        }

        [Test]
        public void Clamp_YakinlasmaYoksa_HaritaOrtadaKalir()
        {
            Vector2 p = MapZoomMath.Clamp(new Vector2(500f, 500f), ViewSize, 1f);
            Assert.AreEqual(0f, p.x, 0.001f);
            Assert.AreEqual(0f, p.y, 0.001f);
        }

        [Test]
        public void Clamp_IkiKatta_YarimEkranKayabilir()
        {
            Vector2 p = MapZoomMath.Clamp(new Vector2(5000f, -5000f), ViewSize, 2f);
            Assert.AreEqual(960f, p.x, 0.001f);
            Assert.AreEqual(-540f, p.y, 0.001f);
        }
    }
}
