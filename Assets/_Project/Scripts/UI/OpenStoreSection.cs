using System;
using System.Collections.Generic;
using TMPro;
using Tycoon.Definitions;
using UnityEngine;
using UnityEngine.UI;

namespace Tycoon.UI
{
    public class OpenStoreSection : MonoBehaviour
    {
        [SerializeField] private TMP_Dropdown storeTypeDropdown;
        [SerializeField] private Button openButton;
        [SerializeField] private TMP_Text resultText;

        // (şehir Id, mağaza tipi Id)
        public event Action<string, string> OpenStoreRequested;

        private readonly List<StoreTypeDefinition> storeTypes = new();
        private CityDefinition currentCity;

        private void Awake() => openButton.onClick.AddListener(OnOpenClicked);
        private void OnDestroy() => openButton.onClick.RemoveListener(OnOpenClicked);

        public void SetStoreTypes(IReadOnlyList<StoreTypeDefinition> types)
        {
            storeTypes.Clear();
            storeTypes.AddRange(types);
        }

        // costOf: seçili şehirde bir mağaza tipinin açılış maliyetini hesaplayan fonksiyon
        public void SetCity(CityDefinition city, Func<StoreTypeDefinition, decimal> costOf)
        {
            currentCity = city;
            resultText.text = "";

            var options = new List<string>();
            foreach (var type in storeTypes)
                options.Add($"{type.DisplayName} ({MoneyFormat.Tl(costOf(type))})");

            storeTypeDropdown.ClearOptions();
            storeTypeDropdown.AddOptions(options);
            storeTypeDropdown.value = 0;
        }

        public void ShowResult(string message, bool success)
        {
            resultText.text = message;
            resultText.color = success ? new Color(0.1f, 0.5f, 0.1f) : new Color(0.75f, 0.1f, 0.1f);
        }

        private void OnOpenClicked()
        {
            if (currentCity == null || storeTypes.Count == 0) return;
            var type = storeTypes[storeTypeDropdown.value];
            OpenStoreRequested?.Invoke(currentCity.Id, type.Id);
        }
    }
}