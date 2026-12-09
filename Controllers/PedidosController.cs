using Microsoft.AspNetCore.Mvc;
using RetoPedidos.Models;
using RetoPedidos.Dtos;
using RetoPedidos.Repositories;
namespace RetoPedidos.Controllers;
[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    private readonly IPedidoRepository _repository;
    public PedidosController(IPedidoRepository repository) { _repository = repository; }

    // GET /api/pedidos               -> todos
    // GET /api/pedidos?cliente=an    -> filtrados por cliente
    [HttpGet]
    public async Task<ActionResult<List<Pedido>>> GetAll([FromQuery] string? cliente)
    {
        if (string.IsNullOrWhiteSpace(cliente))
            return Ok(await _repository.GetAllAsync());
        return Ok(await _repository.GetByClienteAsync(cliente));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Pedido>> GetById(int id)
    {
        var item = await _repository.GetByIdAsync(id);
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<Pedido>> Create(PedidoInDto dto)
    {
        var item = new Pedido { Cliente = dto.Cliente, Importe = dto.Importe, Cantidad = dto.Cantidad };
        item.Id = await _repository.AddAsync(item);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, PedidoInDto dto)
    {
        var item = new Pedido { Id = id, Cliente = dto.Cliente, Importe = dto.Importe, Cantidad = dto.Cantidad };
        if (!await _repository.UpdateAsync(item)) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _repository.DeleteAsync(id)) return NotFound();
        return NoContent();
    }
}
