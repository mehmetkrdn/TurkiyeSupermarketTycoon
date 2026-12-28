using UnityEngine;

namespace Tycoon.UI
{
    // Yakınlaştırma hesapları. Saf fonksiyonlar, sahne olmadan test edilebilir.
    // Konumlar harita penceresinin ORTASINA göre: (0,0) = pencerenin ortası.
    public static class MapZoomMath
    {
        // "point" noktası ekranda yerinden oynamadan yakınlaştırmak için içeriğin yeni konumu.
        public static Vector2 ZoomAround(Vector2 position, Vector2 point, float oldZoom, float newZoom)
        {
            return point - (point - position) * (newZoom / oldZoom);
        }

        // Harita pencerenin dışına kaçmasın diye konumu sınırlar.
        public static Vector2 Clamp(Vector2 position, Vector2 viewSize, float zoom)
        {
            Vector2 limit = viewSize * ((zoom - 1f) / 2f);
            return new Vector2(
                Mathf.Clamp(position.x, -limit.x, limit.x),
                Mathf.Clamp(position.y, -limit.y, limit.y));
        }
    }
}
