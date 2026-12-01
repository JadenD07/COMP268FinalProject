using DemoAPI.Data;
using Microsoft.EntityFrameworkCore;
using DemoAPI.Models;
namespace DemoAPI.Repositories
{
    public class SupplierRepository : ISupplierRepository
    {
        private readonly WideWorldContext _context;

        public SupplierRepository(WideWorldContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Supplier>> GetAllSuppliersAsync()
        {
            return await _context.Suppliers.ToListAsync();
        }
        public async Task<Supplier> GetSupplierByIdAsync(int id)
        {
            return await _context.Suppliers.FindAsync(id);
        }
        public async Task<Supplier> GetSupplierByStockItemIdAsync(int stockItemId)
        {
            var stockItem = await _context.StockItems
                .Include(s => s.Supplier)
                .FirstOrDefaultAsync(s => s.StockItemId == stockItemId);
            return stockItem?.Supplier;
        }
    }
}
