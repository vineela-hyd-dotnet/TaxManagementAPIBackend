using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaxManagementAPIBackend.Models;
using TaxManagementAPIBackend.Services;

namespace TaxManagementAPIBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaxController : ControllerBase
    {
        private readonly ITaxService _service;
        public TaxController(ITaxService taxService)
        {
            _service = taxService;
        }
        [HttpGet("get-all")]
        public async Task<IActionResult> GetAllTaxes()
        {
            var list = await _service.GetAllTaxes();
            return Ok(list);
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get([FromQuery] long id)
        {
            var tax = await _service.GetTaxById(id);
            if (tax == null) 
                return NotFound($"Tax with id = {id} cannot be found");
            return Ok(tax);
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] TaxViewModel vm)
        {
            var created = await _service.CreateTax(vm);
            return CreatedAtAction(nameof(Get), new { id = created.TaxFormId }, created);
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] TaxViewModel vm)
        {
            if (vm.TaxFormId == null)
                return BadRequest("Missing id");
            var updated = await _service.UpdateTax(vm);
            if (updated == null)
                return StatusCode(500, $"Tax With Id = {vm.TaxFormId} cannot be found");
            return Ok(new { message = "Tax updated successfully!", tax = updated });
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> Delete([FromQuery] long id)
        {
            var exists = await _service.GetTaxById(id);
            if (exists == null)
                return NotFound( $"Tax With Id = {id} cannot be found");
            var deleted = await _service.DeleteTaxById(id);
            if (!deleted) return StatusCode(500, "Deletion failed");
            return Ok(new { message = "Tax deleted successfully!" });
        }
    }
}

