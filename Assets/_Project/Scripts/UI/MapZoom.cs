using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Tycoon.UI
{
    // Haritayı sürükleme, fare tekerleği ve iki parmakla yakınlaştırma.
    // MapViewport objesine eklenir, content'in ölçeğini ve konumunu değiştirir.
    public class MapZoom : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IScrollHandler
    {
        [SerializeField] private RectTransform content;
        [SerializeField, Min(1f)] private float maxZoom = 4f;
        [Tooltip("Tekerleğin her adımında yakınlaşma oranı")]
        [SerializeField, Min(1.01f)] private float scrollStep = 1.2f;

        public event Action<float> ZoomChanged;

        private RectTransform view;
        private float zoom = 1f;

        // Ekranda sürüklenen parmaklar: parmak numarası -> ekran konumu
        private readonly Dictionary<int, Vector2> pointers = new();

        private void Awake() => view = (RectTransform)transform;
        private void OnDisable() => pointers.Clear();

        public void OnBeginDrag(PointerEventData e) => pointers[e.pointerId] = e.position;
        public void OnEndDrag(PointerEventData e) => pointers.Remove(e.pointerId);

        public void OnDrag(PointerEventData e)
        {
            if (!pointers.TryGetValue(e.pointerId, out Vector2 previous)) return;
            pointers[e.pointerId] = e.position;

            if (pointers.Count == 1)
            {
                Vector2 delta = ToLocal(e.position, e.pressEventCamera) - ToLocal(previous, e.pressEventCamera);
                MoveTo(content.anchoredPosition + delta);
            }
            else if (pointers.Count == 2)
            {
                Vector2 other = OtherPointer(e.pointerId);
                float before = Vector2.Distance(previous, other);
                float after = Vector2.Distance(e.position, other);
                if (before > 1f)
                    ZoomTo(zoom * after / before, ToLocal((e.position + other) / 2f, e.pressEventCamera));
            }
        }

        public void OnScroll(PointerEventData e)
        {
            if (Mathf.Approximately(e.scrollDelta.y, 0f)) return;
            float factor = e.scrollDelta.y > 0f ? scrollStep : 1f / scrollStep;
            ZoomTo(zoom * factor, ToLocal(e.position, e.enterEventCamera));
        }

        private void ZoomTo(float target, Vector2 point)
        {
            float newZoom = Mathf.Clamp(target, 1f, maxZoom);
            if (Mathf.Approximately(newZoom, zoom)) return;

            Vector2 position = MapZoomMath.ZoomAround(content.anchoredPosition, point, zoom, newZoom);
            zoom = newZoom;
            content.localScale = new Vector3(zoom, zoom, 1f);
            MoveTo(position);
            ZoomChanged?.Invoke(zoom);
        }

        private void MoveTo(Vector2 position) =>
            content.anchoredPosition = MapZoomMath.Clamp(position, view.rect.size, zoom);

        private Vector2 OtherPointer(int id)
        {
            foreach (var pair in pointers)
                if (pair.Key != id) return pair.Value;
            return Vector2.zero;
        }

        // Ekran pikselini, pencerenin ortasına göre konuma çevirir.
        private Vector2 ToLocal(Vector2 screenPoint, Camera cam)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(view, screenPoint, cam, out Vector2 local);
            return local - view.rect.center;
        }
    }
}
