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
            var stockItemDTOs = stockItems.Select(item => new StockItemDTO
            {
                StockItemId = item.StockItemId,
                StockItemName = item.StockItemName,
                SupplierId = item.SupplierId,
                Status = item.StockItemHolding == null
                    ? "OutOfStock"
                    : GetStockStatus(
                        item.StockItemHolding.QuantityOnHand,
                        item.StockItemHolding.ReorderLevel
                    ),
                StockItemHolding = item.StockItemHolding == null ? null :
                    new StockItemHoldingDTO
                    {
                        QuantityOnHand = item.StockItemHolding.QuantityOnHand,
                        ReorderLevel = item.StockItemHolding.ReorderLevel,
                        TargetStockLevel = item.StockItemHolding.TargetStockLevel,
                        BinLocation = item.StockItemHolding.BinLocation,
                        StockItemId = item.StockItemHolding.StockItemId
                    }
            });
            return stockItemDTOs;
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
                StockItemId = stockItem.StockItemId,
                StockItemName = stockItem.StockItemName,
                SupplierId = stockItem.SupplierId,
                Status = stockItem.StockItemHolding == null
                    ? "OutOfStock"
                    : GetStockStatus(
                        stockItem.StockItemHolding.QuantityOnHand,
                        stockItem.StockItemHolding.ReorderLevel
                    ),
                StockItemHolding = stockItem.StockItemHolding == null ? null :
                    new StockItemHoldingDTO
                    {
                        QuantityOnHand = stockItem.StockItemHolding.QuantityOnHand,
                        ReorderLevel = stockItem.StockItemHolding.ReorderLevel,
                        TargetStockLevel = stockItem.StockItemHolding.TargetStockLevel,
                        BinLocation = stockItem.StockItemHolding.BinLocation,
                        StockItemId = stockItem.StockItemHolding.StockItemId
                    }
            };
        }
        public async Task<StockItemDTO> UpdateStockAsync(StockItem stock)
        {
            var updatedStock = await _repository.UpdateStockAsync(stock);
            return new StockItemDTO
            {
                // Map properties from StockItem to StockItemDTO
            };
        }

        private string GetStockStatus(int quantity, int reorderLevel)
        {
            if (quantity <= 0)
            {
                return "OutOfStock";
            }

            if (quantity <= reorderLevel)
            {
                return "Low";
            }

            return "High";
        }
    }
}
