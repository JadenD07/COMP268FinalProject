using DemoAPI.Data;
using Microsoft.EntityFrameworkCore;
using DemoAPI.Models;

namespace DemoAPI.Repositories
{
    public class StockRepository : IStockRepository
    {
        private readonly WideWorldContext _context;

        public StockRepository(WideWorldContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<StockItem>> GetAllStockAsync()
        {
            return await _context.StockItems.Include(s => s.StockItemHolding).ToListAsync();
        }

        public async Task<StockItem> GetStockByIdAsync(int id)
        {
            return await _context.StockItems.Include(s => s.StockItemHolding).FirstOrDefaultAsync(s => s.StockItemId == id);
        }

        public async Task<StockItem> UpdateStockAsync(StockItem stock)
        {
            _context.StockItems.Update(stock);
            await _context.SaveChangesAsync();
            return stock;
        }
    }
}
