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
                SupplierID = s.SupplierID,
                SupplierName = s.SupplierName,
                SupplierCategory = s.SupplierCategory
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
                SupplierID = supplier.SupplierID,
                SupplierName = supplier.SupplierName,
                SupplierCategory = supplier.SupplierCategory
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
                SupplierID = supplier.SupplierID,
                SupplierName = supplier.SupplierName,
                SupplierCategory = supplier.SupplierCategory
            };
        }
    }
}
