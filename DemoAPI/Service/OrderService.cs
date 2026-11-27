using DemoAPI.Data.DTOs;
using DemoAPI.Models;
using DemoAPI.Repositories;
namespace DemoAPI.Service
{
    public class OrderService : IOrderService
    {
        private readonly IOrdersRepository _repository;

        public OrderService(IOrdersRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<OrderDTO>> GetAllAsync()
        {
            var orders = await _repository.GetAllAsync();
            var orderDTOs = orders.Select(o => new OrderDTO
            {
                OrderId = o.OrderId,
                CustomerId = o.CustomerId,
                OrderDate = o.OrderDate,
                OrderLines = o.OrderLines.Select(ol => new OrderLineDTO
                {
                    OrderLineId = ol.OrderLineId,
                    OrderId = ol.OrderId,
                    Description = ol.Description,
                    Quantity = ol.Quantity,
                    UnitPrice = (decimal)ol.UnitPrice
                }).ToList()
            }).ToList();
            return orderDTOs;
        }

        public async Task<OrderDTO?> GetByIdAsync(int id)
        {
            var order = await _repository.GetByIdAsync(id);
            if (order == null) return null;

            return new OrderDTO
            {
                OrderId = order.OrderId,
                CustomerId = order.CustomerId,
                OrderDate = order.OrderDate,
                CustomerPurchaseOrderNumber = order.CustomerPurchaseOrderNumber,
                OrderLines = order.OrderLines.Select(ol => new OrderLineDTO
                {
                    OrderLineId = ol.OrderLineId,
                    OrderId = ol.OrderId,
                    Description = ol.Description,
                    Quantity = ol.Quantity,
                    UnitPrice = (decimal)ol.UnitPrice
                }).ToList()
            };
        }

        public async Task<IEnumerable<OrderDTO>> GetByCustomerAsync(int? customerId)
        {
            var orders = await _repository.GetByCustomerAsync(customerId);
            var orderDTOs = orders.Select(o => new OrderDTO
            {
                OrderId = o.OrderId,
                CustomerId = o.CustomerId,
                OrderDate = o.OrderDate,
                CustomerPurchaseOrderNumber = o.CustomerPurchaseOrderNumber,
                OrderLines = o.OrderLines.Select(ol => new OrderLineDTO
                {
                    OrderLineId = ol.OrderLineId,
                    OrderId = ol.OrderId,
                    Description = ol.Description,
                    Quantity = ol.Quantity,
                    UnitPrice = (decimal)ol.UnitPrice
                }).ToList()
            }).ToList();
            return orderDTOs;
        }
    }
}
