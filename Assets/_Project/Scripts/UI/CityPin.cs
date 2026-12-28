using System;
using TMPro;
using Tycoon.Definitions;
using UnityEngine;
using UnityEngine.UI;

namespace Tycoon.UI
{
    [RequireComponent(typeof(Button))]
    public class CityPin : MonoBehaviour
    {
        private const float LabelZoom = 1.6f;            // bu yakınlıktan sonra bütün adlar görünür
        private const int BigCityPopulation = 2000000;   // büyük illerin adı her zaman görünür

        [SerializeField] private TMP_Text label;
        [SerializeField] private GameObject storeBadge;
        [SerializeField] private TMP_Text storeCountText;

        private CityDefinition city;
        private Action<CityDefinition> onClicked;

        public string CityId => city != null ? city.Id : null;

        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(HandleClick);
        }

        public void Setup(CityDefinition city, Action<CityDefinition> onClicked)
        {
            this.city = city;
            this.onClicked = onClicked;
            label.text = city.DisplayName;
            name = $"Pin_{city.Id}"; // Hierarchy'de hangi pin hangi şehir, kolayca görülsün.
            SetStoreCount(0);
        }

        public void SetStoreCount(int count)
        {
            storeBadge.SetActive(count > 0);
            storeCountText.text = count.ToString();
        }

        // Harita büyürken pin de büyümesin diye ölçeği zoom'a bölüyoruz.
        // Ekrandaki boyutu: uzaktan bakınca %60, 2 kat yakınlaşınca %100.
        public void SetZoom(float zoom)
        {
            float screenSize = Mathf.Lerp(0.6f, 1f, zoom - 1f);
            float scale = screenSize / zoom;
            transform.localScale = new Vector3(scale, scale, 1f);

            label.enabled = zoom >= LabelZoom || city.Population >= BigCityPopulation;
        }

        private void HandleClick() => onClicked?.Invoke(city);
    }
}
