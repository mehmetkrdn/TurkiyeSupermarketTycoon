using System;
using Tycoon.Definitions;

namespace Tycoon.Simulation
{
    public class GameSimulation
    {
        private readonly Func<string, CityDefinition> findCity;
        private readonly Func<string, StoreTypeDefinition> findStoreType;
        private readonly Func<string, ProductDefinition> findProduct;

        public GameState State { get; }

        public event Action<StoreState> StoreOpened;
        public event Action<decimal> CashChanged;
        public event Action<StoreState> StockChanged;
        public event Action<DailyReport> DayEnded;
        public GameSimulation(
            GameState state,
            Func<string, CityDefinition> findCity,
            Func<string, StoreTypeDefinition> findStoreType,
            Func<string, ProductDefinition> findProduct)
        {
            State = state;
            this.findCity = findCity;
            this.findStoreType = findStoreType;
            this.findProduct = findProduct;
        }

        public static decimal CalculateOpeningCost(StoreTypeDefinition storeType, CityDefinition city)
        {
            return Math.Round(storeType.SetupCost * (decimal)city.RentMultiplier, 2);
        }

        public static decimal CalculateDailyWage(StoreTypeDefinition type, CityDefinition city)
        {
            return (decimal)type.DailyWagePerEmployee * type.EmployeeCount * (decimal)city.LaborCostMultiplier;
        }

        public static decimal CalculateDailyRent(StoreTypeDefinition type, CityDefinition city)
        {
            return Math.Round((decimal)type.MonthlyRent * (decimal)city.RentMultiplier / 30m, 2);
        }

        public DailyReport AdvanceDay()
        {
            var company = State.Company;
            var report = new DailyReport { Day = State.Day, CashBefore = company.Cash };

            foreach (var store in company.Stores)
            {
                var city = findCity(store.CityId);
                var type = findStoreType(store.StoreTypeId);
                if (city == null || type == null) continue;

                var storeReport = new StoreDayReport
                {
                    StoreId = store.Id,
                    CityId = store.CityId,
                    Customers = type.DailyCustomerCapacity
                };

                bool stockChanged = false;

                foreach (var item in store.Stock)
                {
                    var product = findProduct(item.ProductId);
                    if (product == null) continue;

                    float factor = DemandModel.PriceFactor(
                        item.SellPrice, (decimal)product.ReferenceSellPrice, (float)city.IncomeIndex);
                    int demand = DemandModel.DailyDemand(
                        storeReport.Customers, (float)product.DemandPerCustomer, factor);

                    int sold = Math.Min(demand, item.Quantity);
                    decimal revenue = sold * item.SellPrice;

                    if (sold > 0)
                    {
                        item.Quantity -= sold;
                        stockChanged = true;
                    }

                    storeReport.Lines.Add(new ProductSaleLine
                    {
                        ProductId = item.ProductId,
                        Demand = demand,
                        UnitsSold = sold,
                        Revenue = revenue
                    });
                    storeReport.Revenue += revenue;
                }

                storeReport.WageCost = CalculateDailyWage(type, city);
                storeReport.RentCost = CalculateDailyRent(type, city);
                report.Stores.Add(storeReport);

                if (stockChanged) StockChanged?.Invoke(store);
            }

            company.Cash += report.Profit;
            report.CashAfter = company.Cash;
            State.Day++;

            CashChanged?.Invoke(company.Cash); // (B) senin dosyandaki çağırma şekliyle aynı yap
            DayEnded?.Invoke(report);
            return report;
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

        public StoreState FindStore(string storeId)
        {
            foreach (var store in State.Company.Stores)
            {
                if (store.Id == storeId) return store;
            }
            return null;
        }

        public BuyStockResult BuyStock(string storeId, string productId, int quantity)
        {
            var store = FindStore(storeId);
            if (store == null) return BuyStockResult.Fail(BuyStockError.UnknownStore);

            var product = findProduct(productId);
            if (product == null) return BuyStockResult.Fail(BuyStockError.UnknownProduct);

            if (quantity <= 0) return BuyStockResult.Fail(BuyStockError.InvalidQuantity);

            var storeType = findStoreType(store.StoreTypeId);
            if (storeType == null) return BuyStockResult.Fail(BuyStockError.UnknownStore);
            if (store.TotalUnits + quantity > storeType.StockCapacity)
                return BuyStockResult.Fail(BuyStockError.NotEnoughCapacity);

            decimal cost = product.PurchasePrice * quantity;
            var company = State.Company;
            if (company.Cash < cost) return BuyStockResult.Fail(BuyStockError.NotEnoughCash, cost);

            company.Cash -= cost;
            var item = store.FindStock(productId);
            if (item == null)
                store.Stock.Add(new StockItem(productId, quantity, product.ReferenceSellPrice));
            else
                item.Quantity += quantity;

            StockChanged?.Invoke(store);
            CashChanged?.Invoke(company.Cash);
            return BuyStockResult.Ok(cost);
        }

        public SetPriceError SetPrice(string storeId, string productId, decimal price)
        {
            var store = FindStore(storeId);
            if (store == null) return SetPriceError.UnknownStore;

            var item = store.FindStock(productId);
            if (item == null) return SetPriceError.ProductNotStocked;

            if (price <= 0m) return SetPriceError.InvalidPrice;

            item.SellPrice = Math.Round(price, 2);
            StockChanged?.Invoke(store);
            return SetPriceError.None;
        }

    }
}