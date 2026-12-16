using System;
using Tycoon.Definitions;

namespace Tycoon.Simulation
{
    public class GameSimulation
    {
        private readonly Func<string, CityDefinition> findCity;
        private readonly Func<string, StoreTypeDefinition> findStoreType;

        public GameState State { get; }

        public event Action<StoreState> StoreOpened;
        public event Action<decimal> CashChanged;

        public GameSimulation(
            GameState state,
            Func<string, CityDefinition> findCity,
            Func<string, StoreTypeDefinition> findStoreType)
        {
            State = state;
            this.findCity = findCity;
            this.findStoreType = findStoreType;
        }

        public static decimal CalculateOpeningCost(StoreTypeDefinition storeType, CityDefinition city)
        {
            return Math.Round(storeType.SetupCost * (decimal)city.RentMultiplier, 2);
        }

        public OpenStoreResult OpenStore(string cityId, string storeTypeId)
        {
            var city = findCity(cityId);
            if (city == null) return OpenStoreResult.Fail(OpenStoreError.UnknownCity);

            var storeType = findStoreType(storeTypeId);
            if (storeType == null) return OpenStoreResult.Fail(OpenStoreError.UnknownStoreType);

            decimal cost = CalculateOpeningCost(storeType, city);
            var company = State.Company;
            if (company.Cash < cost) return OpenStoreResult.Fail(OpenStoreError.NotEnoughCash, cost);

            company.Cash -= cost;
            var store = new StoreState("M" + company.NextStoreNumber, cityId, storeTypeId, State.Day);
            company.NextStoreNumber++;
            company.Stores.Add(store);

            StoreOpened?.Invoke(store);
            CashChanged?.Invoke(company.Cash);
            return OpenStoreResult.Ok(store, cost);
        }
    }
}