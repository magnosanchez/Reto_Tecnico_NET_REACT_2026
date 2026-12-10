using Microsoft.Extensions.Logging;
using Pedidos.Application.DTOs;
using Pedidos.Application.Interfaces;
using Pedidos.Domain.Entities;
using Pedidos.Domain.Exceptions;
using Pedidos.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Application.Services
{
    public class PedidoService : IPedidoService
    {
        private readonly IPedidoRepository _repository;
        private readonly ILogger<PedidoService> _logger;

        public PedidoService(IPedidoRepository repository, ILogger<PedidoService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<IReadOnlyList<PedidoResponse>> GetAllAsync(CancellationToken ct = default)
        {
            var pedidos = await _repository.GetAllAsync(ct);
            return pedidos.Select(ToResponse).ToList();
        }

        public async Task<PedidoResponse> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var pedido = await _repository.GetByIdAsync(id, ct)
                ?? throw NotFoundException.Pedido(id);

            return ToResponse(pedido);
        }

        public async Task<PedidoResponse> CreateAsync(CreatePedidoRequest request, CancellationToken ct = default)
        {
            var yaExiste = await _repository.ExistsByNumeroPedidoAsync(request.NumeroPedido, ct: ct);
            if (yaExiste)
                throw new ConflictException($"Ya existe un pedido con el número '{request.NumeroPedido}'.");

            // La entidad de dominio valida sus propias invariantes (total > 0, campos requeridos, etc.)
            var pedido = new Pedido(request.NumeroPedido, request.Cliente, request.Fecha, request.Total, request.Estado);

            await _repository.AddAsync(pedido, ct);
            await _repository.SaveChangesAsync(ct);

            _logger.LogInformation("Pedido {NumeroPedido} creado con Id {Id}", pedido.NumeroPedido, pedido.Id);

            return ToResponse(pedido);
        }

        public async Task<PedidoResponse> UpdateAsync(int id, UpdatePedidoRequest request, CancellationToken ct = default)
        {
            var pedido = await _repository.GetByIdAsync(id, ct)
                ?? throw NotFoundException.Pedido(id);

            pedido.Actualizar(request.Cliente, request.Fecha, request.Total, request.Estado);

            _repository.Update(pedido);
            await _repository.SaveChangesAsync(ct);

            _logger.LogInformation("Pedido {Id} actualizado", id);

            return ToResponse(pedido);
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            var pedido = await _repository.GetByIdAsync(id, ct)
                ?? throw NotFoundException.Pedido(id);

            // Eliminación lógica (soft delete) en lugar de borrado físico
            pedido.MarcarComoEliminado();
            _repository.Update(pedido);
            await _repository.SaveChangesAsync(ct);

            _logger.LogInformation("Pedido {Id} eliminado (soft delete)", id);
        }

        private static PedidoResponse ToResponse(Pedido p) =>
            new(p.Id, p.NumeroPedido, p.Cliente, p.Fecha, p.Total, p.Estado);
    }
}
