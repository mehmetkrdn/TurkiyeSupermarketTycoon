using System;
using System.Collections.Generic;

namespace Tycoon.Simulation
{
    // Bir ürünün o günkü satışı
    [Serializable]
    public class ProductSaleLine
    {
        public string ProductId;
        public int Demand;      // müşterinin almak istediği adet
        public int UnitsSold;   // stok yettiği kadarı
        public decimal Revenue; // UnitsSold * SellPrice

        public int MissedSales => Demand - UnitsSold;
    }

    // Bir mağazanın o günkü özeti
    [Serializable]
    public class StoreDayReport
    {
        public string StoreId;
        public string CityId;
        public int Customers;
        public decimal Revenue;
        public decimal WageCost;
        public decimal RentCost;
        public List<ProductSaleLine> Lines = new List<ProductSaleLine>();

        public decimal Profit => Revenue - WageCost - RentCost;
    }

    // Tüm şirketin o günkü raporu
    [Serializable]
    public class DailyReport
    {
        public int Day;
        public decimal CashBefore;
        public decimal CashAfter;
        public List<StoreDayReport> Stores = new List<StoreDayReport>();

        public decimal TotalRevenue
        {
            get { decimal sum = 0m; foreach (var s in Stores) sum += s.Revenue; return sum; }
        }

        public decimal TotalCosts
        {
            get { decimal sum = 0m; foreach (var s in Stores) sum += s.WageCost + s.RentCost; return sum; }
        }

        public decimal Profit => TotalRevenue - TotalCosts;
    }
}