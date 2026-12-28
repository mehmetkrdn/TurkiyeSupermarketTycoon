using System;
using System.IO;
using Tycoon.Definitions;
using Tycoon.Save;
using Tycoon.Simulation;
using Tycoon.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Tycoon.Game
{
    // Composition root: oyunun parçalarını oluşturup birbirine bağlayan tek yer.
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private GameDatabase database;
        [SerializeField] private MapView mapView;
        [SerializeField] private MapZoom mapZoom;
        [SerializeField] private CityInfoPanel cityInfoPanel;
        [SerializeField] private OpenStoreSection openStoreSection;
        [SerializeField] private CashHud cashHud;
        [SerializeField] private StockPanel stockPanel;
        [SerializeField] private DayHud dayHud;
        [SerializeField] private DailyReportPanel dailyReportPanel;
        [SerializeField] private NewGameSection newGameSection;

        [Header("Yeni oyun")]
        [SerializeField] private string companyName = "Benim Marketim";
        [SerializeField, Min(0)] private long startingCash = 1000000;

        private GameSimulation simulation;
        private CityDefinition selectedCity;
        private SaveFile saveFile;

        private void Start()
        {
            foreach (string error in database.Validate())
                Debug.LogError(error, database);

            saveFile = new SaveFile(Path.Combine(Application.persistentDataPath, "save.json"));
            GameState state = LoadOrCreate();

            simulation = new GameSimulation(state, database.FindCity, database.FindStoreType, database.FindProduct);
            simulation.CashChanged += cashHud.SetCash;
            simulation.StoreOpened += OnStoreOpened;
            simulation.StockChanged += stockPanel.Refresh;
            simulation.DayEnded += OnDayEnded;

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

            dayHud.EndDayClicked += OnEndDayClicked;
            newGameSection.Confirmed += OnNewGameConfirmed;

            ShowState(state);
        }

        // Kayıt varsa yükler, yoksa ya da okunamıyorsa yeni oyun başlatır.
        private GameState LoadOrCreate()
        {
            if (saveFile.Exists)
            {
                if (saveFile.TryLoad(out GameState loaded, out string error)) return loaded;

                Debug.LogError($"Kayıt yüklenemedi, yeni oyun başlıyor. {error}");
                saveFile.SetAside();
            }
            return GameState.CreateNew(companyName, startingCash);
        }

        // Ekranı durumdan doldurur: kasa, gün ve haritadaki mağaza rozetleri.
        private void ShowState(GameState state)
        {
            cashHud.SetCash(state.Company.Cash);
            dayHud.SetDay(state.Day);
            foreach (StoreState store in state.Company.Stores)
                mapView.SetStoreCount(store.CityId, state.Company.CountStoresInCity(store.CityId));
        }

        private void SaveGame()
        {
            if (simulation == null) return;
            try
            {
                saveFile.Save(simulation.State);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogError("Oyun kaydedilemedi: " + e.Message);
            }
        }

        // Telefonda oyun arka plana atılınca, bilgisayarda oyun kapanınca çalışır.
        private void OnApplicationPause(bool paused)
        {
            if (paused) SaveGame();
        }

        private void OnApplicationQuit() => SaveGame();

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

        // Kaydı silip sahneyi baştan açar. Start() kayıt bulamayınca yeni oyun kurar.
        private void OnNewGameConfirmed()
        {
            string scene = SceneManager.GetActiveScene().name;
            if (!Application.CanStreamedLevelBeLoaded(scene))
            {
                Debug.LogError($"'{scene}' sahnesi Build Profiles > Scene List'te yok. Kayıt silinmedi.");
                return;
            }
            saveFile.Delete();
            SceneManager.LoadScene(scene);
        }

        private void OnEndDayClicked() => simulation.AdvanceDay();

        private void OnDayEnded(DailyReport report)
        {
            dayHud.SetDay(simulation.State.Day);
            dailyReportPanel.Show(report,
                id => database.FindCity(id)?.DisplayName ?? id,
                id => database.FindProduct(id)?.DisplayName ?? id);
            SaveGame();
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
            if (mapZoom != null) mapZoom.ZoomChanged -= mapView.SetZoom;
            if (mapView != null) mapView.CitySelected -= OnCitySelected;
            if (openStoreSection != null) openStoreSection.OpenStoreRequested -= OnOpenStoreRequested;
            if (cityInfoPanel != null) cityInfoPanel.Hidden -= stockPanel.Hide;
            if (newGameSection != null) newGameSection.Confirmed -= OnNewGameConfirmed;
            if (dayHud != null) dayHud.EndDayClicked -= OnEndDayClicked;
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
        }
    }
}
