using System;
using System.Text;
using TMPro;
using Tycoon.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace Tycoon.UI
{
    public class DailyReportPanel : MonoBehaviour
    {
        [SerializeField] TMP_Text titleText;
        [SerializeField] TMP_Text bodyText;
        [SerializeField] Button closeButton;

        void Awake()
        {
            closeButton.onClick.AddListener(Hide);
        }

        public void Show(DailyReport report, Func<string, string> cityName, Func<string, string> productName)
        {
            titleText.text = $"Gün {report.Day} Raporu";

            var sb = new StringBuilder();

            if (report.Stores.Count == 0)
                sb.AppendLine("Henüz mağazan yok.\n");

            foreach (var store in report.Stores)
            {
                sb.AppendLine($"<b>{store.StoreId} - {cityName(store.CityId)}</b>  ({store.Customers} müşteri)");

                if (store.Lines.Count == 0)
                    sb.AppendLine("   Stok yok, satış yapılamadı.");

                foreach (var line in store.Lines)
                {
                    sb.Append($"   {productName(line.ProductId)}: {line.UnitsSold} adet, {MoneyFormat.TlKurus(line.Revenue)}");
                    if (line.MissedSales > 0)
                        sb.Append($"  <color=#E0A030>({line.MissedSales} kaçan satış)</color>");
                    sb.AppendLine();
                }

                sb.AppendLine($"   Maaş: {MoneyFormat.TlKurus(-store.WageCost)}   Kira: {MoneyFormat.TlKurus(-store.RentCost)}   Kâr: {Colored(store.Profit)}");
                sb.AppendLine();
            }

            sb.AppendLine($"<b>Toplam gelir:</b> {MoneyFormat.TlKurus(report.TotalRevenue)}");
            sb.AppendLine($"<b>Toplam gider:</b> {MoneyFormat.TlKurus(-report.TotalCosts)}");
            sb.AppendLine($"<b>Günlük kâr:</b> {Colored(report.Profit)}");
            sb.AppendLine($"<b>Kasa:</b> {MoneyFormat.TlKurus(report.CashAfter)}  (önceki: {MoneyFormat.TlKurus(report.CashBefore)})");

            bodyText.text = sb.ToString();
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        static string Colored(decimal value)
        {
            string color = value >= 0 ? "#4CAF50" : "#E05050";
            string sign = value > 0 ? "+" : "";
            return $"<color={color}>{sign}{MoneyFormat.TlKurus(value)}</color>";
        }
    }
}