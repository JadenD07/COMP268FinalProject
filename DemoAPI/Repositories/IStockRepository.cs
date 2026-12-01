using DemoAPI.Models;
namespace DemoAPI.Repositories
{
    public interface IStockRepository
    {
        Task<IEnumerable<StockItem>> GetAllStockAsync();
        Task<StockItem> GetStockByIdAsync(int id);
        Task<IEnumerable<StockItem>> GetStockByStockItemIdAsync(int stockItemId);
        Task<StockItem> UpdateStockAsync(StockItem stock);
        
    }
}
