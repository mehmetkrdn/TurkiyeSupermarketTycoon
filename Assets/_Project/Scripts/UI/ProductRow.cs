using Codice.CM.Common;
using System;
using System.Globalization;
using TMPro;
using Tycoon.Definitions;
using Tycoon.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace Tycoon.UI
{
    public class ProductRow : MonoBehaviour
    {
        public const int BuyAmount = 10;
        private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text stockText;
        [SerializeField] private TMP_Text purchaseText;
        [SerializeField] private TMP_InputField priceInput;
        [SerializeField] private Button buyButton;

        public event Action<ProductDefinition> BuyClicked;
        public event Action<ProductDefinition, string> PriceEntered;

        public ProductDefinition Product { get; private set; }

        private void Awake()
        {
            buyButton.onClick.AddListener(() => BuyClicked?.Invoke(Product));
            priceInput.onEndEdit.AddListener(text => PriceEntered?.Invoke(Product, text));
        }

        public void Setup(ProductDefinition product)
        {
            Product = product;
            nameText.text = product.DisplayName;
            purchaseText.text = "Alış: " + MoneyFormat.TlKurus(product.PurchasePrice);
        }

        // item null ise bu mağazada o üründen hiç alınmamış demektir
        public void Refresh(StockItem item)
        {
            stockText.text = "Stok: " + (item != null ? item.Quantity : 0);
            priceInput.SetTextWithoutNotify(item != null ? item.SellPrice.ToString("0.##", Turkish) : "");
            priceInput.interactable = item != null;
        }
    }
}

/*
 * Satır sadece "bana tıklandı" ve "şu fiyat yazıldı" diyor, kararı panel veriyor. CityPin'deki yaklaşımın aynısı.
SetTextWithoutNotify: kutuya kodla yazarken "kullanıcı yazdı" event'i tetiklenmesin.
Stok alınmamış üründe fiyat kutusu kapalı, çünkü 4b'de olmayan ürüne fiyat verilemiyor.
*/