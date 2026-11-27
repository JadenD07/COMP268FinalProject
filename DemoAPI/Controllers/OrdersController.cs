using DemoAPI.Models;
using DemoAPI.Repositories;
using Microsoft.AspNetCore.Mvc;
using DemoAPI.Data.DTOs;
using DemoAPI.Service;

namespace DemoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _ordersService;

        public OrdersController(IOrderService service)
        {

            _ordersService = service;

        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDTO>>> GetAll([FromQuery] int? customerId)
        {
            IEnumerable<OrderDTO> orders;
            if (customerId.HasValue)
            {
                orders = await _ordersService.GetByCustomerAsync(customerId);
            }
            else
            {
                orders = await _ordersService.GetAllAsync();
            }
            //Ok produces a status 200 HTTP code
            //provide the full list of orders.
            return Ok(orders);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDTO>> GetById(int id)
        {
            //search the orders list for the order who matches the passed in ID. 
            var order = await _ordersService.GetByIdAsync(id);
            //if no order was found
            if (order == null)
            {
                return NotFound(); //returns 404
            }
            //if not a 404, then it is found
            //send OK (200) + order as JSON representation
            return Ok(order);
        }
    }
}
