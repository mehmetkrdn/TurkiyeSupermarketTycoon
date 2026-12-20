namespace Tycoon.Simulation
{
    public enum BuyStockError
    {
        None,
        UnknownStore,
        UnknownProduct,
        InvalidQuantity,
        NotEnoughCapacity,
        NotEnoughCash
    }

    public readonly struct BuyStockResult
    {
        public readonly BuyStockError Error;
        public readonly decimal Cost;

        public bool Success => Error == BuyStockError.None;

        private BuyStockResult(BuyStockError error, decimal cost)
        {
            Error = error;
            Cost = cost;
        }

        public static BuyStockResult Ok(decimal cost) => new BuyStockResult(BuyStockError.None, cost);
        public static BuyStockResult Fail(BuyStockError error, decimal cost = 0m) => new BuyStockResult(error, cost);
    }

    public enum SetPriceError
    {
        None,
        UnknownStore,
        ProductNotStocked,
        InvalidPrice
    }
}