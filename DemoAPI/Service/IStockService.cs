using DemoAPI.Data.DTOs;
using DemoAPI.Models;
namespace DemoAPI.Service
{
    public interface IStockService
    {
        Task<IEnumerable<StockItemDTO>> GetAllStockAsync();
        Task<StockItemDTO> GetStockByIdAsync(int id);
        Task<IEnumerable<StockItemDTO>> GetStockByStockItemIdAsync(int stockItemId);
        Task<StockItemDTO> UpdateStockAsync(StockItem stock);
    }
}