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
        [SerializeField] private TMP_Text label;
        [SerializeField] private GameObject storeBadge; //yeni eklenen
        [SerializeField] private TMP_Text storeCountText; //yeni eklenen
        private CityDefinition city;
        private Action<CityDefinition> onClicked;

        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(HandleClick);
        }

        public void Setup(CityDefinition city, Action<CityDefinition> onClicked)
        {
            this.city = city;
            this.onClicked = onClicked;
            label.text = city.DisplayName;
            name = $"Pin_{city.Id}"; // Hierarchyde hangi pin hangi şehir kolayca görülsün.
            SetStoreCount(0); // Başlangıçta mağaza sayısını 0 olarak ayarlaR)
        }

        public string CityId => city != null ? city.Id : null;

        public void SetStoreCount(int count)
        {
            storeBadge.SetActive(count > 0);
            storeCountText.text = count.ToString();
        }
        private void HandleClick() => onClicked?.Invoke(city);
    }
}

    /*
    Neden pin, paneli kendisi açmıyor: Pin sadece "bana tıklandı, ben şu şehrim" diyor. Tıklamanın sonucunda ne olacağına (panel açmak, Adım 3'te mağaza açma ekranı) başkası karar 
    veriyor. Böylece pin hiçbir paneli tanımak zorunda kalmıyor
    */