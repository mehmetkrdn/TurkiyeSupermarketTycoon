using System;
using System.Collections.Generic;
using Tycoon.Definitions;
using UnityEngine;

namespace Tycoon.UI
{
    public class MapView : MonoBehaviour
    {
        [SerializeField] private RectTransform pinContainer;
        [SerializeField] private CityPin pinPrefab;
        [Tooltip("Harita görselinin kapsadığı alan. Görseli değiştirirsen burayı da güncelle.")]
        [SerializeField] private GeoBounds bounds = GeoBounds.Turkey;

        // Bir şehre tıklanınca haber verir. Kimin dinlediğini bilmez.
        public event Action<CityDefinition> CitySelected;

        private readonly List<CityPin> pins = new();

        public void Build(IReadOnlyList<CityDefinition> cities)
        {
            Clear();
            foreach (var city in cities)
            {
                if (city == null) continue;

                CityPin pin = Instantiate(pinPrefab, pinContainer);
                Vector2 pos = MapProjection.ToNormalized(city.Latitude, city.Longitude, bounds);

                // Pin'in iki anchor'ını da aynı orana koyuyoruz,
                // böylece pin haritanın o noktasına "çivileniyor".
                var rt = (RectTransform)pin.transform;
                rt.anchorMin = pos;
                rt.anchorMax = pos;
                rt.anchoredPosition = Vector2.zero;

                pin.Setup(city, OnPinClicked);
                pins.Add(pin);
            }
        }

        public void SetStoreCount(string cityId, int count) // Verilen şehir IDsine ait pini bulur ve mağaza sayısını günceller.
        {
            foreach (var pin in pins)
            {
                if (pin.CityId == cityId)
                {
                    pin.SetStoreCount(count);
                    return;
                }
            }
        }

        private void OnPinClicked(CityDefinition city) => CitySelected?.Invoke(city);

        private void Clear()
        {
            foreach (var pin in pins)
                if (pin != null) Destroy(pin.gameObject);
            pins.Clear();
        }
    }
}

/*
 Anchor numarası: uGUI'de anchor, bir objenin ebeveyninin neresine bağlı olduğunu oranla söyler. Anchor'ı (0.18, 0.79) yapıp pozisyonu sıfırlayınca pin, ekran boyutu ne olursa olsun 
haritanın tam o noktasında duruyor. Piksel hesabı yapmaya gerek kalmıyor.
*/