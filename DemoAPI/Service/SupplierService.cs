using DemoAPI.Repositories;
using DemoAPI.Data.DTOs;
using DemoAPI.Models;

namespace DemoAPI.Service
{
    public class SupplierService : ISupplierService
    {
        private readonly ISupplierRepository _repository;

        public SupplierService(ISupplierRepository repository)
        {
            _repository = repository;
        }
        public async Task<IEnumerable<SupplierDTO>> GetAllSuppliersAsync()
        {
            var suppliers = await _repository.GetAllSuppliersAsync();
            return suppliers.Select(s => new SupplierDTO
            {
                SupplierId = s.SupplierId,
                SupplierName = s.SupplierName
            });
        }
        public async Task<SupplierDTO> GetSupplierByIdAsync(int id)
        {
            var supplier = await _repository.GetSupplierByIdAsync(id);
            if (supplier == null)
            {
                return null;
            }
            return new SupplierDTO
            {
                SupplierId = supplier.SupplierId,
                SupplierName = supplier.SupplierName
            };
        }
        public async Task<SupplierDTO> GetSupplierByStockItemIdAsync(int stockItemId)
        {
            var supplier = await _repository.GetSupplierByStockItemIdAsync(stockItemId);
            if (supplier == null)
            {
                return null;
            }
            return new SupplierDTO
            {
                SupplierId = supplier.SupplierId,
                SupplierName = supplier.SupplierName,
                StockItems = supplier.StockItems.Select(si => new StockItemDTO
                {
                    StockItemId = si.StockItemId,
                    StockItemName = si.StockItemName,
                    SupplierId = si.SupplierId,
                    StockItemHolding = si.StockItemHolding == null ? null : new StockItemHoldingDTO
                    {
                        StockItemId = si.StockItemHolding.StockItemId,
                        QuantityOnHand = si.StockItemHolding.QuantityOnHand,
                    }
                }).ToList()
            };
        }
    }
}
