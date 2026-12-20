using System;
using System.Collections.Generic;

namespace Tycoon.Simulation
{
    [Serializable]
    public class StoreState
    {
        public string Id;           // "M1", "M2"...
        public string CityId;       // "16" (plaka)
        public string StoreTypeId;  // StoreTypeDefinition Id'si
        public int OpenedDay;

        public List<StockItem> Stock = new List<StockItem>();

        // Raftaki toplam ürün adedi (kapasite kontrolü için)
        public int TotalUnits
        {
            get
            {
                int total = 0;
                foreach (var item in Stock) total += item.Quantity;
                return total;
            }
        }

        public StockItem FindStock(string productId)
        {
            foreach (var item in Stock)
            {
                if (item.ProductId == productId) return item;
            }
            return null;
        }


        public StoreState(string id, string cityId, string storeTypeId, int openedDay)
        {
            Id = id;
            CityId = cityId;
            StoreTypeId = storeTypeId;
            OpenedDay = openedDay;
        }
    }
}