using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pedidos.Application.DTOs;
using Pedidos.Application.Interfaces;

namespace Pedidos.API.Controllers
{
    [ApiController]
    [Route("api/pedidos")]
    [Produces("application/json")]
    [Authorize] // Todos los endpoints de este controller requieren JWT válido
    public class PedidosController : ControllerBase
    {
        private readonly IPedidoService _pedidoService;

        public PedidosController(IPedidoService pedidoService)
        {
            _pedidoService = pedidoService;
        }

        /// <summary>Obtiene todos los pedidos (no eliminados).</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<PedidoResponse>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<PedidoResponse>>> GetAll(CancellationToken ct)
        {
            var pedidos = await _pedidoService.GetAllAsync(ct);
            return Ok(pedidos);
        }

        /// <summary>Obtiene un pedido por su Id.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(PedidoResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PedidoResponse>> GetById(int id, CancellationToken ct)
        {
            var pedido = await _pedidoService.GetByIdAsync(id, ct);
            return Ok(pedido);
        }

        /// <summary>Crea un nuevo pedido.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(PedidoResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<PedidoResponse>> Create([FromBody] CreatePedidoRequest request, CancellationToken ct)
        {
            var pedido = await _pedidoService.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = pedido.Id }, pedido);
        }

        /// <summary>Actualiza un pedido existente.</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(PedidoResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PedidoResponse>> Update(int id, [FromBody] UpdatePedidoRequest request, CancellationToken ct)
        {
            var pedido = await _pedidoService.UpdateAsync(id, request, ct);
            return Ok(pedido);
        }

        /// <summary>Elimina (lógicamente) un pedido.</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _pedidoService.DeleteAsync(id, ct);
            return NoContent();
        }
    }
}
