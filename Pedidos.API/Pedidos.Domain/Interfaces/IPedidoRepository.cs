using Pedidos.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Domain.Interfaces
{
    public interface IPedidoRepository
    {
        Task<Pedido?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<IReadOnlyList<Pedido>> GetAllAsync(CancellationToken ct = default);
        Task<bool> ExistsByNumeroPedidoAsync(string numeroPedido, int? excludeId = null, CancellationToken ct = default);
        Task AddAsync(Pedido pedido, CancellationToken ct = default);
        void Update(Pedido pedido);
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}
