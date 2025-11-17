using Microsoft.AspNetCore.Mvc;
using Trading.Application.DTOs;
using Trading.Application.Services;

namespace Trading.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly ITradeService _service;

        public OrdersController(ITradeService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<ActionResult<TradeOrderDto>> Create([FromBody] CreateOrderRequest req)
        {
            var dto = await _service.CreateOrderAsync(req.Amount, req.Currency, req.Quantity);
            return CreatedAtAction(nameof(Get), new { id = dto.Id }, dto);
        }

        [HttpPost("{id:guid}/execute")]
        public async Task<IActionResult> Execute(Guid id)
        {
            await _service.ExecuteOrderAsync(id);
            return NoContent();
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<TradeOrderDto?>> Get(Guid id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto == null) return NotFound();
            return Ok(dto);
        }
    }

    public record CreateOrderRequest(decimal Amount, string Currency, int Quantity);
}
