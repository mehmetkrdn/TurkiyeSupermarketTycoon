using System;
using System.Collections.Generic;

namespace Tycoon.Simulation
{
    [Serializable]
    public class CompanyState
    {
        public string Name;
        public decimal Cash;
        public List<StoreState> Stores = new List<StoreState>();
        public int NextStoreNumber = 1;

        public int CountStoresInCity(string cityId)
        {
            int count = 0;
            foreach (var store in Stores)
            {
                if (store.CityId == cityId) count++;
            }
            return count;
        }
    }
}