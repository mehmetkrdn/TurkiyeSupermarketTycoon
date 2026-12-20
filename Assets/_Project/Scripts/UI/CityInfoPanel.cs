using System.Globalization;
using TMPro;
using Tycoon.Definitions;
using UnityEngine;
using UnityEngine.UI;
using System;

namespace Tycoon.UI
{
    public class CityInfoPanel : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text bodyText;
        [SerializeField] private Button closeButton;
        public event Action Hidden;

        // Türkçe sayı biçimi: 15.754.053 ve 1,45
        private static readonly NumberFormatInfo TrNumbers = new NumberFormatInfo
        {
            NumberGroupSeparator = ".",
            NumberDecimalSeparator = ","
        };

        private void Awake()
        {
            closeButton.onClick.AddListener(Hide);
        }

        public void Show(CityDefinition city)
        {
            string est = city.MultipliersAreEstimated ? " <color=#C08000>(tahmini)</color>" : "";

            titleText.text = city.DisplayName;
            bodyText.text =
                $"Plaka: {city.Id}\n" +
                $"Nüfus: {city.Population.ToString("N0", TrNumbers)} <size=70%>(TÜİK)</size>\n\n" +
                $"Gelir endeksi: {city.IncomeIndex.ToString("0.00", TrNumbers)}{est}\n" +
                $"Kira çarpanı: {city.RentMultiplier.ToString("0.00", TrNumbers)}{est}\n" +
                $"İşçilik çarpanı: {city.LaborCostMultiplier.ToString("0.00", TrNumbers)}{est}\n\n" +
                "<size=70%>1,00 = Türkiye ortalaması</size>";

            gameObject.SetActive(true);
        }

        public void Hide()  //Şehir paneli kapanınca stok paneli de kapansın diye. Panel stok panelini tanımıyor, sadece "kapandım" diyor.
        {
            gameObject.SetActive(false);
            Hidden?.Invoke();
        }
    }
}

