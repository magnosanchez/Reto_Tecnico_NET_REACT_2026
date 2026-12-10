using Microsoft.EntityFrameworkCore;
using Pedidos.Domain.Entities;
using Pedidos.Domain.Interfaces;
using Pedidos.Infrastructure.Persistence;


namespace Pedidos.Infrastructure.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _context;

        public UsuarioRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<Usuario?> GetByEmailAsync(string email, CancellationToken ct = default) =>
            _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email.Trim().ToLower(), ct);
    }
}
