using Microsoft.EntityFrameworkCore;
using Pedidos.Domain.Entities;
using Pedidos.Domain.Interfaces;
using Pedidos.Infrastructure.Persistence;

namespace Pedidos.Infrastructure.Repositories
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly AppDbContext _context;

        public PedidoRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<Pedido?> GetByIdAsync(int id, CancellationToken ct = default) =>
            _context.Pedidos.FirstOrDefaultAsync(p => p.Id == id, ct);

        public async Task<IReadOnlyList<Pedido>> GetAllAsync(CancellationToken ct = default) =>
            await _context.Pedidos
                .Where(p => p.Eliminado == false)
                .OrderByDescending(p => p.Fecha)
                .ToListAsync(ct);

        public Task<bool> ExistsByNumeroPedidoAsync(string numeroPedido, int? excludeId = null, CancellationToken ct = default)
        {
            var query = _context.Pedidos.Where(p => p.NumeroPedido == numeroPedido);

            if (excludeId.HasValue)
                query = query.Where(p => p.Id != excludeId.Value);

            return query.AnyAsync(ct);
        }

        public async Task AddAsync(Pedido pedido, CancellationToken ct = default) =>
            await _context.Pedidos.AddAsync(pedido, ct);

        public void Update(Pedido pedido) =>
            _context.Pedidos.Update(pedido);

        public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
            _context.SaveChangesAsync(ct);
    }
}
