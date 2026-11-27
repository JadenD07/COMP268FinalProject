using DemoAPI.Data;
using DemoAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoAPI.Repositories
{
    public class OrderRepository : IOrdersRepository
    {
        private readonly WideWorldContext _context;

        public OrderRepository(WideWorldContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            //The ordes table has a lot of data.
            //.Take(20) limits the number of records returned to 20. You can remove this line if you want to return all records.
            //For testing with swagger .Take(20) will display the first 20 records in the orders table.
            //Without limiting the number of records returned, swagger will not display any records.
            return await _context.Orders.Include(o => o.OrderLines).Take(20).ToListAsync();
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _context.Orders.Include(o => o.OrderLines).FirstOrDefaultAsync(o => o.OrderId == id);
        }

        public async Task<IEnumerable<Order>> GetByCustomerAsync(int? customerId)
        {
            return await _context.Orders
                .Where(o => o.CustomerId == customerId)
                .Include(o => o.OrderLines)
                .OrderByDescending(o => o.OrderId)
                .ToListAsync();
        }

        public async Task AddAsync(Order order)
        {
            await _context.Orders.AddAsync(order);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
