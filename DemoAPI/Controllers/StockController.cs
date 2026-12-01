using DemoAPI.Service;
using DemoAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace DemoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StockController : ControllerBase
    {
        private readonly IStockService _service;
        
        public StockController(IStockService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStock()
        {
            var stock = await _service.GetAllStockAsync();
            return Ok(stock);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStockById(int id)
        {
            var stock = await _service.GetStockByIdAsync(id);
            if (stock == null)
            {
                return NotFound();
            }
            return Ok(stock);
        }

        [HttpGet("{productId}/stock")]
        public async Task<IActionResult> GetStockByStockItemId(int stockItemId)
        {
            var stock = await _service.GetStockByStockItemIdAsync(stockItemId);
            return Ok(stock);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStock([FromBody] StockItem stock)
        {
            if (stock == null)
            {
                return BadRequest();
            }
            var updatedStock = await _service.UpdateStockAsync(stock);
            if (updatedStock == null)
            {
                return NotFound();
            }
            return Ok(updatedStock);
        }
    }
}
