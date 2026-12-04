using DemoAPI.Models;
namespace DemoAPI.Repositories
{
    public interface ISupplierRepository
    {
        Task<IEnumerable<Supplier>> GetAllSuppliersAsync();
        Task<Supplier> GetSupplierByIdAsync(int id);
        Task<Supplier> GetSupplierByStockItemIdAsync(int stockItemId);
    }
}
