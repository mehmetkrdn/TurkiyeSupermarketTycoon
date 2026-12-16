namespace Tycoon.Simulation
{
    public enum OpenStoreError
    {
        None,
        UnknownCity,
        UnknownStoreType,
        NotEnoughCash
    }

    public readonly struct OpenStoreResult
    {
        public readonly OpenStoreError Error;
        public readonly StoreState Store;
        public readonly decimal Cost;

        public bool Success => Error == OpenStoreError.None;

        private OpenStoreResult(OpenStoreError error, StoreState store, decimal cost)
        {
            Error = error;
            Store = store;
            Cost = cost;
        }

        public static OpenStoreResult Ok(StoreState store, decimal cost)
            => new OpenStoreResult(OpenStoreError.None, store, cost);

        public static OpenStoreResult Fail(OpenStoreError error, decimal cost = 0m)
            => new OpenStoreResult(error, null, cost);
    }
}