using System.Globalization;

namespace Tycoon.UI
{
    public static class MoneyFormat
    {
        private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

        // 1250000 -> "1.250.000 TL"
        public static string Tl(decimal amount) => amount.ToString("N0", Turkish) + " TL";

        // 12.5 -> "12,50 TL" (birim fiyatlar için kuruşlu)
        public static string TlKurus(decimal amount) => amount.ToString("N2", Turkish) + " TL";
    }
}