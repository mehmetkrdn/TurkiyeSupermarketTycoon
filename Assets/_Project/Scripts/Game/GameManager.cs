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

        [Header("Yeni oyun")]
        [SerializeField] private string companyName = "Benim Marketim";
        [SerializeField, Min(0)] private long startingCash = 1000000;

        private GameSimulation simulation;

        private void Start()
        {
            foreach (string error in database.Validate())
                Debug.LogError(error, database);

            var state = GameState.CreateNew(companyName, startingCash);
            simulation = new GameSimulation(state, database.FindCity, database.FindStoreType, database.FindProduct); simulation.CashChanged += cashHud.SetCash;
            simulation.StoreOpened += OnStoreOpened;

            cityInfoPanel.Hide();
            openStoreSection.SetStoreTypes(database.StoreTypes);
            openStoreSection.OpenStoreRequested += OnOpenStoreRequested;
            mapView.CitySelected += OnCitySelected;
            mapView.Build(database.Cities);

            cashHud.SetCash(state.Company.Cash);
        }

        private void OnCitySelected(CityDefinition city)
        {
            cityInfoPanel.Show(city);
            openStoreSection.SetCity(city, type => GameSimulation.CalculateOpeningCost(type, city));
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
        }

        private static string Describe(OpenStoreResult result) => result.Error switch
        {
            OpenStoreError.None => $"Mağaza açıldı ({result.Store.Id}). Maliyet: {MoneyFormat.Tl(result.Cost)}",
            OpenStoreError.NotEnoughCash => $"Yetersiz bakiye. Gereken: {MoneyFormat.Tl(result.Cost)}",
            OpenStoreError.UnknownCity => "Şehir bulunamadı.",
            OpenStoreError.UnknownStoreType => "Mağaza tipi bulunamadı.",
            _ => "Bilinmeyen hata."
        };

        private void OnDestroy()
        {
            if (mapView != null) mapView.CitySelected -= OnCitySelected;
            if (openStoreSection != null) openStoreSection.OpenStoreRequested -= OnOpenStoreRequested;
            if (simulation != null)
            {
                simulation.CashChanged -= cashHud.SetCash;
                simulation.StoreOpened -= OnStoreOpened;
            }
        }
    }
}