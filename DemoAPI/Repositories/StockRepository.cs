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
            return await _context.StockItems.ToListAsync();
        }

        public async Task<StockItem> GetStockByIdAsync(int id)
        {
            return await _context.StockItems.FindAsync(id);
        }

        public async Task<IEnumerable<StockItem>> GetStockByStockItemIdAsync(int stockItemId)
        {
            return await _context.StockItems.Where(s => s.StockItemId == stockItemId).ToListAsync();
        }

        public async Task<StockItem> UpdateStockAsync(StockItem stock)
        {
            _context.StockItems.Update(stock);
            await _context.SaveChangesAsync();
            return stock;
        }
    }
}
