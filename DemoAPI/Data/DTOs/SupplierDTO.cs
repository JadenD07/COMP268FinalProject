namespace DemoAPI.Data.DTOs
{
    public class SupplierDTO
    {
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = null!;
        public ICollection<StockItemDTO> StockItems { get; set; } = new List<StockItemDTO>();
    }
}
