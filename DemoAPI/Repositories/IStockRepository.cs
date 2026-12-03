using DemoAPI.Data.DTOs;
using DemoAPI.Models;
namespace DemoAPI.Repositories
{
    public interface IStockRepository
    {
        Task<IEnumerable<StockItem>> GetAllStockAsync();
        Task<StockItem> GetStockByIdAsync(int id);
        Task<StockItem> UpdateStockAsync(StockItem stock);
    }
}
