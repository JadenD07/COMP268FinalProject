using DemoAPI.Models;
namespace DemoAPI.Data.DTOs
{
    public class StockItemDTO
    {
        public int StockItemId { get; set; }
        public string StockItemName { get; set; } = null!;
        public int SupplierId { get; set; }
        public string Status { get; set; } = null!;
        public StockItemHoldingDTO? StockItemHolding { get; set; }
    }
}
