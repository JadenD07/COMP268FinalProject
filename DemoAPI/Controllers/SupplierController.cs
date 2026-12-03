using DemoAPI.Service;
using Microsoft.AspNetCore.Mvc;

namespace DemoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SupplierController : ControllerBase
    {
        private readonly ISupplierService _service;
        
        public SupplierController(ISupplierService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllSuppliers()
        {
            var suppliers = await _service.GetAllSuppliersAsync();
            return Ok(suppliers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSupplierById(int id)
        {
            var supplier = await _service.GetSupplierByIdAsync(id);
            if (supplier == null)
            {
                return NotFound();
            }
            return Ok(supplier);
        }

        [HttpGet("{stockItemId}/suppliers")]
        public async Task<IActionResult> GetSupplierByStockItemId(int stockItemId)
        {
            var supplier = await _service.GetSupplierByStockItemIdAsync(stockItemId);
            if (supplier == null)
            {
                return NotFound();
            }
            return Ok(supplier);
        }
    }
}
