using DemoAPI.Models;

namespace DemoAPI.Repositories
{
    public interface IOrdersRepository
    {
        Task<IEnumerable<Order>> GetAllAsync();
        Task<Order?> GetByIdAsync(int id);
        Task AddAsync(Order order);
        Task SaveChangesAsync();
        Task<IEnumerable<Order>> GetByCustomerAsync(int? customerId);
    }
}
