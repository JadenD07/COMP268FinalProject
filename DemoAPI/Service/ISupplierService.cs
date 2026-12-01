using DemoAPI.Data.DTOs;
namespace DemoAPI.Service
{
    public interface ISupplierService
    {
        Task<IEnumerable<SupplierDTO>> GetAllSuppliersAsync();
        Task<SupplierDTO> GetSupplierByIdAsync(int id);
        Task<SupplierDTO> GetSupplierByStockItemIdAsync(int stockItemId);
    }
}
