using DemoAPI.Data.DTOs;
using DemoAPI.Repositories;
using DemoAPI.Models;
namespace DemoAPI.Service
{
    public class StockService : IStockService
    {
        private readonly IStockRepository _repository;
        public StockService(IStockRepository stockRepository)
        {
            _repository = stockRepository;
        }
        public async Task<IEnumerable<StockItemDTO>> GetAllStockAsync()
        {
            var stockItems = await _repository.GetAllStockAsync();
            return stockItems.Select(item => new StockItemDTO
            {
                // Map properties from StockItem to StockItemDTO
            });
        }
        public async Task<StockItemDTO> GetStockByIdAsync(int id)
        {
            var stockItem = await _repository.GetStockByIdAsync(id);
            if (stockItem == null)
            {
                return null;
            }
            return new StockItemDTO
            {
                // Map properties from StockItem to StockItemDTO
            };
        }
        public async Task<IEnumerable<StockItemDTO>> GetStockByStockItemIdAsync(int stockItemId)
        {
            var stockItems = await _repository.GetStockByStockItemIdAsync(stockItemId);
            return stockItems.Select(item => new StockItemDTO
            {
                // Map properties from StockItem to StockItemDTO
            });
        }
        public async Task<StockItemDTO> UpdateStockAsync(StockItem stock)
        {
            var updatedStock = await _repository.UpdateStockAsync(stock);
            return new StockItemDTO
            {
                // Map properties from StockItem to StockItemDTO
            };
        }
    }
}
