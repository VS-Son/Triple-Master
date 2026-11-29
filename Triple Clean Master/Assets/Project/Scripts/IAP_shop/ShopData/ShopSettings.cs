namespace Project.Scripts.IAP_shop.ShopData
{
    // Store billing is not integrated yet: while this is false every paid pack is given away for free
    // (one-time packs once, coin packs free the first time and then for a rewarded ad).
    public static class ShopSettings
    {
        public static readonly bool IapEnabled = false;

        public const string FreeLabel = "FREE!";
        public const string WatchAdLabel = "Watch Ad";
        public const string PurchasedLabel = "Purchased";

        public static string PriceLabel(int price) => IapEnabled ? $"{price:N0}₫" : FreeLabel;
    }
}
