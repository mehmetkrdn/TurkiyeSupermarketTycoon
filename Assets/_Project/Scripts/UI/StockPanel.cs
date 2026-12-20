using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Globalization;
using TMPro;
using Tycoon.Definitions;
using Tycoon.Simulation;
using UnityEngine;

namespace Tycoon.UI
{
    public class StockPanel : MonoBehaviour
    {
        private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

        [SerializeField] private TMP_Dropdown storeDropdown;
        [SerializeField] private TMP_Text capacityText;
        [SerializeField] private RectTransform rowContainer;
        [SerializeField] private ProductRow rowPrefab;
        [SerializeField] private TMP_Text resultText;

        public event Action<string, string, int> BuyRequested;              // mağaza Id, ürün Id, adet
        public event Action<string, string, decimal> PriceChangeRequested;  // mağaza Id, ürün Id, fiyat

        private readonly List<ProductRow> rows = new();
        private readonly List<StoreState> cityStores = new();
        private Func<string, StoreTypeDefinition> findStoreType;
        private StoreState currentStore;

        private void Awake() => storeDropdown.onValueChanged.AddListener(OnStoreChosen);

        // Oyun başında bir kez: her ürün için bir satır oluşturur.
        public void Setup(IReadOnlyList<ProductDefinition> products, Func<string, StoreTypeDefinition> findStoreType)
        {
            this.findStoreType = findStoreType;
            foreach (var product in products)
            {
                if (product == null) continue;
                ProductRow row = Instantiate(rowPrefab, rowContainer);
                row.Setup(product);
                row.BuyClicked += OnBuyClicked;
                row.PriceEntered += OnPriceEntered;
                rows.Add(row);
            }
        }

        // Şehir seçilince: o şehirde mağaza yoksa panel kapanır.
        public void ShowCity(string cityId, IReadOnlyList<StoreState> allStores)
        {
            cityStores.Clear();
            foreach (var store in allStores)
                if (store.CityId == cityId) cityStores.Add(store);

            if (cityStores.Count == 0)
            {
                Hide();
                return;
            }

            var options = new List<string>();
            foreach (var store in cityStores)
            {
                var type = findStoreType(store.StoreTypeId);
                options.Add($"{store.Id} - {(type != null ? type.DisplayName : store.StoreTypeId)}");
            }
            storeDropdown.ClearOptions();
            storeDropdown.AddOptions(options);
            storeDropdown.SetValueWithoutNotify(0);
            storeDropdown.RefreshShownValue();

            resultText.text = "";
            gameObject.SetActive(true);
            Select(cityStores[0]);
        }

        // Simulation'ın StockChanged event'i buraya bağlanacak.
        public void Refresh(StoreState store)
        {
            if (store == null || store != currentStore) return;

            var type = findStoreType(store.StoreTypeId);
            int capacity = type != null ? type.StockCapacity : 0;
            capacityText.text = $"Raf: {store.TotalUnits} / {capacity}";

            foreach (var row in rows)
                row.Refresh(store.FindStock(row.Product.Id));
        }

        public void ShowResult(string message, bool success)
        {
            resultText.text = message;
            resultText.color = success ? new Color(0.1f, 0.5f, 0.1f) : new Color(0.75f, 0.1f, 0.1f);
        }

        public void Hide()
        {
            currentStore = null;
            gameObject.SetActive(false);
        }

        private void Select(StoreState store)
        {
            currentStore = store;
            Refresh(store);
        }

        private void OnStoreChosen(int index)
        {
            if (index < 0 || index >= cityStores.Count) return;
            resultText.text = "";
            Select(cityStores[index]);
        }

        private void OnBuyClicked(ProductDefinition product)
        {
            if (currentStore == null) return;
            BuyRequested?.Invoke(currentStore.Id, product.Id, ProductRow.BuyAmount);
        }

        private void OnPriceEntered(ProductDefinition product, string text)
        {
            if (currentStore == null) return;

            // "35,5" ve "35.5" ikisi de kabul edilsin diye noktayı virgüle çeviriyoruz.
            string normalized = text.Trim().Replace('.', ',');
            if (!decimal.TryParse(normalized, NumberStyles.Number, Turkish, out decimal price))
            {
                ShowResult("Geçersiz fiyat.", false);
                Refresh(currentStore);   // kutuyu eski fiyata geri döndür
                return;
            }
            PriceChangeRequested?.Invoke(currentStore.Id, product.Id, price);
        }
    }
}

//Simulation hangi mağazanın stoğu değişirse onu gönderiyor. Panel başka bir mağazayı gösteriyorsa ekranı yenilemeye gerek yok.