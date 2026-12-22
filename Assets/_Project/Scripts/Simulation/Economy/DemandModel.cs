using System;

namespace Tycoon.Simulation
{
    public static class DemandModel
    {
        public const float MaxPriceFactor = 1.5f;

        // 1 = adil fiyat, 1.5 = çok ucuz (en fazla), 0 = kimse almaz
        public static float PriceFactor(decimal sellPrice, decimal referencePrice, float incomeIndex)
        {
            if (referencePrice <= 0m || incomeIndex <= 0f) return 0f;

            float fairPrice = (float)referencePrice * incomeIndex;
            float ratio = (float)sellPrice / fairPrice;
            return Math.Clamp(2f - ratio, 0f, MaxPriceFactor);
        }

        public static int DailyDemand(int customers, float demandPerCustomer, float priceFactor)
        {
            if (customers <= 0 || demandPerCustomer <= 0f || priceFactor <= 0f) return 0;

            // float küçük hatalar yapar (30 yerine 29.99999 gibi); +0.0001 bunu düzeltir
            return (int)Math.Floor(customers * demandPerCustomer * priceFactor + 0.0001f);
        }
    }
}