using Pedidos.Application.DTOs;

namespace Pedidos.Application.Interfaces
{
    public interface IPedidoService
    {
        Task<IReadOnlyList<PedidoResponse>> GetAllAsync(CancellationToken ct = default);
        Task<PedidoResponse> GetByIdAsync(int id, CancellationToken ct = default);
        Task<PedidoResponse> CreateAsync(CreatePedidoRequest request, CancellationToken ct = default);
        Task<PedidoResponse> UpdateAsync(int id, UpdatePedidoRequest request, CancellationToken ct = default);
        Task DeleteAsync(int id, CancellationToken ct = default);
    }


}
