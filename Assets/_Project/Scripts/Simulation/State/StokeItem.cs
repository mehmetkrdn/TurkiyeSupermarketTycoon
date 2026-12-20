using System;

namespace Tycoon.Simulation
{
    [Serializable]
    public class StockItem
    {
        public string ProductId;
        public int Quantity;
        public decimal SellPrice;

        public StockItem(string productId, int quantity, decimal sellPrice)
        {
            ProductId = productId;
            Quantity = quantity;
            SellPrice = sellPrice;
        }
    }
}