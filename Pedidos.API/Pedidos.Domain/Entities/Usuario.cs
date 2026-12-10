using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Domain.Entities
{
    public class Usuario
    {
        public int Id { get; private set; }
        public string Email { get; private set; } = default!;
        public string PasswordHash { get; private set; } = default!;
        public string Nombre { get; private set; } = default!;
        public string Rol { get; private set; } = default!;
        public DateTime CreatedAt { get; private set; }

        public const string ROL_ADMIN = "Admin";
        public const string ROL_USER = "User";

        private Usuario() { }

        public Usuario(string email, string passwordHash, string nombre, string rol = ROL_USER)
        {
            Email = email.Trim().ToLowerInvariant();
            PasswordHash = passwordHash;
            Nombre = nombre;
            Rol = rol;
            CreatedAt = DateTime.UtcNow;
        }
    }
}
