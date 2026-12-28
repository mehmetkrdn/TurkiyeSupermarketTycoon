using Tycoon.Definitions;
using Tycoon.Simulation;
using Tycoon.UI;
using UnityEngine;

namespace Tycoon.Game
{
    // Composition root: oyunun parçalarını oluşturup birbirine bağlayan tek yer.
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private GameDatabase database;
        [SerializeField] private MapView mapView;
        [SerializeField] private CityInfoPanel cityInfoPanel;
        [SerializeField] private OpenStoreSection openStoreSection;
        [SerializeField] private CashHud cashHud;
        [SerializeField] private StockPanel stockPanel;

        [Header("Yeni oyun")]
        [SerializeField] private string companyName = "Benim Marketim";
        [SerializeField, Min(0)] private long startingCash = 1000000;
        [SerializeField] DayHud dayHud;
        [SerializeField] DailyReportPanel dailyReportPanel;
        [SerializeField] private MapZoom mapZoom;
        private GameSimulation simulation;
        private CityDefinition selectedCity;

        private void Start()
        {
            foreach (string error in database.Validate())
                Debug.LogError(error, database);

            var state = GameState.CreateNew(companyName, startingCash);
            simulation = new GameSimulation(state, database.FindCity, database.FindStoreType, database.FindProduct);
            simulation.CashChanged += cashHud.SetCash;
            simulation.StoreOpened += OnStoreOpened;
            simulation.StockChanged += stockPanel.Refresh;

            cityInfoPanel.Hidden += stockPanel.Hide;
            cityInfoPanel.Hide();

            openStoreSection.SetStoreTypes(database.StoreTypes);
            openStoreSection.OpenStoreRequested += OnOpenStoreRequested;

            stockPanel.Setup(database.Products, database.FindStoreType);
            stockPanel.BuyRequested += OnBuyRequested;
            stockPanel.PriceChangeRequested += OnPriceChangeRequested;
            stockPanel.Hide();

            mapView.CitySelected += OnCitySelected;
            mapZoom.ZoomChanged += mapView.SetZoom;
            mapView.Build(database.Cities);

            cashHud.SetCash(state.Company.Cash);

            dayHud.EndDayClicked += OnEndDayClicked;
            simulation.DayEnded += OnDayEnded;
            dayHud.SetDay(state.Day);
        }

        private void OnCitySelected(CityDefinition city)
        {
            selectedCity = city;
            cityInfoPanel.Show(city);
            openStoreSection.SetCity(city, type => GameSimulation.CalculateOpeningCost(type, city));
            stockPanel.ShowCity(city.Id, simulation.State.Company.Stores);
        }

        private void OnOpenStoreRequested(string cityId, string storeTypeId)
        {
            var result = simulation.OpenStore(cityId, storeTypeId);
            openStoreSection.ShowResult(Describe(result), result.Success);
        }

        private void OnStoreOpened(StoreState store)
        {
            int count = simulation.State.Company.CountStoresInCity(store.CityId);
            mapView.SetStoreCount(store.CityId, count);

            // Açık olan şehirde yeni mağaza açıldıysa stok panelini de güncelle
            if (selectedCity != null && selectedCity.Id == store.CityId)
                stockPanel.ShowCity(store.CityId, simulation.State.Company.Stores);
        }

        private void OnBuyRequested(string storeId, string productId, int quantity)
        {
            var result = simulation.BuyStock(storeId, productId, quantity);
            stockPanel.ShowResult(Describe(result, quantity), result.Success);
        }

        private void OnPriceChangeRequested(string storeId, string productId, decimal price)
        {
            var error = simulation.SetPrice(storeId, productId, price);
            stockPanel.ShowResult(Describe(error), error == SetPriceError.None);
            if (error != SetPriceError.None)
                stockPanel.Refresh(simulation.FindStore(storeId));   // kutuyu eski fiyata döndür
        }

        private static string Describe(OpenStoreResult result) => result.Error switch
        {
            OpenStoreError.None => $"Mağaza açıldı ({result.Store.Id}). Maliyet: {MoneyFormat.Tl(result.Cost)}",
            OpenStoreError.NotEnoughCash => $"Yetersiz bakiye. Gereken: {MoneyFormat.Tl(result.Cost)}",
            OpenStoreError.UnknownCity => "Şehir bulunamadı.",
            OpenStoreError.UnknownStoreType => "Mağaza tipi bulunamadı.",
            _ => "Bilinmeyen hata."
        };

        private static string Describe(BuyStockResult result, int quantity) => result.Error switch
        {
            BuyStockError.None => $"{quantity} adet alındı. Maliyet: {MoneyFormat.TlKurus(result.Cost)}",
            BuyStockError.NotEnoughCash => $"Yetersiz bakiye. Gereken: {MoneyFormat.TlKurus(result.Cost)}",
            BuyStockError.NotEnoughCapacity => "Rafta yer yok.",
            BuyStockError.InvalidQuantity => "Geçersiz adet.",
            BuyStockError.UnknownStore => "Mağaza bulunamadı.",
            BuyStockError.UnknownProduct => "Ürün bulunamadı.",
            _ => "Bilinmeyen hata."
        };

        private static string Describe(SetPriceError error) => error switch
        {
            SetPriceError.None => "Fiyat güncellendi.",
            SetPriceError.ProductNotStocked => "Önce bu üründen stok al.",
            SetPriceError.InvalidPrice => "Fiyat 0'dan büyük olmalı.",
            SetPriceError.UnknownStore => "Mağaza bulunamadı.",
            _ => "Bilinmeyen hata."
        };

        private void OnDestroy()
        {
            if (mapView != null) mapView.CitySelected -= OnCitySelected;
            if (openStoreSection != null) openStoreSection.OpenStoreRequested -= OnOpenStoreRequested;
            if (cityInfoPanel != null) cityInfoPanel.Hidden -= stockPanel.Hide;
            if (stockPanel != null)
            {
                stockPanel.BuyRequested -= OnBuyRequested;
                stockPanel.PriceChangeRequested -= OnPriceChangeRequested;
            }
            if (simulation != null)
            {
                simulation.CashChanged -= cashHud.SetCash;
                simulation.StoreOpened -= OnStoreOpened;
                simulation.StockChanged -= stockPanel.Refresh;
                simulation.DayEnded -= OnDayEnded;
            }
            if (dayHud != null) dayHud.EndDayClicked -= OnEndDayClicked;
            if (mapZoom != null) mapZoom.ZoomChanged -= mapView.SetZoom;
        }
        void OnEndDayClicked()
        {
            simulation.AdvanceDay();
        }

        void OnDayEnded(DailyReport report)
        {
            dayHud.SetDay(simulation.State.Day);
            dailyReportPanel.Show(report,
                id => database.FindCity(id)?.DisplayName ?? id,
                id => database.FindProduct(id)?.DisplayName ?? id);
        }
    }
}

//parametreye göre describe fonksiyonu çağrılır overload işlemi.