using System;
using UnityEngine;

namespace Tycoon.UI
{
    // Harita görselinin kapsadığı coğrafi alan (derece).
    [Serializable]
    public struct GeoBounds
    {
        public float north;
        public float south;
        public float west;
        public float east;

        public GeoBounds(float north, float south, float west, float east)
        {
            this.north = north;
            this.south = south;
            this.west = west;
            this.east = east;
        }

        // "Turkey adm location map.svg" görselinin sınırları (Wikipedia Location map verisi).
        public static readonly GeoBounds Turkey = new GeoBounds(42.5f, 35.5f, 25.4f, 45f);
    }

    public static class MapProjection
    {
        // Sonuç 0..1 arasında: (0,0) haritanın sol alt köşesi, (1,1) sağ üst köşesi.
        public static Vector2 ToNormalized(float latitude, float longitude, GeoBounds b)
        {
            float x = (longitude - b.west) / (b.east - b.west);
            float y = (latitude - b.south) / (b.north - b.south);
            return new Vector2(x, y);
        }
    }
}