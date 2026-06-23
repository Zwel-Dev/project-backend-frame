namespace EpicWorld.Infrastructure.Shared.Utilities
{
    public static class OperationType
    {
        // inventory operation 
        public const string stock_receive = "StockReceive";
        public const string stock_adjustment = "StockAdjustment";
        public const string stock_delivery = "StockDelivery";
        public const string price_changed = "Pricechanged";
    }
}
