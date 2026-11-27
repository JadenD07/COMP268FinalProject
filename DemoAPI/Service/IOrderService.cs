using DemoAPI.Data.DTOs;
namespace DemoAPI.Service
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderDTO>> GetAllAsync();
        Task<OrderDTO?> GetByIdAsync(int id);
        Task<IEnumerable<OrderDTO>> GetByCustomerAsync(int? customerId);
    }
}
