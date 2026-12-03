namespace DemoAPI.Data.DTOs
{
    public class StockItemHoldingDTO
    {
        public int StockItemId { get; set; }
        public int QuantityOnHand { get; set; }
        public int ReorderLevel { get; set; }
        public int TargetStockLevel { get; set; }
        public string BinLocation { get; set; } = null!;
        public StockItemDTO StockItem { get; set; } = null!;
    }
}
