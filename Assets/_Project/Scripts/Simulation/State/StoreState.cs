using System;

namespace Tycoon.Simulation
{
    [Serializable]
    public class StoreState
    {
        public string Id;           // "M1", "M2"...
        public string CityId;       // "16" (plaka)
        public string StoreTypeId;  // StoreTypeDefinition Id'si
        public int OpenedDay;

        public StoreState(string id, string cityId, string storeTypeId, int openedDay)
        {
            Id = id;
            CityId = cityId;
            StoreTypeId = storeTypeId;
            OpenedDay = openedDay;
        }
    }
}